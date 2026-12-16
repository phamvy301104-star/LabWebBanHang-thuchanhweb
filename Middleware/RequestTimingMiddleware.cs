using System.Diagnostics;

namespace Lab2WebBanHang.Middleware;

public class RequestTimingMiddleware(
    RequestDelegate next,
    ILogger<RequestTimingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            await next(context);
        }
        finally
        {
            stopwatch.Stop();
            var elapsed = stopwatch.ElapsedMilliseconds;
            logger.LogInformation(
                "HTTP {Method} {Path} -> {StatusCode} trong {ElapsedMs} ms",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                elapsed);

            if (elapsed > 500)
            {
                logger.LogWarning(
                    "Request {Path} xử lý quá 500 ms: {ElapsedMs} ms",
                    context.Request.Path,
                    elapsed);
            }
        }
    }
}
