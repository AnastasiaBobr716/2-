using Repit.Domain.Entities;
using Repit.Domain.Interfaces;

namespace Repit.Infrastructure.Auth;

/// <summary>
/// Реализация IAuthService: проверяет пароль через IPasswordHasher,
/// устанавливает пароль через IUserRepository.
/// </summary>
public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    /// <summary>
    /// Создаёт сервис аутентификации.
    /// </summary>
    /// <param name="userRepository">Репозиторий пользователей.</param>
    /// <param name="passwordHasher">Хешер паролей.</param>
    public AuthService(IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    /// <inheritdoc />
    public async Task<User?> AuthenticateAsync(string email, string password, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
        {
            return null;
        }

        var user = await _userRepository.GetByEmailAsync(email, ct);
        if (user is null || !user.IsActive)
        {
            return null;
        }

        if (string.IsNullOrEmpty(user.PasswordHash) || string.IsNullOrEmpty(user.PasswordSalt))
        {
            return null; // у пользователя нет пароля — логин запрещён
        }

        var valid = _passwordHasher.VerifyPassword(password, user.PasswordHash, user.PasswordSalt);
        return valid ? user : null;
    }

    /// <inheritdoc />
    public async Task<bool> SetPasswordAsync(int userId, string password, CancellationToken ct)
    {
        var user = await _userRepository.GetByIdAsync(userId, ct);
        if (user is null)
        {
            return false;
        }

        var (hash, salt) = _passwordHasher.HashPassword(password);
        user.PasswordHash = hash;
        user.PasswordSalt = salt;

        var updated = await _userRepository.UpdateAsync(user, ct);
        return updated is not null;
    }
}
