using Repit.Domain.Entities;

namespace Repit.Domain.Interfaces;

/// <summary>
/// Сервис аутентификации: проверка пароля и установка пароля пользователю.
/// </summary>
public interface IAuthService
{
    /// <summary>Аутентифицирует пользователя по email и паролю. Возвращает User или null.</summary>
    Task<User?> AuthenticateAsync(string email, string password, CancellationToken ct);

    /// <summary>Устанавливает пароль пользователя (хеширует и сохраняет).</summary>
    Task<bool> SetPasswordAsync(int userId, string password, CancellationToken ct);
}
