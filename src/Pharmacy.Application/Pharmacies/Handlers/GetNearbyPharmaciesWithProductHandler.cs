using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Pharmacy.Application.Interfaces;
using Pharmacy.Application.Pharmacies.DTOs;
using Pharmacy.Application.Pharmacies.Queries;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Pharmacies.Handlers;

public class GetNearbyPharmaciesWithProductHandler(
    IPharmacyDbContext context,
    IMemoryCache cache) : IRequestHandler<GetNearbyPharmaciesWithProductQuery, IReadOnlyList<NearbyPharmacyDto>>
{
    private const string PharmaciesCacheKey = CacheKeys.ActivePharmacies;
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(30);

    public async Task<IReadOnlyList<NearbyPharmacyDto>> Handle(
        GetNearbyPharmaciesWithProductQuery request,
        CancellationToken cancellationToken)
    {
        var pharmacies = await GetCachedPharmacies(cancellationToken);

        var nearbyPharmacyIds = new Dictionary<Guid, double>();
        foreach (var pharmacy in pharmacies)
        {
            if (!pharmacy.Latitude.HasValue || !pharmacy.Longitude.HasValue)
                continue;

            var distance = HaversineDistance(request.UserLat, request.UserLon, pharmacy.Latitude.Value, pharmacy.Longitude.Value);
            if (distance <= request.RadiusInKm)
                nearbyPharmacyIds[pharmacy.Id] = distance;
        }

        if (nearbyPharmacyIds.Count == 0)
            return [];

        var ids = nearbyPharmacyIds.Keys.ToList();

        var stocks = await context.Stocks
            .AsNoTracking()
            .Include(s => s.Pharmacy)
            .Where(s => s.ProductId == request.ProductId
                     && ids.Contains(s.PharmacyId)
                     && s.Quantity > 0)
            .ToListAsync(cancellationToken);

        return stocks
            .Select(s => NearbyPharmacyDto.FromStock(s, nearbyPharmacyIds[s.PharmacyId]))
            .OrderBy(dto => dto.Price)
            .ThenBy(dto => dto.DistanceKm)
            .ToList();
    }

    private async Task<List<PharmacyEntity>> GetCachedPharmacies(CancellationToken cancellationToken)
    {
        if (cache.TryGetValue(PharmaciesCacheKey, out List<PharmacyEntity>? cached) && cached is not null)
            return cached;

        var pharmacies = await context.Pharmacies
            .AsNoTracking()
            .Where(p => p.IsActive)
            .ToListAsync(cancellationToken);

        cache.Set(PharmaciesCacheKey, pharmacies, CacheDuration);
        return pharmacies;
    }

    private static double HaversineDistance(double lat1, double lon1, double lat2, double lon2)
    {
        const double R = 6371.0;
        var dLat = ToRadians(lat2 - lat1);
        var dLon = ToRadians(lon2 - lon1);
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
              + Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2))
              * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }

    private static double ToRadians(double degrees) => degrees * Math.PI / 180.0;
}
