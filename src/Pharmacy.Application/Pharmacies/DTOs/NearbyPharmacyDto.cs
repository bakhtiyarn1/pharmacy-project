using System.Globalization;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Pharmacies.DTOs;

public record NearbyPharmacyDto
{
    public Guid PharmacyId { get; init; }
    public required string PharmacyName { get; init; }
    public required string City { get; init; }
    public string? District { get; init; }
    public required string StreetAddress { get; init; }
    public required string FullAddress { get; init; }
    public string? Phone { get; init; }
    public double? Latitude { get; init; }
    public double? Longitude { get; init; }
    public string? GoogleMapsUrl { get; init; }
    public decimal Price { get; init; }
    public int Quantity { get; init; }
    public double DistanceKm { get; init; }

    public static NearbyPharmacyDto FromStock(Stock stock, double distanceKm)
    {
        var p = stock.Pharmacy;
        string? mapsUrl = p.Latitude.HasValue && p.Longitude.HasValue
            ? $"https://www.google.com/maps/dir/?api=1&destination={p.Latitude.Value.ToString(CultureInfo.InvariantCulture)},{p.Longitude.Value.ToString(CultureInfo.InvariantCulture)}"
            : null;

        return new()
        {
            PharmacyId = p.Id,
            PharmacyName = p.Name,
            City = p.City,
            District = p.District,
            StreetAddress = p.StreetAddress,
            FullAddress = p.FullAddress,
            Phone = p.Phone,
            Latitude = p.Latitude,
            Longitude = p.Longitude,
            GoogleMapsUrl = mapsUrl,
            Price = stock.Price,
            Quantity = stock.Quantity,
            DistanceKm = Math.Round(distanceKm, 2)
        };
    }
}
