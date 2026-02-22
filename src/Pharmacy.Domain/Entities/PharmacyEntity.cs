namespace Pharmacy.Domain.Entities;

public class PharmacyEntity
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; set; }
    public required string City { get; set; }
    public string? District { get; set; }
    public required string StreetAddress { get; set; }
    public string? Phone { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public bool IsActive { get; set; } = true;
    public Guid? OwnerId { get; set; }

    public string FullAddress => District is not null
        ? $"{StreetAddress}, {District}, {City}"
        : $"{StreetAddress}, {City}";

    public ICollection<Stock> Stocks { get; set; } = [];
    public ICollection<PharmacyChangeRequest> ChangeRequests { get; set; } = [];
}
