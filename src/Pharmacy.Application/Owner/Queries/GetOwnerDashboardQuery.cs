using MediatR;
using Pharmacy.Application.Owner.DTOs;

namespace Pharmacy.Application.Owner.Queries;

public record GetOwnerDashboardQuery(Guid OwnerId) : IRequest<OwnerDashboardDto>;
