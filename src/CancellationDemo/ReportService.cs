namespace CancellationDemo;

// Simulates slow work: 10 steps of 500 ms. Each step stands in for a query or an HTTP call.
public sealed class ReportService(ILogger<ReportService> logger)
{
    public async Task<string> GenerateAsync(string name, CancellationToken cancellationToken)
    {
        for (var step = 1; step <= 10; step++)
        {
            // Passing the token down is what makes cancellation work.
            await Task.Delay(500, cancellationToken);
            logger.LogInformation("[{Report}] step {Step}/10", name, step);
        }

        return $"Report '{name}' is ready";
    }
}
