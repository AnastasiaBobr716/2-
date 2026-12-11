using Repit.Domain.Enums;

namespace Repit.Presentation.Dtos.Products;

/// <summary>
/// Продукт для ответа API.
/// </summary>
public class ProductResponseDto
{
    /// <summary>Идентификатор.</summary>
    public int Id { get; set; }

    /// <summary>Название.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Описание.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Цена.</summary>
    public decimal Price { get; set; }

    /// <summary>Категория.</summary>
    public ProductCategory Category { get; set; }

    /// <summary>Признак наличия.</summary>
    public bool InStock { get; set; }

    /// <summary>Дата создания (UTC).</summary>
    public DateTime CreatedAt { get; set; }
}
