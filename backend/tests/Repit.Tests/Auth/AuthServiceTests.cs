using NSubstitute;
using Repit.Domain.Entities;
using Repit.Domain.Enums;
using Repit.Domain.Interfaces;
using Repit.Infrastructure.Auth;

namespace Repit.Tests.Auth;

public class AuthServiceTests
{
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IPasswordHasher _hasher = Substitute.For<IPasswordHasher>();

    private AuthService CreateService() => new(_users, _hasher);

    private static User CreateUser() => new()
    {
        Id = 17,
        FirstName = "Анна",
        LastName = "Иванова",
        Email = "anna@example.com",
        Role = UserRole.User,
        IsActive = true,
        PasswordHash = "stored-hash",
        PasswordSalt = "stored-salt"
    };

    [Theory]
    [InlineData("", "password")]
    [InlineData("   ", "password")]
    [InlineData("anna@example.com", "")]
    public async Task AuthenticateAsync_RejectsMissingCredentialsWithoutRepositoryLookup(
        string email,
        string password)
    {
        var result = await CreateService().AuthenticateAsync(email, password, CancellationToken.None);

        Assert.Null(result);
        await _users.DidNotReceive()
            .GetByEmailAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AuthenticateAsync_ReturnsNullWhenUserDoesNotExist()
    {
        _users.GetByEmailAsync("anna@example.com", Arg.Any<CancellationToken>())
            .Returns((User?)null);

        var result = await CreateService().AuthenticateAsync(
            "anna@example.com", "password", CancellationToken.None);

        Assert.Null(result);
        _hasher.DidNotReceiveWithAnyArgs().VerifyPassword(default!, default!, default!);
    }

    [Fact]
    public async Task AuthenticateAsync_RejectsInactiveUser()
    {
        var user = CreateUser();
        user.IsActive = false;
        _users.GetByEmailAsync(user.Email, Arg.Any<CancellationToken>()).Returns(user);

        var result = await CreateService().AuthenticateAsync(
            user.Email, "password", CancellationToken.None);

        Assert.Null(result);
        _hasher.DidNotReceiveWithAnyArgs().VerifyPassword(default!, default!, default!);
    }

    [Theory]
    [InlineData(null, "stored-salt")]
    [InlineData("stored-hash", null)]
    [InlineData("", "stored-salt")]
    [InlineData("stored-hash", "")]
    public async Task AuthenticateAsync_RejectsUserWithoutStoredPassword(
        string? hash,
        string? salt)
    {
        var user = CreateUser();
        user.PasswordHash = hash;
        user.PasswordSalt = salt;
        _users.GetByEmailAsync(user.Email, Arg.Any<CancellationToken>()).Returns(user);

        var result = await CreateService().AuthenticateAsync(
            user.Email, "password", CancellationToken.None);

        Assert.Null(result);
        _hasher.DidNotReceiveWithAnyArgs().VerifyPassword(default!, default!, default!);
    }

    [Fact]
    public async Task AuthenticateAsync_ReturnsUserWhenPasswordMatches()
    {
        var user = CreateUser();
        _users.GetByEmailAsync(user.Email, Arg.Any<CancellationToken>()).Returns(user);
        _hasher.VerifyPassword("password", user.PasswordHash!, user.PasswordSalt!).Returns(true);

        var result = await CreateService().AuthenticateAsync(
            user.Email, "password", CancellationToken.None);

        Assert.Same(user, result);
    }

    [Fact]
    public async Task AuthenticateAsync_ReturnsNullWhenPasswordDoesNotMatch()
    {
        var user = CreateUser();
        _users.GetByEmailAsync(user.Email, Arg.Any<CancellationToken>()).Returns(user);
        _hasher.VerifyPassword("wrong", user.PasswordHash!, user.PasswordSalt!).Returns(false);

        var result = await CreateService().AuthenticateAsync(
            user.Email, "wrong", CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public async Task SetPasswordAsync_ReturnsFalseWhenUserIsMissing()
    {
        _users.GetByIdAsync(17, Arg.Any<CancellationToken>()).Returns((User?)null);

        var result = await CreateService().SetPasswordAsync(
            17, "NewPassword1!", CancellationToken.None);

        Assert.False(result);
        _hasher.DidNotReceiveWithAnyArgs().HashPassword(default!);
        await _users.DidNotReceiveWithAnyArgs().UpdateAsync(default!, default);
    }

    [Fact]
    public async Task SetPasswordAsync_HashesAndSavesPassword()
    {
        var user = CreateUser();
        _users.GetByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);
        _hasher.HashPassword("NewPassword1!").Returns(("new-hash", "new-salt"));
        _users.UpdateAsync(Arg.Any<User>(), Arg.Any<CancellationToken>())
            .Returns(call => call.Arg<User>());

        var result = await CreateService().SetPasswordAsync(
            user.Id, "NewPassword1!", CancellationToken.None);

        Assert.True(result);
        Assert.Equal("new-hash", user.PasswordHash);
        Assert.Equal("new-salt", user.PasswordSalt);
        await _users.Received(1).UpdateAsync(user, Arg.Any<CancellationToken>());
    }
}
