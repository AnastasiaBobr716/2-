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

// Проверяет HTTP-ответы контроллера входа и cookie без запуска веб-сервера.
public class AuthControllerTests
{
    // Внешние сервисы заменены подменами, чтобы управлять ответами теста.
    private readonly IAuthService _authService = Substitute.For<IAuthService>();
    private readonly ICurrentUserService _currentUser = Substitute.For<ICurrentUserService>();
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    // Конфигурация подписи JWT для токенов, создаваемых в тестовом контроллере.
    private readonly JwtSettings _settings = new()
    {
        Issuer = "repit-tests",
        Audience = "repit-test-client",
        ExpiryMinutes = 20,
        SecretKey = "a-test-signing-key-with-at-least-32-bytes"
    };

    private AuthController CreateController(string environmentName = "Development")
    {
        // Окружение определяет, должен ли cookie иметь флаг Secure.
        var environment = Substitute.For<IWebHostEnvironment>();
        environment.EnvironmentName.Returns(environmentName);

        // Создаём контроллер с реальным валидатором и подменёнными сервисами.
        var controller = new AuthController(
            _authService,
            _currentUser,
            new JwtTokenService(Options.Create(_settings)),
            Options.Create(_settings),
            _users,
            new LoginDtoValidator(),
            environment);
        // MVC-контроллеру нужен HTTP-контекст для формирования заголовков ответа.
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        return controller;
    }

    // Типичный пользователь, возвращаемый сервисом при успешной проверке пароля.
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
    // В разработке localhost обычно HTTP; production должен использовать HTTPS.
    [InlineData("Development", false)]
    [InlineData("Production", true)]
    public async Task Login_SetsHttpOnlyCookieWithEnvironmentAppropriateSecureFlag(
        string environment,
        bool secure)
    {
        // Настраиваем успешную аутентификацию для валидных учётных данных.
        var user = CreateUser();
        _authService.AuthenticateAsync(user.Email, "Password1!", Arg.Any<CancellationToken>())
            .Returns(user);
        var controller = CreateController(environment);

        // Выполняем endpoint входа в выбранном окружении.
        var result = await controller.Login(
            new LoginDto { Email = user.Email, Password = "Password1!" });

        // Успешный вход возвращает 200 и устанавливает HttpOnly/SameSite cookie.
        Assert.IsType<OkObjectResult>(result.Result);
        var cookie = controller.Response.Headers.SetCookie.ToString();
        Assert.Contains("access_token=", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=lax", cookie, StringComparison.OrdinalIgnoreCase);
        // Secure выставляется в production и отсутствует в development.
        Assert.Equal(secure, cookie.Contains("secure", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Login_ReturnsUnauthorizedAndDoesNotSetCookieForInvalidCredentials()
    {
        // Сервис отклоняет неправильный пароль.
        _authService.AuthenticateAsync(
                "anna@example.com", "wrong", Arg.Any<CancellationToken>())
            .Returns((User?)null);
        var controller = CreateController();

        // Выполняем попытку входа и проверяем отказ.
        var result = await controller.Login(
            new LoginDto { Email = "anna@example.com", Password = "wrong" });

        // Неуспешная попытка не должна создавать cookie с токеном.
        Assert.IsType<UnauthorizedObjectResult>(result.Result);
        Assert.True(string.IsNullOrEmpty(controller.Response.Headers.SetCookie.ToString()));
    }

    [Fact]
    public async Task Login_ReturnsBadRequestWithoutAuthenticatingInvalidDto()
    {
        // Контроллер использует реальный валидатор LoginDto.
        var controller = CreateController();

        // Передаём некорректный email и пустой пароль.
        var result = await controller.Login(new LoginDto { Email = "not-an-email", Password = "" });

        // Ошибка валидации возвращает 400 и не вызывает аутентификацию.
        Assert.IsType<BadRequestObjectResult>(result.Result);
        await _authService.DidNotReceiveWithAnyArgs()
            .AuthenticateAsync(default!, default!, default);
    }

    [Fact]
    public void Logout_ExpiresAuthenticationCookie()
    {
        // Запускаем endpoint выхода для пустого тестового контекста.
        var controller = CreateController();

        controller.Logout();

        // Заголовок Set-Cookie должен очистить access_token истёкшим сроком.
        var cookie = controller.Response.Headers.SetCookie.ToString();
        Assert.Contains("access_token=", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("expires=", cookie, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Me_ReturnsCurrentUserWhenAuthenticated()
    {
        // Настраиваем текущего пользователя и ответ репозитория.
        var user = CreateUser();
        _currentUser.IsAuthenticated.Returns(true);
        _currentUser.UserId.Returns(user.Id);
        _users.GetByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);

        // Запрашиваем профиль текущей сессии.
        var result = await CreateController().Me();

        // Endpoint возвращает успешный DTO с id авторизованного пользователя.
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<ApiResponse<UserResponseDto>>(ok.Value);
        Assert.Equal(user.Id, response.Data!.Id);
    }

    [Fact]
    public async Task Me_ReturnsUnauthorizedWhenUserIsNotAuthenticated()
    {
        // Текущий запрос не содержит аутентифицированного пользователя.
        _currentUser.IsAuthenticated.Returns(false);

        // Пытаемся получить защищённый профиль без входа.
        var result = await CreateController().Me();

        // Возвращается 401, а репозиторий не вызывается.
        Assert.IsType<UnauthorizedObjectResult>(result.Result);
        await _users.DidNotReceiveWithAnyArgs().GetByIdAsync(default, default);
    }
}
