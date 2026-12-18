using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Repit.Domain.Entities;
using Repit.Domain.Enums;
using Repit.Infrastructure.Auth;
using Repit.Infrastructure.Configuration;

namespace Repit.Tests.Auth;

// Проверяет содержимое JWT и правила его криптографической валидации.
public class JwtTokenServiceTests
{
    // Тестовый ключ достаточно длинный для HMAC и не используется вне тестов.
    private const string SecretKey = "a-test-signing-key-with-at-least-32-bytes";

    // Общая конфигурация издателя, аудитории, срока действия и ключа.
    private static JwtSettings CreateSettings() => new()
    {
        Issuer = "repit-tests",
        Audience = "repit-test-client",
        ExpiryMinutes = 20,
        SecretKey = SecretKey
    };

    // Пользователь, чьи данные должны попасть в claims токена.
    private static User CreateUser() => new()
    {
        Id = 29,
        FirstName = "Ольга",
        LastName = "Смирнова",
        Email = "olga@example.com",
        Role = UserRole.Manager
    };

    [Fact]
    public void GenerateToken_ContainsIdentityClaimsAndConfiguredIssuerAndAudience()
    {
        // Создаём сервис и читаем сформированную строку JWT обратно в объект.
        var settings = CreateSettings();
        var service = new JwtTokenService(Options.Create(settings));
        var token = new JwtSecurityTokenHandler().ReadJwtToken(service.GenerateToken(CreateUser()));

        // Проверяем издателя, аудиторию и идентификатор субъекта.
        Assert.Equal(settings.Issuer, token.Issuer);
        Assert.Contains(settings.Audience, token.Audiences);
        Assert.Equal("29", token.Subject);
        // Проверяем email, отображаемое имя, роль и уникальный id токена.
        Assert.Equal("olga@example.com", token.Claims.Single(c => c.Type == JwtRegisteredClaimNames.Email).Value);
        Assert.Equal("Ольга Смирнова", token.Claims.Single(c => c.Type == ClaimTypes.Name).Value);
        Assert.Equal(UserRole.Manager.ToString(), token.Claims.Single(c => c.Type == ClaimTypes.Role).Value);
        Assert.False(string.IsNullOrWhiteSpace(token.Claims.Single(c => c.Type == JwtRegisteredClaimNames.Jti).Value));
        // Срок действия созданного токена должен быть в будущем.
        Assert.True(token.ValidTo > DateTime.UtcNow);
    }

    [Fact]
    public void GetValidationParameters_AcceptsTokenSignedWithConfiguredKey()
    {
        // Выпускаем токен тем же сервисом, параметры которого используем для проверки.
        var service = new JwtTokenService(Options.Create(CreateSettings()));
        var token = service.GenerateToken(CreateUser());

        // Валидатор должен принять токен с правильной подписью, issuer и audience.
        var principal = new JwtSecurityTokenHandler().ValidateToken(
            token,
            service.GetValidationParameters(),
            out _);

        // Успешная проверка восстанавливает идентификатор пользователя из claims.
        Assert.Equal("29", principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? principal.FindFirst("sub")?.Value);
    }

    [Fact]
    public void GetValidationParameters_RejectsTokenSignedWithAnotherKey()
    {
        // Создаём токен одним секретом, а валидатор — с другим.
        var service = new JwtTokenService(Options.Create(CreateSettings()));
        var token = service.GenerateToken(CreateUser());
        // Остальные настройки совпадают, поэтому причиной отказа должна быть подпись.
        var wrongKeyService = new JwtTokenService(Options.Create(new JwtSettings
        {
            Issuer = "repit-tests",
            Audience = "repit-test-client",
            SecretKey = "a-different-signing-key-with-at-least-32-bytes"
        }));

        // Проверка обязана завершиться ошибкой безопасности для неверного ключа.
        Assert.ThrowsAny<SecurityTokenException>(() =>
            new JwtSecurityTokenHandler().ValidateToken(
                token,
                wrongKeyService.GetValidationParameters(),
                out _));
    }
}
