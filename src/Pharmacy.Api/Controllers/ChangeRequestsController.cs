using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.ChangeRequests.Commands;
using Pharmacy.Application.ChangeRequests.DTOs;

namespace Pharmacy.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ChangeRequestsController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "PharmacyOwner")]
    public async Task<IActionResult> Create(
        [FromBody] CreateChangeRequestRequest request,
        CancellationToken cancellationToken)
    {
        var ownerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var command = new CreateChangeRequestCommand(
            request.PharmacyId,
            ownerId,
            request.UpdateData);

        var changeRequestId = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(Create), new { id = changeRequestId }, new { id = changeRequestId });
    }

    [HttpPost("review")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Review(
        [FromBody] ApproveChangeRequestCommand command,
        CancellationToken cancellationToken)
    {
        await mediator.Send(command, cancellationToken);
        return Ok();
    }
}

public record CreateChangeRequestRequest(Guid PharmacyId, PharmacyUpdateData UpdateData);
