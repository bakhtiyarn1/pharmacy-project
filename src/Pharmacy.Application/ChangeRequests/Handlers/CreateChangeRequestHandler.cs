using System.Text.Json;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.ChangeRequests.Commands;
using Pharmacy.Application.Interfaces;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.ChangeRequests.Handlers;

public class CreateChangeRequestHandler(IPharmacyDbContext context)
    : IRequestHandler<CreateChangeRequestCommand, Guid>
{
    public async Task<Guid> Handle(CreateChangeRequestCommand request, CancellationToken cancellationToken)
    {
        var pharmacy = await context.Pharmacies
            .FirstOrDefaultAsync(p => p.Id == request.PharmacyId, cancellationToken)
            ?? throw new ApplicationException("Pharmacy not found");

        if (pharmacy.OwnerId != request.OwnerId)
            throw new UnauthorizedAccessException("You do not own this pharmacy");

        var changeRequest = new PharmacyChangeRequest
        {
            PharmacyId = request.PharmacyId,
            OwnerId = request.OwnerId,
            NewDataJson = JsonSerializer.Serialize(request.UpdateData),
            Status = ChangeRequestStatus.Pending
        };

        context.ChangeRequests.Add(changeRequest);
        await context.SaveChangesAsync(cancellationToken);

        return changeRequest.Id;
    }
}
