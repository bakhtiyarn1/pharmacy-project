using MediatR;
using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.Interfaces;
using Pharmacy.Application.Owner.DTOs;
using Pharmacy.Application.Owner.Queries;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Owner.Handlers;

public class GetOwnerDashboardHandler(IPharmacyDbContext context)
    : IRequestHandler<GetOwnerDashboardQuery, OwnerDashboardDto>
{
    public async Task<OwnerDashboardDto> Handle(GetOwnerDashboardQuery request, CancellationToken cancellationToken)
    {
        var pharmacies = await context.Pharmacies
            .AsNoTracking()
            .Where(p => p.OwnerId == request.OwnerId)
            .Include(p => p.Stocks)
            .Include(p => p.ChangeRequests)
            .ToListAsync(cancellationToken);

        var pharmacyIds = pharmacies.Select(p => p.Id).ToHashSet();

        var allStocks = pharmacies.SelectMany(p => p.Stocks).ToList();
        var totalProducts = allStocks.Select(s => s.ProductId).Distinct().Count();
        var averagePrice = allStocks.Count > 0 ? allStocks.Average(s => s.Price) : 0;

        var pendingRequests = pharmacies
            .SelectMany(p => p.ChangeRequests)
            .Count(cr => cr.Status == ChangeRequestStatus.Pending);

        var pharmacySummaries = pharmacies.Select(p => new PharmacySummaryDto
        {
            Id = p.Id,
            Name = p.Name,
            City = p.City,
            District = p.District,
            StreetAddress = p.StreetAddress,
            FullAddress = p.FullAddress,
            IsActive = p.IsActive,
            HasCoordinates = p.Latitude.HasValue && p.Longitude.HasValue,
            StockCount = p.Stocks.Count,
            PendingChangeRequests = p.ChangeRequests.Count(cr => cr.Status == ChangeRequestStatus.Pending)
        }).ToList();

        return new OwnerDashboardDto
        {
            PharmacyCount = pharmacies.Count,
            TotalProducts = totalProducts,
            AveragePrice = averagePrice,
            PendingRequests = pendingRequests,
            Pharmacies = pharmacySummaries
        };
    }
}
