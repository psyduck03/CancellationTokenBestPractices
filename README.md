# CancellationToken best practices in ASP.NET Core

A small .NET 10 minimal API that shows what happens when a request is cancelled.

| Endpoint | Shows |
|---|---|
| `GET /report` | Token passed down: work stops when the client disconnects |
| `GET /report-no-token` | Same work without the token: it keeps running after the client has left |
| `GET /report-timeout` | Your own timeout, linked to the request token, returns 504 |
| `POST /orders?product=...` | No request token after the point of no return |

A `BackgroundService` (`CleanupWorker`) also shows how `stoppingToken` gives a clean shutdown.

## Run

```bash
dotnet run --project src/CancellationDemo
```

## Try it

Each report takes about 5 seconds (10 steps of 500 ms). Cancel the request after 2 seconds and watch the console:

```bash
curl --max-time 2 http://localhost:5100/report
curl --max-time 2 http://localhost:5100/report-no-token
curl http://localhost:5100/report-timeout
curl -X POST "http://localhost:5100/orders?product=Laptop"
```

- `/report` stops at step 3 or 4 and logs that the client disconnected.
- `/report-no-token` keeps logging until step 10, even though nobody is waiting.
- `/report-timeout` stops after 2 seconds and returns `504`.
- Press `Ctrl+C`: the cleanup worker logs that it stopped.
