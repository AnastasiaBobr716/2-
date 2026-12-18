using FluentValidation;

namespace Repit.Presentation.Validators;

/// <summary>
/// Валидатор LoginDto.
/// </summary>
public class LoginDtoValidator : AbstractValidator<Dtos.Auth.LoginDto>
{
    /// <summary>
    /// Создаёт валидатор данных входа.
    /// </summary>
    public LoginDtoValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email обязателен.")
            .EmailAddress().WithMessage("Некорректный формат email.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Пароль обязателен.");
    }
}
