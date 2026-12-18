namespace Repit.Domain.Interfaces;

/// <summary>
/// Доступ к аутентифицированному пользователю текущего HTTP-запроса.
/// </summary>
public interface ICurrentUserService
{
    /// <summary>Идентификатор пользователя из claims (0 если не аутентифицирован).</summary>
    int UserId { get; }

    /// <summary>Роль пользователя из claims (Guest если не аутентифицирован).</summary>
    string Role { get; }

    /// <summary>true если запрос аутентифицирован.</summary>
    bool IsAuthenticated { get; }
}
