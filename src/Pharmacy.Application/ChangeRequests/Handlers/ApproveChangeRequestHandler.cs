using System.Text.Json;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Pharmacy.Application.ChangeRequests.Commands;
using Pharmacy.Application.ChangeRequests.DTOs;
using Pharmacy.Application.Interfaces;
using Pharmacy.Domain.Entities;

namespace Pharmacy.Application.ChangeRequests.Handlers;

public class ApproveChangeRequestHandler(IPharmacyDbContext context)
    : IRequestHandler<ApproveChangeRequestCommand, Unit>
{
    public async Task<Unit> Handle(ApproveChangeRequestCommand request, CancellationToken cancellationToken)
    {
        var changeRequest = await context.ChangeRequests
            .Include(cr => cr.Pharmacy)
            .FirstOrDefaultAsync(cr => cr.Id == request.ChangeRequestId, cancellationToken)
            ?? throw new ApplicationException("Change request not found");

        if (changeRequest.Status != ChangeRequestStatus.Pending)
            throw new ApplicationException("Change request has already been reviewed");

        changeRequest.AdminComment = request.AdminComment;
        changeRequest.ReviewedAt = DateTime.UtcNow;

        if (request.IsApproved)
        {
            changeRequest.Status = ChangeRequestStatus.Approved;

            var updateData = JsonSerializer.Deserialize<PharmacyUpdateData>(changeRequest.NewDataJson);
            if (updateData is not null)
            {
                var pharmacy = changeRequest.Pharmacy;

                if (updateData.Name is not null)
                    pharmacy.Name = updateData.Name;
                if (updateData.Address is not null)
                    pharmacy.Address = updateData.Address;
                if (updateData.Phone is not null)
                    pharmacy.Phone = updateData.Phone;
            }
        }
        else
        {
            changeRequest.Status = ChangeRequestStatus.Rejected;
        }

        await context.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
