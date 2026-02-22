namespace Pharmacy.Application.ChangeRequests.DTOs;

public record PharmacyUpdateData
{
    public string? Name { get; init; }
    public string? City { get; init; }
    public string? District { get; init; }
    public string? StreetAddress { get; init; }
    public string? Phone { get; init; }
}
