using Restaurant.Application.Abstractions;
using Restaurant.Application.DTOs;
using Restaurant.Domain.Entities;

namespace Restaurant.Application.Services;

public sealed class RestaurantService
{
    private readonly IRestaurantRepository _repository;
    private readonly IEventPublisher _eventPublisher;

    public RestaurantService(IRestaurantRepository repository, IEventPublisher eventPublisher)
    {
        _repository = repository;
        _eventPublisher = eventPublisher;
    }

    public async Task<IReadOnlyCollection<ProductDto>> GetProductsAsync(CancellationToken cancellationToken)
    {
        var products = await _repository.GetProductsAsync(cancellationToken);
        return products.Select(MapProduct).ToArray();
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductRequest request, CancellationToken cancellationToken)
    {
        ValidateProduct(request.Name, request.Price);
        var product = await _repository.CreateProductAsync(request, cancellationToken);
        return MapProduct(product);
    }

    public async Task<ProductDto?> UpdateProductAsync(UpdateProductRequest request, CancellationToken cancellationToken)
    {
        ValidateProduct(request.Name, request.Price);
        var product = await _repository.UpdateProductAsync(request, cancellationToken);
        return product is null ? null : MapProduct(product);
    }

    public Task<bool> DeleteProductAsync(Guid productId, CancellationToken cancellationToken) =>
        _repository.DeleteProductAsync(productId, cancellationToken);

    public async Task<OrderResult> ConfirmOrderAsync(ConfirmOrderRequest request, CancellationToken cancellationToken)
    {
        if (request.TableNumber <= 0)
        {
            throw new InvalidOperationException("La mesa debe ser mayor a cero.");
        }

        if (request.Items.Count == 0)
        {
            throw new InvalidOperationException("El pedido debe tener al menos un item.");
        }

        if (!request.PaymentConfirmed)
        {
            throw new InvalidOperationException("El pago debe estar confirmado.");
        }

        var table = await _repository.GetTableAsync(request.TableNumber, cancellationToken);
        if (table is null || !table.IsActive)
        {
            throw new InvalidOperationException("La mesa no está activa.");
        }

        var productIds = request.Items.Select(i => i.ProductId).Distinct().ToArray();
        var products = await _repository.GetProductsByIdsAsync(productIds, cancellationToken);
        var productsMap = products.ToDictionary(x => x.Id);

        var orderItems = new List<OrderItem>();
        decimal total = 0;

        foreach (var item in request.Items)
        {
            if (!productsMap.TryGetValue(item.ProductId, out var product) || !product.IsAvailable)
            {
                throw new InvalidOperationException($"Producto no disponible: {item.ProductId}");
            }

            if (item.Quantity <= 0)
            {
                throw new InvalidOperationException("La cantidad debe ser mayor a cero.");
            }

            orderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = product.Price
            });

            total += product.Price * item.Quantity;
        }

        var orderId = await _repository.CreateOrderAsync(request.TableNumber, total, orderItems, cancellationToken);
        await _eventPublisher.PublishOrderConfirmedAsync(orderId, request.TableNumber, total, cancellationToken);
        await _repository.SetTableOccupiedAsync(request.TableNumber, cancellationToken);

        return new OrderResult(orderId, total, OrderStatus.Recibido.ToString().ToUpperInvariant(), "PedidoConfirmado");
    }

    private static ProductDto MapProduct(Product product) =>
        new(product.Id, product.Name, product.Price, product.IsAvailable);

    private static void ValidateProduct(string name, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidOperationException("El nombre del producto es obligatorio.");
        }

        if (price <= 0)
        {
            throw new InvalidOperationException("El precio debe ser mayor a cero.");
        }
    }
}
