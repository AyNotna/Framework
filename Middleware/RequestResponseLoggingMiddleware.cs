using System.Text;

namespace ComicCollection.Middleware;

public class RequestResponseLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestResponseLoggingMiddleware> _logger;

    public RequestResponseLoggingMiddleware(RequestDelegate next, ILogger<RequestResponseLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var requestId = context.TraceIdentifier;
        var request = await FormatRequest(context.Request);
        _logger.LogInformation("Request {RequestId}: {Method} {Path} - Body: {Body}", 
            requestId, context.Request.Method, context.Request.Path, request);

        var originalBodyStream = context.Response.Body;
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        await _next(context);

        var response = await FormatResponse(context.Response);
        _logger.LogInformation("Response {RequestId}: Status {StatusCode} - Body: {Body}", 
            requestId, context.Response.StatusCode, response);

        await responseBody.CopyToAsync(originalBodyStream);
    }

    private async Task<string> FormatRequest(HttpRequest request)
    {
        request.EnableBuffering();
        var buffer = new byte[request.ContentLength ?? 0];
        await request.Body.ReadExactlyAsync(buffer, 0, buffer.Length);
        request.Body.Position = 0;
        return Encoding.UTF8.GetString(buffer);
    }

    private async Task<string> FormatResponse(HttpResponse response)
    {
        response.Body.Seek(0, SeekOrigin.Begin);
        var text = await new StreamReader(response.Body).ReadToEndAsync();
        response.Body.Seek(0, SeekOrigin.Begin);
        return text;
    }
}