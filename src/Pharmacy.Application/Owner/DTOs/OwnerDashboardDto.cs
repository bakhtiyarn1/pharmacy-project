namespace Pharmacy.Application.Owner.DTOs;

public record OwnerDashboardDto
{
    public int PharmacyCount { get; init; }
    public int TotalProducts { get; init; }
    public decimal AveragePrice { get; init; }
    public int PendingRequests { get; init; }
    public IReadOnlyList<PharmacySummaryDto> Pharmacies { get; init; } = [];
}

public record PharmacySummaryDto
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Address { get; init; }
    public bool IsActive { get; init; }
    public int StockCount { get; init; }
    public int PendingChangeRequests { get; init; }
}
