namespace Repit.Domain.Entities;

/// <summary>
/// Упражнение тренировки. Привязано к пользователю-владельцу (UserId).
/// </summary>
public class Exercise
{
    /// <summary>Уникальный идентификатор.</summary>
    public int Id { get; set; }

    /// <summary>Идентификатор пользователя-владельца (FK → users.id).</summary>
    public int UserId { get; set; }

    /// <summary>Пользователь-владелец (навигационное свойство EF).</summary>
    public User? User { get; set; }

    /// <summary>Название упражнения.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Описание упражнения.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Количество подходов.</summary>
    public int Sets { get; set; }

    /// <summary>Количество повторений.</summary>
    public int Reps { get; set; }

    /// <summary>Рабочий вес (кг), если применимо.</summary>
    public int? Weight { get; set; }

    /// <summary>Длительность в секундах для статических упражнений, если применимо.</summary>
    public int? Duration { get; set; }

    /// <summary>Признак выполнения упражнения.</summary>
    public bool IsCompleted { get; set; }

    /// <summary>Дата и время завершения (UTC), если упражнение выполнено.</summary>
    public DateTime? CompletedAt { get; set; }
}
