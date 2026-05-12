using System.Diagnostics;

namespace ComicCollection.Middleware;

public class PerformanceMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<PerformanceMiddleware> _logger;

    public PerformanceMiddleware(RequestDelegate next, ILogger<PerformanceMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var requestId = context.TraceIdentifier;

        await _next(context);

        stopwatch.Stop();
        _logger.LogInformation("Performance {RequestId}: {Method} {Path} executed in {ElapsedMs} ms",
            requestId, context.Request.Method, context.Request.Path, stopwatch.ElapsedMilliseconds);
    }
}