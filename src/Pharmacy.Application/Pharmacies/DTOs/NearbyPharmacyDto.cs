using System.Globalization;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.Pharmacies.DTOs;

public record NearbyPharmacyDto
{
    public Guid PharmacyId { get; init; }
    public required string PharmacyName { get; init; }
    public required string Address { get; init; }
    public string? Phone { get; init; }
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public string GoogleMapsUrl { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public int Quantity { get; init; }
    public double DistanceKm { get; init; }

    public static NearbyPharmacyDto FromStock(Stock stock, double distanceKm) => new()
    {
        PharmacyId = stock.Pharmacy.Id,
        PharmacyName = stock.Pharmacy.Name,
        Address = stock.Pharmacy.Address,
        Phone = stock.Pharmacy.Phone,
        Latitude = stock.Pharmacy.Latitude,
        Longitude = stock.Pharmacy.Longitude,
        GoogleMapsUrl = $"https://www.google.com/maps/dir/?api=1&destination={stock.Pharmacy.Latitude.ToString(CultureInfo.InvariantCulture)},{stock.Pharmacy.Longitude.ToString(CultureInfo.InvariantCulture)}",
        Price = stock.Price,
        Quantity = stock.Quantity,
        DistanceKm = Math.Round(distanceKm, 2)
    };
}
