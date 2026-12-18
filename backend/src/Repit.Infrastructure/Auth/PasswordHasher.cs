using System.Security.Cryptography;
using System.Text;
using Repit.Domain.Interfaces;

namespace Repit.Infrastructure.Auth;

/// <summary>
/// PBKDF2-SHA256 хеширование паролей.
/// Параметры: 100000 итераций (OWASP 2023), соль 16 байт (NIST),
/// выход 32 байта (SHA-256). Встроено в .NET, без внешних пакетов.
/// </summary>
public class PasswordHasher : IPasswordHasher
{
    private const int SaltBytes = 16;
    private const int HashBytes = 32;
    private const int Iterations = 100_000;
    private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA256;

    /// <inheritdoc />
    public (string Hash, string Salt) HashPassword(string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            throw new ArgumentException("Пароль не может быть пустым.", nameof(password));
        }

        var saltBytes = RandomNumberGenerator.GetBytes(SaltBytes);
        var hashBytes = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password), saltBytes, Iterations, Algorithm, HashBytes);

        return (
            Hash: Convert.ToBase64String(hashBytes),
            Salt: Convert.ToBase64String(saltBytes)
        );
    }

    /// <inheritdoc />
    public bool VerifyPassword(string password, string storedHash, string storedSalt)
    {
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash) ||
            string.IsNullOrEmpty(storedSalt))
        {
            return false;
        }

        try
        {
            var saltBytes = Convert.FromBase64String(storedSalt);
            var storedHashBytes = Convert.FromBase64String(storedHash);
            var computedHashBytes = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(password), saltBytes, Iterations, Algorithm, HashBytes);

            return CryptographicOperations.FixedTimeEquals(computedHashBytes, storedHashBytes);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
