using FluentValidation;
using Repit.Presentation.Dtos.Users;

namespace Repit.Presentation.Validators;

/// <summary>
/// Валидатор создания пользователя.
/// </summary>
public class CreateUserDtoValidator : AbstractValidator<CreateUserDto>
{
    /// <summary>
    /// Настраивает правила валидации.
    /// </summary>
    public CreateUserDtoValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("Имя обязательно.")
            .Length(2, 50).WithMessage("Имя должно содержать от 2 до 50 символов.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Фамилия обязательна.")
            .Length(2, 50).WithMessage("Фамилия должна содержать от 2 до 50 символов.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email обязателен.")
            .EmailAddress().WithMessage("Некорректный формат email.")
            .MaximumLength(254).WithMessage("Email слишком длинный.");

        RuleFor(x => x.Role)
            .IsInEnum().WithMessage("Недопустимая роль пользователя.");
    }
}
