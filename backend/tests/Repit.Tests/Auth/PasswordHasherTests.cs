using Repit.Infrastructure.Auth;

namespace Repit.Tests.Auth;

public class PasswordHasherTests
{
    private readonly PasswordHasher _hasher = new();

    [Fact]
    public void HashPassword_ProducesUniqueSaltAndExpectedByteLengths()
    {
        var first = _hasher.HashPassword("Correct horse battery staple!");
        var second = _hasher.HashPassword("Correct horse battery staple!");

        Assert.NotEqual(first.Salt, second.Salt);
        Assert.NotEqual(first.Hash, second.Hash);
        Assert.Equal(16, Convert.FromBase64String(first.Salt).Length);
        Assert.Equal(32, Convert.FromBase64String(first.Hash).Length);
    }

    [Fact]
    public void VerifyPassword_ReturnsTrueOnlyForMatchingPassword()
    {
        var (hash, salt) = _hasher.HashPassword("StrongPassword1!");

        Assert.True(_hasher.VerifyPassword("StrongPassword1!", hash, salt));
        Assert.False(_hasher.VerifyPassword("StrongPassword2!", hash, salt));
    }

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
        Assert.False(_hasher.VerifyPassword(password, hash, salt));
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void HashPassword_RejectsEmptyPassword(string? password)
    {
        Assert.Throws<ArgumentException>(() => _hasher.HashPassword(password!));
    }
}
