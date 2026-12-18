using FluentValidation;
using Repit.Presentation.Dtos.Users;

namespace Repit.Presentation.Validators;

/// <summary>
/// Валидатор обновления пользователя.
/// </summary>
public class UpdateUserDtoValidator : AbstractValidator<UpdateUserDto>
{
    /// <summary>
    /// Настраивает правила валидации.
    /// </summary>
    public UpdateUserDtoValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Идентификатор пользователя должен быть больше 0.");

        RuleFor(x => x.FirstName)
            .Length(2, 50).WithMessage("Имя должно содержать от 2 до 50 символов.")
            .When(x => x.FirstName is not null);

        RuleFor(x => x.LastName)
            .Length(2, 50).WithMessage("Фамилия должна содержать от 2 до 50 символов.")
            .When(x => x.LastName is not null);

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("Некорректный формат email.")
            .MaximumLength(254).WithMessage("Email слишком длинный.")
            .When(x => x.Email is not null);

        RuleFor(x => x.Role)
            .IsInEnum().WithMessage("Недопустимая роль пользователя.")
            .When(x => x.Role.HasValue);
    }
}
