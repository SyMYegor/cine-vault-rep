using System.Diagnostics;

namespace CineVault.Presentation.Middleware;

// ЛР9, завдання 6. Вимірювання часу HTTP-запитів. Єгор Садковий.
public sealed partial class PerformanceLoggingMiddleware(
    RequestDelegate next,
    ILogger<PerformanceLoggingMiddleware> logger)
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
            var method = context.Request.Method;
            var path = context.Request.Path.Value ?? string.Empty;
            var duration = stopwatch.ElapsedMilliseconds;

            RequestCompleted(logger, method, path, context.Response.StatusCode, duration);

            if (duration > 500)
            {
                SlowRequest(logger, method, path, duration);
            }
        }
    }

    // ЛР9, завдання 7. Генерація методів логування під час збірки. Єгор Садковий.
    [LoggerMessage(EventId = 9001, Level = LogLevel.Information,
        Message = "HTTP {Method} {Path} responded {StatusCode} in {Duration}ms")]
    private static partial void RequestCompleted(
        ILogger logger, string method, string path, int statusCode, long duration);

    [LoggerMessage(EventId = 9002, Level = LogLevel.Warning,
        Message = "Slow request detected: {Method} {Path} took {Duration}ms")]
    private static partial void SlowRequest(
        ILogger logger, string method, string path, long duration);
}
