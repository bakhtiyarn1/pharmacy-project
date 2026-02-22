using MediatR;
using Pharmacy.Application.ChangeRequests.DTOs;

namespace Pharmacy.Application.ChangeRequests.Commands;

public record CreateChangeRequestCommand(
    Guid PharmacyId,
    Guid OwnerId,
    PharmacyUpdateData UpdateData) : IRequest<Guid>;
