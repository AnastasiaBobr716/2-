using FluentValidation;
using Repit.Presentation.Dtos.Products;

namespace Repit.Presentation.Validators;

/// <summary>
/// Валидатор обновления продукта.
/// </summary>
public class UpdateProductDtoValidator : AbstractValidator<UpdateProductDto>
{
    /// <summary>
    /// Настраивает правила валидации.
    /// </summary>
    public UpdateProductDtoValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Идентификатор продукта должен быть больше 0.");

        RuleFor(x => x.Name)
            .Length(1, 200).WithMessage("Название должно содержать от 1 до 200 символов.")
            .When(x => x.Name is not null);

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Описание не должно превышать 1000 символов.")
            .When(x => x.Description is not null);

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Цена должна быть больше 0.")
            .When(x => x.Price.HasValue);

        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Недопустимая категория продукта.")
            .When(x => x.Category.HasValue);
    }
}
