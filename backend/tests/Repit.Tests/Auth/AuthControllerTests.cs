using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using NSubstitute;
using Repit.Domain.Entities;
using Repit.Domain.Enums;
using Repit.Domain.Interfaces;
using Repit.Infrastructure.Auth;
using Repit.Infrastructure.Configuration;
using Repit.Presentation.Common;
using Repit.Presentation.Controllers;
using Repit.Presentation.Dtos.Auth;
using Repit.Presentation.Dtos.Users;
using Repit.Presentation.Validators;

namespace Repit.Tests.Auth;

public class AuthControllerTests
{
    private readonly IAuthService _authService = Substitute.For<IAuthService>();
    private readonly ICurrentUserService _currentUser = Substitute.For<ICurrentUserService>();
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly JwtSettings _settings = new()
    {
        Issuer = "repit-tests",
        Audience = "repit-test-client",
        ExpiryMinutes = 20,
        SecretKey = "a-test-signing-key-with-at-least-32-bytes"
    };

    private AuthController CreateController(string environmentName = "Development")
    {
        var environment = Substitute.For<IWebHostEnvironment>();
        environment.EnvironmentName.Returns(environmentName);

        var controller = new AuthController(
            _authService,
            _currentUser,
            new JwtTokenService(Options.Create(_settings)),
            Options.Create(_settings),
            _users,
            new LoginDtoValidator(),
            environment);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        return controller;
    }

    private static User CreateUser() => new()
    {
        Id = 17,
        FirstName = "Анна",
        LastName = "Иванова",
        Email = "anna@example.com",
        Role = UserRole.User,
        CreatedAt = DateTime.UtcNow,
        IsActive = true
    };

    [Theory]
    [InlineData("Development", false)]
    [InlineData("Production", true)]
    public async Task Login_SetsHttpOnlyCookieWithEnvironmentAppropriateSecureFlag(
        string environment,
        bool secure)
    {
        var user = CreateUser();
        _authService.AuthenticateAsync(user.Email, "Password1!", Arg.Any<CancellationToken>())
            .Returns(user);
        var controller = CreateController(environment);

        var result = await controller.Login(
            new LoginDto { Email = user.Email, Password = "Password1!" });

        Assert.IsType<OkObjectResult>(result.Result);
        var cookie = controller.Response.Headers.SetCookie.ToString();
        Assert.Contains("access_token=", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=lax", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(secure, cookie.Contains("secure", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Login_ReturnsUnauthorizedAndDoesNotSetCookieForInvalidCredentials()
    {
        _authService.AuthenticateAsync(
                "anna@example.com", "wrong", Arg.Any<CancellationToken>())
            .Returns((User?)null);
        var controller = CreateController();

        var result = await controller.Login(
            new LoginDto { Email = "anna@example.com", Password = "wrong" });

        Assert.IsType<UnauthorizedObjectResult>(result.Result);
        Assert.True(string.IsNullOrEmpty(controller.Response.Headers.SetCookie.ToString()));
    }

    [Fact]
    public async Task Login_ReturnsBadRequestWithoutAuthenticatingInvalidDto()
    {
        var controller = CreateController();

        var result = await controller.Login(new LoginDto { Email = "not-an-email", Password = "" });

        Assert.IsType<BadRequestObjectResult>(result.Result);
        await _authService.DidNotReceiveWithAnyArgs()
            .AuthenticateAsync(default!, default!, default);
    }

    [Fact]
    public void Logout_ExpiresAuthenticationCookie()
    {
        var controller = CreateController();

        controller.Logout();

        var cookie = controller.Response.Headers.SetCookie.ToString();
        Assert.Contains("access_token=", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("expires=", cookie, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Me_ReturnsCurrentUserWhenAuthenticated()
    {
        var user = CreateUser();
        _currentUser.IsAuthenticated.Returns(true);
        _currentUser.UserId.Returns(user.Id);
        _users.GetByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);

        var result = await CreateController().Me();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ApiResponse<UserResponseDto>>(ok.Value);
        Assert.Equal(user.Id, response.Data!.Id);
    }

    [Fact]
    public async Task Me_ReturnsUnauthorizedWhenUserIsNotAuthenticated()
    {
        _currentUser.IsAuthenticated.Returns(false);

        var result = await CreateController().Me();

        Assert.IsType<UnauthorizedObjectResult>(result.Result);
        await _users.DidNotReceiveWithAnyArgs().GetByIdAsync(default, default);
    }
}
