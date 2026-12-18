namespace Repit.Presentation.Dtos.Exercises;

/// <summary>
/// Упражнение для ответа API.
/// </summary>
public class ExerciseResponseDto
{
    /// <summary>Идентификатор.</summary>
    public int Id { get; set; }

    /// <summary>Название.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Описание.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Количество подходов.</summary>
    public int Sets { get; set; }

    /// <summary>Количество повторений.</summary>
    public int Reps { get; set; }

    /// <summary>Рабочий вес (кг), если задан.</summary>
    public int? Weight { get; set; }

    /// <summary>Длительность (секунды), если задана.</summary>
    public int? Duration { get; set; }

    /// <summary>Признак выполнения.</summary>
    public bool IsCompleted { get; set; }

    /// <summary>Дата и время завершения (UTC), если выполнено.</summary>
    public DateTime? CompletedAt { get; set; }
}
