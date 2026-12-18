using System.ComponentModel.DataAnnotations;
using Repit.Domain.Enums;

namespace Repit.Presentation.Dtos.Users;

/// <summary>
/// Данные для создания пользователя.
/// </summary>
public class CreateUserDto
{
    /// <summary>Имя (2–50 символов).</summary>
    [Required(ErrorMessage = "Имя обязательно.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Имя должно содержать от 2 до 50 символов.")]
    public string FirstName { get; set; } = string.Empty;

    /// <summary>Фамилия (2–50 символов).</summary>
    [Required(ErrorMessage = "Фамилия обязательна.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Фамилия должна содержать от 2 до 50 символов.")]
    public string LastName { get; set; } = string.Empty;

    /// <summary>Email пользователя.</summary>
    [Required(ErrorMessage = "Email обязателен.")]
    [EmailAddress(ErrorMessage = "Некорректный формат email.")]
    [StringLength(254, ErrorMessage = "Email слишком длинный.")]
    public string Email { get; set; } = string.Empty;

    /// <summary>Роль пользователя.</summary>
    [EnumDataType(typeof(UserRole), ErrorMessage = "Недопустимая роль пользователя.")]
    public UserRole Role { get; set; }
}
