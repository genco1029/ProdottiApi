using System.Diagnostics;

namespace ProdottiApi.Middleware;

public class CreationIdMiddleware(RequestDelegate _next, ILogger<RequestTimingMiddleware> _logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        _logger.LogInformation("Adding new header to request");
        context.Request.Headers.Append("X-Correlation-Id", "id");
        await _next(context);
    }
}
