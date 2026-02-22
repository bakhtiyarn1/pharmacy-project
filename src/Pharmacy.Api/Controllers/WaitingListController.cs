using MediatR;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.WaitingList.Commands;

namespace Pharmacy.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WaitingListController(IMediator mediator) : ControllerBase
{
    [HttpPost("subscribe")]
    public async Task<IActionResult> Subscribe(
        [FromBody] SubscribeToProductCommand command,
        CancellationToken cancellationToken)
    {
        var id = await mediator.Send(command, cancellationToken);
        return Ok(new { id });
    }
}
