using System.ComponentModel.DataAnnotations;
using Repit.Domain.Enums;

namespace Repit.Presentation.Dtos.Users;

/// <summary>
/// Данные для полного обновления пользователя.
/// </summary>
public class UpdateUserDto
{
    /// <summary>Идентификатор пользователя (подставляется из маршрута).</summary>
    public int Id { get; set; }

    /// <summary>Имя (2–50 символов).</summary>
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Имя должно содержать от 2 до 50 символов.")]
    public string? FirstName { get; set; }

    /// <summary>Фамилия (2–50 символов).</summary>
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Фамилия должна содержать от 2 до 50 символов.")]
    public string? LastName { get; set; }

    /// <summary>Email пользователя.</summary>
    [EmailAddress(ErrorMessage = "Некорректный формат email.")]
    [StringLength(254, ErrorMessage = "Email слишком длинный.")]
    public string? Email { get; set; }

    /// <summary>Роль пользователя.</summary>
    [EnumDataType(typeof(UserRole), ErrorMessage = "Недопустимая роль пользователя.")]
    public UserRole? Role { get; set; }

    /// <summary>Признак активности.</summary>
    public bool? IsActive { get; set; }
}
