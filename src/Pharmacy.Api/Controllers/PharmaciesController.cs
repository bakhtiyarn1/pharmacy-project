using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Pharmacies.Queries;
using Pharmacy.Application.Stocks.Commands;

namespace Pharmacy.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PharmaciesController(IMediator mediator) : ControllerBase
{
    [HttpGet("nearby")]
    public async Task<IActionResult> GetNearbyWithProduct(
        [FromQuery] Guid productId,
        [FromQuery] double lat,
        [FromQuery] double lon,
        [FromQuery] double radiusKm = 10,
        CancellationToken cancellationToken = default)
    {
        var query = new GetNearbyPharmaciesWithProductQuery(productId, lat, lon, radiusKm);
        var result = await mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpPut("{pharmacyId:guid}/stock")]
    [Authorize(Roles = "PharmacyOwner")]
    public async Task<IActionResult> UpdateStock(
        Guid pharmacyId,
        [FromBody] UpdateStockRequest request,
        CancellationToken cancellationToken)
    {
        var ownerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var command = new UpdateStockCommand(
            pharmacyId,
            request.ProductId,
            request.Price,
            request.Quantity,
            ownerId);

        await mediator.Send(command, cancellationToken);
        return NoContent();
    }
}

public record UpdateStockRequest(Guid ProductId, decimal Price, int Quantity);
