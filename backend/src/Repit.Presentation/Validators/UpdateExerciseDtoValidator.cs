using FluentValidation;
using Repit.Presentation.Dtos.Exercises;

namespace Repit.Presentation.Validators;

/// <summary>
/// Валидатор обновления упражнения.
/// </summary>
public class UpdateExerciseDtoValidator : AbstractValidator<UpdateExerciseDto>
{
    /// <summary>
    /// Настраивает правила валидации.
    /// </summary>
    public UpdateExerciseDtoValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Идентификатор упражнения должен быть больше 0.");

        RuleFor(x => x.Name)
            .Length(1, 100).WithMessage("Название должно содержать от 1 до 100 символов.")
            .When(x => x.Name is not null);

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Описание не должно превышать 1000 символов.")
            .When(x => x.Description is not null);

        RuleFor(x => x.Sets)
            .InclusiveBetween(1, 100).WithMessage("Количество подходов должно быть от 1 до 100.")
            .When(x => x.Sets.HasValue);

        RuleFor(x => x.Reps)
            .InclusiveBetween(1, 1000).WithMessage("Количество повторений должно быть от 1 до 1000.")
            .When(x => x.Reps.HasValue);

        RuleFor(x => x.Weight)
            .GreaterThanOrEqualTo(0).WithMessage("Вес не может быть отрицательным.")
            .When(x => x.Weight.HasValue);

        RuleFor(x => x.Duration)
            .GreaterThanOrEqualTo(0).WithMessage("Длительность не может быть отрицательной.")
            .When(x => x.Duration.HasValue);
    }
}
