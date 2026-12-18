using Repit.Domain.Enums;
using Repit.Domain.ValueObjects;

namespace Repit.Domain.Entities;

/// <summary>
/// Продукт каталога.
/// </summary>
public class Product
{
    /// <summary>Уникальный идентификатор.</summary>
    public int Id { get; set; }

    /// <summary>Название продукта.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Описание продукта.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Цена.</summary>
    public decimal Price { get; set; }

    /// <summary>Категория продукта.</summary>
    public ProductCategory Category { get; set; }

    /// <summary>Признак наличия на складе.</summary>
    public bool InStock { get; set; }

    /// <summary>Дата создания записи (UTC).</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Возвращает цену как денежный value object.
    /// </summary>
    public Money GetPrice() => Money.Create(Price);
}
