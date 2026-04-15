using Microsoft.AspNetCore.Mvc;
using Restaurant.Api.Contracts;
using Restaurant.Application.DTOs;
using Restaurant.Application.Services;

namespace Restaurant.Api.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController : ControllerBase
{
    private readonly RestaurantService _service;

    public OrdersController(RestaurantService service)
    {
        _service = service;
    }

    [HttpPost("confirm")]
    public async Task<ActionResult<OrderResult>> ConfirmOrder(ConfirmOrderHttpRequest request, CancellationToken cancellationToken)
    {
        var result = await _service.ConfirmOrderAsync(request.ToApplication(), cancellationToken);
        return Ok(result);
    }
}
