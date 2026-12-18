using System.ComponentModel.DataAnnotations;

namespace Repit.Presentation.Dtos.Exercises;

/// <summary>
/// Данные для создания упражнения.
/// </summary>
public class CreateExerciseDto
{
    /// <summary>Название (1–100 символов).</summary>
    [Required(ErrorMessage = "Название обязательно.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Название должно содержать от 1 до 100 символов.")]
    public string Name { get; set; } = string.Empty;

    /// <summary>Описание (до 1000 символов).</summary>
    [StringLength(1000, ErrorMessage = "Описание не должно превышать 1000 символов.")]
    public string Description { get; set; } = string.Empty;

    /// <summary>Количество подходов (1–100).</summary>
    [Range(1, 100, ErrorMessage = "Количество подходов должно быть от 1 до 100.")]
    public int Sets { get; set; }

    /// <summary>Количество повторений (1–1000).</summary>
    [Range(1, 1000, ErrorMessage = "Количество повторений должно быть от 1 до 1000.")]
    public int Reps { get; set; }

    /// <summary>Рабочий вес (кг), если применимо.</summary>
    [Range(0, int.MaxValue, ErrorMessage = "Вес не может быть отрицательным.")]
    public int? Weight { get; set; }

    /// <summary>Длительность (секунды), если применимо.</summary>
    [Range(0, int.MaxValue, ErrorMessage = "Длительность не может быть отрицательной.")]
    public int? Duration { get; set; }
}
