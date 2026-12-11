using FluentValidation;
using Repit.Presentation.Dtos.Products;

namespace Repit.Presentation.Validators;

/// <summary>
/// Валидатор создания продукта.
/// </summary>
public class CreateProductDtoValidator : AbstractValidator<CreateProductDto>
{
    /// <summary>
    /// Настраивает правила валидации.
    /// </summary>
    public CreateProductDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Название обязательно.")
            .Length(1, 200).WithMessage("Название должно содержать от 1 до 200 символов.");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Описание не должно превышать 1000 символов.");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Цена должна быть больше 0.");

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Недопустимая категория продукта.");
    }
}
