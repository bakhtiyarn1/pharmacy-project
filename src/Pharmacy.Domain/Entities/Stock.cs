namespace Pharmacy.Domain.Entities;

public class Stock
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid PharmacyId { get; set; }
    public Guid ProductId { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }

    public PharmacyEntity Pharmacy { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
