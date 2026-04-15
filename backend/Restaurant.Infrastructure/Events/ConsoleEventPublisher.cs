using Restaurant.Application.Abstractions;

namespace Restaurant.Infrastructure.Events;

public sealed class ConsoleEventPublisher : IEventPublisher
{
    public Task PublishOrderConfirmedAsync(Guid orderId, int tableNumber, decimal total, CancellationToken cancellationToken)
    {
        Console.WriteLine(
            $"Evento PedidoConfirmado => OrderId: {orderId}, Mesa: {tableNumber}, Total: {total}");
        return Task.CompletedTask;
    }
}
