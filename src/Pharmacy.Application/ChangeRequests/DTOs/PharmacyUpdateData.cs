namespace Pharmacy.Application.ChangeRequests.DTOs;

public record PharmacyUpdateData
{
    public string? Name { get; init; }
    public string? Address { get; init; }
    public string? Phone { get; init; }
}
