using System.ComponentModel.DataAnnotations;
using Repit.Domain.Enums;

namespace Repit.Presentation.Dtos.Products;

/// <summary>
/// Данные для полного обновления продукта.
/// </summary>
public class UpdateProductDto
{
    /// <summary>Идентификатор продукта (подставляется из маршрута).</summary>
    public int Id { get; set; }

    /// <summary>Название (1–200 символов).</summary>
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Название должно содержать от 1 до 200 символов.")]
    public string? Name { get; set; }

    /// <summary>Описание (до 1000 символов).</summary>
    [StringLength(1000, ErrorMessage = "Описание не должно превышать 1000 символов.")]
    public string? Description { get; set; }

    /// <summary>Цена (больше 0).</summary>
    [Range(0.01, double.MaxValue, ErrorMessage = "Цена должна быть больше 0.")]
    public decimal? Price { get; set; }

    /// <summary>Категория.</summary>
    [EnumDataType(typeof(ProductCategory), ErrorMessage = "Недопустимая категория продукта.")]
    public ProductCategory? Category { get; set; }

    /// <summary>Признак наличия.</summary>
    public bool? InStock { get; set; }
}
