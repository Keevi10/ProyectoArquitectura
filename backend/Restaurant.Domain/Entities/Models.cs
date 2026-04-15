namespace Restaurant.Domain.Entities;

public enum OrderStatus
{
    Recibido = 1
}

public sealed class Product
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public bool IsAvailable { get; init; }
}

public sealed class DiningTable
{
    public int Number { get; init; }
    public bool IsActive { get; init; }
    public bool IsOccupied { get; init; }
}

public sealed class OrderItem
{
    public Guid ProductId { get; init; }
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
}

public sealed class Order
{
    public Guid Id { get; init; }
    public int TableNumber { get; init; }
    public decimal Total { get; init; }
    public OrderStatus Status { get; init; }
    public DateTime CreatedAtUtc { get; init; }
    public IReadOnlyCollection<OrderItem> Items { get; init; } = Array.Empty<OrderItem>();
}
