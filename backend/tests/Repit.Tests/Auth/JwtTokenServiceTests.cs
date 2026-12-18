using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Repit.Domain.Entities;
using Repit.Domain.Enums;
using Repit.Infrastructure.Auth;
using Repit.Infrastructure.Configuration;

namespace Repit.Tests.Auth;

public class JwtTokenServiceTests
{
    private const string SecretKey = "a-test-signing-key-with-at-least-32-bytes";

    private static JwtSettings CreateSettings() => new()
    {
        Issuer = "repit-tests",
        Audience = "repit-test-client",
        ExpiryMinutes = 20,
        SecretKey = SecretKey
    };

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
        var settings = CreateSettings();
        var service = new JwtTokenService(Options.Create(settings));
        var token = new JwtSecurityTokenHandler().ReadJwtToken(service.GenerateToken(CreateUser()));

        Assert.Equal(settings.Issuer, token.Issuer);
        Assert.Contains(settings.Audience, token.Audiences);
        Assert.Equal("29", token.Subject);
        Assert.Equal("olga@example.com", token.Claims.Single(c => c.Type == JwtRegisteredClaimNames.Email).Value);
        Assert.Equal("Ольга Смирнова", token.Claims.Single(c => c.Type == ClaimTypes.Name).Value);
        Assert.Equal(UserRole.Manager.ToString(), token.Claims.Single(c => c.Type == ClaimTypes.Role).Value);
        Assert.False(string.IsNullOrWhiteSpace(token.Claims.Single(c => c.Type == JwtRegisteredClaimNames.Jti).Value));
        Assert.True(token.ValidTo > DateTime.UtcNow);
    }

    [Fact]
    public void GetValidationParameters_AcceptsTokenSignedWithConfiguredKey()
    {
        var service = new JwtTokenService(Options.Create(CreateSettings()));
        var token = service.GenerateToken(CreateUser());

        var principal = new JwtSecurityTokenHandler().ValidateToken(
            token,
            service.GetValidationParameters(),
            out _);

        Assert.Equal("29", principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? principal.FindFirst("sub")?.Value);
    }

    [Fact]
    public void GetValidationParameters_RejectsTokenSignedWithAnotherKey()
    {
        var service = new JwtTokenService(Options.Create(CreateSettings()));
        var token = service.GenerateToken(CreateUser());
        var wrongKeyService = new JwtTokenService(Options.Create(new JwtSettings
        {
            Issuer = "repit-tests",
            Audience = "repit-test-client",
            SecretKey = "a-different-signing-key-with-at-least-32-bytes"
        }));

        Assert.ThrowsAny<SecurityTokenException>(() =>
            new JwtSecurityTokenHandler().ValidateToken(
                token,
                wrongKeyService.GetValidationParameters(),
                out _));
    }
}
