using MediatR;

namespace Pharmacy.Application.ChangeRequests.Commands;

public record ApproveChangeRequestCommand(
    Guid ChangeRequestId,
    string? AdminComment,
    bool IsApproved) : IRequest<Unit>;
