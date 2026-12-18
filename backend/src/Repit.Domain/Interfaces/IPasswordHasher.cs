namespace Repit.Domain.Interfaces;

/// <summary>
/// Подсистема хеширования паролей: вычисление PBKDF2-хеша и проверка пароля.
/// </summary>
public interface IPasswordHasher
{
    /// <summary>Хеширует пароль. Возвращает (hashBase64, saltBase64).</summary>
    (string Hash, string Salt) HashPassword(string password);

    /// <summary>Проверяет пароль против сохранённых хеша и соли.</summary>
    bool VerifyPassword(string password, string storedHash, string storedSalt);
}
