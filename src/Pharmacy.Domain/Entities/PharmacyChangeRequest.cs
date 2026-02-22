namespace Pharmacy.Domain.Entities;

public class PharmacyChangeRequest
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid PharmacyId { get; set; }
    public Guid OwnerId { get; set; }
    public required string NewDataJson { get; set; }
    public ChangeRequestStatus Status { get; set; } = ChangeRequestStatus.Pending;
    public string? AdminComment { get; set; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; set; }

    public PharmacyEntity Pharmacy { get; set; } = null!;
}
