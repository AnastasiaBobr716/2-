using Repit.Domain.Enums;

namespace Repit.Domain.Entities;

/// <summary>
/// Пользователь приложения.
/// </summary>
public class User
{
    /// <summary>Уникальный идентификатор.</summary>
    public int Id { get; set; }

    /// <summary>Имя.</summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>Фамилия.</summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>Адрес электронной почты (используется как логин).</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>PBKDF2-SHA256 хеш пароля (Base64, 32 байта). NULL = логин запрещён.</summary>
    public string? PasswordHash { get; set; }

    /// <summary>Соль PBKDF2 (Base64, 16 байт). NULL = логин запрещён.</summary>
    public string? PasswordSalt { get; set; }

    /// <summary>Роль пользователя.</summary>
    public UserRole Role { get; set; }

    /// <summary>Дата создания записи (UTC).</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Признак активности.</summary>
    public bool IsActive { get; set; }

    /// <summary>Упражнения пользователя (навигационное свойство EF).</summary>
    public ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
}
