using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Repit.Domain.Interfaces;
using Repit.Infrastructure.Auth;
using Repit.Infrastructure.Configuration;
using Repit.Presentation.Common;
using Repit.Presentation.Dtos.Auth;
using Repit.Presentation.Dtos.Users;
using Repit.Presentation.Mapping;

namespace Repit.Presentation.Controllers;

/// <summary>
/// Аутентификация: вход, выход, получение текущего пользователя.
/// </summary>
[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ICurrentUserService _currentUser;
    private readonly JwtTokenService _tokenService;
    private readonly JwtSettings _jwtSettings;
    private readonly IUserRepository _userRepository;
    private readonly IValidator<LoginDto> _loginValidator;
    private readonly IHostEnvironment _env;

    /// <summary>
    /// Создаёт контроллер аутентификации.
    /// </summary>
    /// <param name="authService">Сервис аутентификации.</param>
    /// <param name="currentUser">Сервис текущего пользователя.</param>
    /// <param name="tokenService">Сервис JWT-токенов.</param>
    /// <param name="jwtSettings">Параметры JWT.</param>
    /// <param name="userRepository">Репозиторий пользователей.</param>
    /// <param name="loginValidator">Валидатор данных входа.</param>
    /// <param name="env">Окружение хостинга.</param>
    public AuthController(
        IAuthService authService,
        ICurrentUserService currentUser,
        JwtTokenService tokenService,
        IOptions<JwtSettings> jwtSettings,
        IUserRepository userRepository,
        IValidator<LoginDto> loginValidator,
        IHostEnvironment env)
    {
        _authService = authService;
        _currentUser = currentUser;
        _tokenService = tokenService;
        _jwtSettings = jwtSettings.Value;
        _userRepository = userRepository;
        _loginValidator = loginValidator;
        _env = env;
    }

    /// <summary>
    /// Вход в систему: проверяет email+пароль, выдаёт JWT в HttpOnly-cookie.
    /// </summary>
    /// <param name="dto">Учётные данные.</param>
    /// <param name="ct">Токен отмены.</param>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<UserResponseDto>>> Login(
        [FromBody] LoginDto dto, CancellationToken ct = default)
    {
        var validation = await _loginValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            return BadRequest(ApiResponse<object>.Fail(
                "Ошибка валидации: " + string.Join("; ", validation.Errors.Select(e => e.ErrorMessage))));
        }

        var user = await _authService.AuthenticateAsync(dto.Email, dto.Password, ct);
        if (user is null)
        {
            return Unauthorized(ApiResponse<object>.Fail("Неверный email или пароль."));
        }

        var token = _tokenService.GenerateToken(user);

        // HttpOnly cookie: JS не имеет доступа к токену, защита от XSS.
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = !_env.IsDevelopment(),   // true в Production (HTTPS), false в dev (http://localhost)
            SameSite = SameSiteMode.Lax,
            Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes)
        };
        Response.Cookies.Append("access_token", token, cookieOptions);

        return Ok(ApiResponse<UserResponseDto>.Ok(user.ToDto(), "Вход выполнен."));
    }

    /// <summary>
    /// Выход: очищает cookie.
    /// </summary>
    [HttpPost("logout")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    public ActionResult<ApiResponse<bool>> Logout()
    {
        Response.Cookies.Delete("access_token");
        return Ok(ApiResponse<bool>.Ok(true, "Выход выполнен."));
    }

    /// <summary>
    /// Возвращает текущего аутентифицированного пользователя.
    /// </summary>
    /// <param name="ct">Токен отмены.</param>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<UserResponseDto>>> Me(CancellationToken ct = default)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId == 0)
        {
            return Unauthorized(ApiResponse<object>.Fail("Не аутентифицирован."));
        }

        var user = await _userRepository.GetByIdAsync(_currentUser.UserId, ct);
        if (user is null)
        {
            return Unauthorized(ApiResponse<object>.Fail("Пользователь не найден."));
        }

        return Ok(ApiResponse<UserResponseDto>.Ok(user.ToDto(), "Текущий пользователь."));
    }
}
