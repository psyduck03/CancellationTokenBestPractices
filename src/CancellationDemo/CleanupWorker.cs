namespace CancellationDemo;

// A background service stops cleanly when it uses stoppingToken everywhere.
public sealed class CleanupWorker(ILogger<CleanupWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("Cleanup ran at {Time:T}", DateTimeOffset.Now);

            try
            {
                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                // The host is shutting down. Not an error.
                break;
            }
        }

        logger.LogInformation("Cleanup worker stopped");
    }
}
