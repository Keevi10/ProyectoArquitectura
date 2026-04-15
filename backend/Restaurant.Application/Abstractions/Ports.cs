using Restaurant.Application.DTOs;
using Restaurant.Domain.Entities;

namespace Restaurant.Application.Abstractions;

public interface IRestaurantRepository
{
    Task<IReadOnlyCollection<Product>> GetProductsAsync(CancellationToken cancellationToken);
    Task<Product> CreateProductAsync(CreateProductRequest request, CancellationToken cancellationToken);
    Task<Product?> UpdateProductAsync(UpdateProductRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteProductAsync(Guid productId, CancellationToken cancellationToken);
    Task<DiningTable?> GetTableAsync(int tableNumber, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<Product>> GetProductsByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken);
    Task<Guid> CreateOrderAsync(int tableNumber, decimal total, IReadOnlyCollection<OrderItem> items, CancellationToken cancellationToken);
    Task SetTableOccupiedAsync(int tableNumber, CancellationToken cancellationToken);
}

public interface IEventPublisher
{
    Task PublishOrderConfirmedAsync(Guid orderId, int tableNumber, decimal total, CancellationToken cancellationToken);
}
