using System.Text.Json;
using System.Text.Json.Serialization;
using Repit.Domain.Exceptions;
using Repit.Presentation.Common;

namespace Repit.Presentation.Middleware;

/// <summary>
/// Перехватывает все необработанные исключения и возвращает унифицированный ApiResponse.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    /// <summary>
    /// Создаёт middleware.
    /// </summary>
    /// <param name="next">Следующий делегат pipeline.</param>
    /// <param name="logger">Логгер.</param>
    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// Обрабатывает запрос, перехватывая исключения.
    /// </summary>
    /// <param name="context">HTTP-контекст.</param>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (DomainException ex)
        {
            var statusCode = ex.Code == "NOT_FOUND"
                ? StatusCodes.Status404NotFound
                : StatusCodes.Status400BadRequest;

            _logger.LogWarning(ex, "Доменная ошибка {Code}: {Message}", ex.Code, ex.Message);
            await WriteResponseAsync(context, statusCode, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Необработанная ошибка при обработке {Method} {Path}",
                context.Request.Method, context.Request.Path);

            await WriteResponseAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "Внутренняя ошибка сервера. Попробуйте позже.");
        }
    }

    private static async Task WriteResponseAsync(HttpContext context, int statusCode, string message)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json; charset=utf-8";

        var response = ApiResponse<object>.Fail(message);
        await context.Response.WriteAsync(JsonSerializer.Serialize(response, JsonOptions));
    }
}
