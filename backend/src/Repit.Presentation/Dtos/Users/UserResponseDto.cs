using Repit.Domain.Enums;

namespace Repit.Presentation.Dtos.Users;

/// <summary>
/// Пользователь для ответа API.
/// </summary>
public class UserResponseDto
{
    /// <summary>Идентификатор.</summary>
    public int Id { get; set; }

    /// <summary>Имя.</summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>Фамилия.</summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>Email.</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Роль.</summary>
    public UserRole Role { get; set; }

    /// <summary>Дата создания (UTC).</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Признак активности.</summary>
    public bool IsActive { get; set; }
}
