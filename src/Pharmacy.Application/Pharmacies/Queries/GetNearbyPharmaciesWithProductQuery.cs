using MediatR;
using Pharmacy.Application.Pharmacies.DTOs;

namespace Pharmacy.Application.Pharmacies.Queries;

public record GetNearbyPharmaciesWithProductQuery(
    Guid ProductId,
    double UserLat,
    double UserLon,
    double RadiusInKm = 10
) : IRequest<IReadOnlyList<NearbyPharmacyDto>>;
