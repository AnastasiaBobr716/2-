using System.ComponentModel.DataAnnotations;

namespace Repit.Presentation.Dtos.Auth;

/// <summary>
/// Данные для входа в систему.
/// </summary>
public class LoginDto
{
    /// <summary>Email пользователя.</summary>
    [Required(ErrorMessage = "Email обязателен.")]
    [EmailAddress(ErrorMessage = "Некорректный формат email.")]
    public string Email { get; set; } = string.Empty;

    /// <summary>Пароль (открытый текст — передаётся только через HTTPS).</summary>
    [Required(ErrorMessage = "Пароль обязателен.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Пароль не может быть пустым.")]
    public string Password { get; set; } = string.Empty;
}
