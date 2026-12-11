using FluentValidation;
using Repit.Presentation.Dtos.Exercises;

namespace Repit.Presentation.Validators;

/// <summary>
/// Валидатор создания упражнения.
/// </summary>
public class CreateExerciseDtoValidator : AbstractValidator<CreateExerciseDto>
{
    /// <summary>
    /// Настраивает правила валидации.
    /// </summary>
    public CreateExerciseDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Название обязательно.")
            .Length(1, 100).WithMessage("Название должно содержать от 1 до 100 символов.");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Описание не должно превышать 1000 символов.");

        RuleFor(x => x.Sets)
            .InclusiveBetween(1, 100).WithMessage("Количество подходов должно быть от 1 до 100.");

        RuleFor(x => x.Reps)
            .InclusiveBetween(1, 1000).WithMessage("Количество повторений должно быть от 1 до 1000.");

        RuleFor(x => x.Weight)
            .GreaterThanOrEqualTo(0).WithMessage("Вес не может быть отрицательным.")
            .When(x => x.Weight.HasValue);

        RuleFor(x => x.Duration)
            .GreaterThanOrEqualTo(0).WithMessage("Длительность не может быть отрицательной.")
            .When(x => x.Duration.HasValue);
    }
}
