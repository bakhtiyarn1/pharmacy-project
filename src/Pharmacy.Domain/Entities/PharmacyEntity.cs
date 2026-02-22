namespace Pharmacy.Domain.Entities;

public class PharmacyEntity
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; set; }
    public required string Address { get; set; }
    public string? Phone { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Stock> Stocks { get; set; } = [];
}
