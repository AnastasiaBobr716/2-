using System.Diagnostics;

namespace Repit.Presentation.Middleware;

/// <summary>
/// Логирует запрос до и после выполнения, включая статус и длительность.
/// </summary>
public class RequestLoggingMiddleware
{
    private static readonly string[] LoggedHeaders =
    {
        "Accept",
        "User-Agent",
        "Content-Type"
    };

    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    /// <summary>
    /// Создаёт middleware.
    /// </summary>
    /// <param name="next">Следующий делегат pipeline.</param>
    /// <param name="logger">Логгер.</param>
    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// Логирует запрос до и после выполнения.
    /// </summary>
    /// <param name="context">HTTP-контекст.</param>
    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var method = context.Request.Method;
        var path = context.Request.Path;
        var query = context.Request.QueryString;

        var headers = string.Join(", ",
            LoggedHeaders
                .Where(h => context.Request.Headers.ContainsKey(h))
                .Select(h => $"{h}: {context.Request.Headers[h]}"));

        _logger.LogInformation("→ {Method} {Path}{Query} [{Headers}]", method, path, query, headers);

        await _next(context);

        stopwatch.Stop();
        _logger.LogInformation(
            "[{Timestamp:yyyy-MM-dd HH:mm:ss}] {Method} {Path}{Query} → {StatusCode} {StatusText} ({Elapsed} ms)",
            DateTime.Now,
            method,
            path,
            query,
            context.Response.StatusCode,
            ReasonPhrase(context.Response.StatusCode),
            stopwatch.ElapsedMilliseconds);
    }

    private static string ReasonPhrase(int statusCode) => statusCode switch
    {
        200 => "OK",
        201 => "Created",
        204 => "No Content",
        400 => "Bad Request",
        401 => "Unauthorized",
        403 => "Forbidden",
        404 => "Not Found",
        500 => "Internal Server Error",
        _ => string.Empty
    };
}
