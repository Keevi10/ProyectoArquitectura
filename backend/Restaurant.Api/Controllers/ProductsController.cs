using Microsoft.AspNetCore.Mvc;
using Restaurant.Api.Contracts;
using Restaurant.Application.DTOs;
using Restaurant.Application.Services;

namespace Restaurant.Api.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController : ControllerBase
{
    private readonly RestaurantService _service;

    public ProductsController(RestaurantService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<ProductDto>>> GetProducts(CancellationToken cancellationToken)
    {
        var products = await _service.GetProductsAsync(cancellationToken);
        return Ok(products);
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> CreateProduct(CreateProductHttpRequest request, CancellationToken cancellationToken)
    {
        var created = await _service.CreateProductAsync(
            new CreateProductRequest(request.Name, request.Price, request.IsAvailable),
            cancellationToken);
        return CreatedAtAction(nameof(GetProducts), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProductDto>> UpdateProduct(Guid id, UpdateProductHttpRequest request, CancellationToken cancellationToken)
    {
        var updated = await _service.UpdateProductAsync(
            new UpdateProductRequest(id, request.Name, request.Price, request.IsAvailable),
            cancellationToken);

        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteProduct(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _service.DeleteProductAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
