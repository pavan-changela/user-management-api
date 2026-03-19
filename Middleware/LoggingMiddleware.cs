using System.Diagnostics;

namespace UserManagementAPI.Middleware;

/// <summary>
/// Logs every incoming request (method + path) and the outgoing response
/// (status code + elapsed ms) for auditing purposes.
/// Registered LAST in the pipeline so it captures the final status code
/// after auth and error handling have already run.
/// </summary>
public class LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var sw = Stopwatch.StartNew();

        logger.LogInformation(
            "Incoming  {Method} {Path}",
            context.Request.Method,
            context.Request.Path);

        await next(context);

        sw.Stop();

        logger.LogInformation(
            "Outgoing  {Method} {Path} → {StatusCode} ({Elapsed}ms)",
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,
            sw.ElapsedMilliseconds);
    }
}
