using CancellationDemo;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ReportService>();
builder.Services.AddSingleton<OrderService>();
builder.Services.AddHostedService<CleanupWorker>();

var app = builder.Build();

// 1. Accept the token and pass it down.
// Minimal APIs bind CancellationToken to HttpContext.RequestAborted:
// it fires when the client disconnects.
app.MapGet("/report", async (ReportService reports, ILogger<Program> logger, CancellationToken ct) =>
{
    try
    {
        return Results.Ok(await reports.GenerateAsync("with-token", ct));
    }
    catch (OperationCanceledException) when (ct.IsCancellationRequested)
    {
        // The client is gone. Log it as information, not as an error.
        logger.LogInformation("[with-token] client disconnected, work stopped");
        return Results.Empty;
    }
});

// The same work without the token: it keeps running after the client has left.
app.MapGet("/report-no-token", async (ReportService reports) =>
    Results.Ok(await reports.GenerateAsync("no-token", CancellationToken.None)));

// 2. Add your own timeout by linking it to the request token.
app.MapGet("/report-timeout", async (ReportService reports, ILogger<Program> logger, CancellationToken ct) =>
{
    using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
    cts.CancelAfter(TimeSpan.FromSeconds(2));

    try
    {
        return Results.Ok(await reports.GenerateAsync("timeout", cts.Token));
    }
    catch (OperationCanceledException) when (!ct.IsCancellationRequested)
    {
        // Our timeout fired, the client is still waiting: tell it.
        logger.LogWarning("[timeout] report took longer than 2 seconds");
        return Results.StatusCode(StatusCodes.Status504GatewayTimeout);
    }
});

// 3. After the point of no return, stop passing the request token.
app.MapPost("/orders", async (string product, OrderService orders, CancellationToken ct) =>
{
    var orderId = await orders.SaveAsync(product, ct);

    // The order is saved. If the client disconnects now, the customer
    // must still get the confirmation, so the request token is not used here.
    await orders.SendConfirmationAsync(orderId, CancellationToken.None);

    return Results.Created($"/orders/{orderId}", new { orderId, product });
});

app.Run();
