using Restaurant.Application.DTOs;

namespace Restaurant.Api.Contracts;

public sealed record CreateProductHttpRequest(string Name, decimal Price, bool IsAvailable);

public sealed record UpdateProductHttpRequest(string Name, decimal Price, bool IsAvailable);

public sealed record AddItemHttpRequest(Guid ProductId, int Quantity);

public sealed record ConfirmOrderHttpRequest(int TableNumber, IReadOnlyCollection<AddItemHttpRequest> Items, bool PaymentConfirmed)
{
    public ConfirmOrderRequest ToApplication() =>
        new(TableNumber, Items.Select(x => new AddItemRequest(x.ProductId, x.Quantity)).ToArray(), PaymentConfirmed);
}
