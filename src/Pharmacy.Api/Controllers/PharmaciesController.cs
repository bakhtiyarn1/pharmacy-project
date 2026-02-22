using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Pharmacies.Queries;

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
}
