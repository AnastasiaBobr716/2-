using Repit.Infrastructure.Auth;

namespace Repit.Tests.Auth;

// Проверки генерации и проверки паролей без обращения к базе данных.
public class PasswordHasherTests
{
    // Используем реальный хешер, а не подмену, чтобы проверить PBKDF2 целиком.
    private readonly PasswordHasher _hasher = new();

    [Fact]
    public void HashPassword_ProducesUniqueSaltAndExpectedByteLengths()
    {
        // Один и тот же пароль хешируется дважды с независимой случайной солью.
        var first = _hasher.HashPassword("Correct horse battery staple!");
        var second = _hasher.HashPassword("Correct horse battery staple!");

        // Разные соли должны давать разные результаты даже для одинакового пароля.
        Assert.NotEqual(first.Salt, second.Salt);
        Assert.NotEqual(first.Hash, second.Hash);
        // После Base64-декодирования соль и хеш должны иметь ожидаемые размеры.
        Assert.Equal(16, Convert.FromBase64String(first.Salt).Length);
        Assert.Equal(32, Convert.FromBase64String(first.Hash).Length);
    }

    [Fact]
    public void VerifyPassword_ReturnsTrueOnlyForMatchingPassword()
    {
        // Сначала создаём реальную пару хеш-соль для корректного пароля.
        var (hash, salt) = _hasher.HashPassword("StrongPassword1!");

        // Правильный пароль принимается, а пароль с отличающимся символом — нет.
        Assert.True(_hasher.VerifyPassword("StrongPassword1!", hash, salt));
        Assert.False(_hasher.VerifyPassword("StrongPassword2!", hash, salt));
    }

    // Набор входов покрывает пустые параметры и повреждённые Base64-значения.
    [Theory]
    [InlineData("", "aGFzaA==", "c2FsdA==")]
    [InlineData("password", "", "c2FsdA==")]
    [InlineData("password", "aGFzaA==", "")]
    [InlineData("password", "not-base64", "c2FsdA==")]
    [InlineData("password", "aGFzaA==", "not-base64")]
    public void VerifyPassword_ReturnsFalseForMissingOrMalformedValues(
        string password,
        string hash,
        string salt)
    {
        // Некорректная комбинация должна безопасно считаться несовпадением.
        Assert.False(_hasher.VerifyPassword(password, hash, salt));
    }

    // Проверяем отдельно пустой и отсутствующий пароль.
    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void HashPassword_RejectsEmptyPassword(string? password)
    {
        // Создание хеша без пароля должно явно завершаться ArgumentException.
        Assert.Throws<ArgumentException>(() => _hasher.HashPassword(password!));
    }
}
