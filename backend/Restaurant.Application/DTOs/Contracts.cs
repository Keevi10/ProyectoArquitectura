namespace Restaurant.Application.DTOs;

public sealed record ProductDto(Guid Id, string Name, decimal Price, bool IsAvailable);

public sealed record CreateProductRequest(string Name, decimal Price, bool IsAvailable);

public sealed record UpdateProductRequest(Guid Id, string Name, decimal Price, bool IsAvailable);

public sealed record AddItemRequest(Guid ProductId, int Quantity);

public sealed record ConfirmOrderRequest(int TableNumber, IReadOnlyCollection<AddItemRequest> Items, bool PaymentConfirmed);

public sealed record OrderResult(Guid OrderId, decimal Total, string Status, string EventName);
