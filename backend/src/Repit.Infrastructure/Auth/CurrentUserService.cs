using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Repit.Domain.Interfaces;

namespace Repit.Infrastructure.Auth;

/// <summary>
/// Извлекает данные текущего пользователя из HttpContext.User claims.
/// </summary>
public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _accessor;

    /// <summary>
    /// Создаёт сервис текущего пользователя.
    /// </summary>
    /// <param name="accessor">Аксессор HTTP-контекста.</param>
    public CurrentUserService(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }

    /// <inheritdoc />
    public int UserId
    {
        get
        {
            var sub = _accessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                   ?? _accessor.HttpContext?.User?.FindFirst("sub")?.Value;
            return int.TryParse(sub, out var id) ? id : 0;
        }
    }

    /// <inheritdoc />
    public string Role =>
        _accessor.HttpContext?.User?.FindFirst(ClaimTypes.Role)?.Value ?? "Guest";

    /// <inheritdoc />
    public bool IsAuthenticated =>
        _accessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
}
