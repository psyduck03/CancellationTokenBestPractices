namespace CancellationDemo;

public sealed class OrderService(ILogger<OrderService> logger)
{
    public async Task<int> SaveAsync(string product, CancellationToken cancellationToken)
    {
        // Before the write: cancelling is safe, nothing has happened yet.
        await Task.Delay(300, cancellationToken);
        var orderId = Random.Shared.Next(1000, 9999);
        logger.LogInformation("Order {OrderId} saved for {Product}", orderId, product);
        return orderId;
    }

    public async Task SendConfirmationAsync(int orderId, CancellationToken cancellationToken)
    {
        await Task.Delay(1000, cancellationToken);
        logger.LogInformation("Confirmation sent for order {OrderId}", orderId);
    }
}
