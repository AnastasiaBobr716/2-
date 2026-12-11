namespace Repit.Domain.Common;

/// <summary>
/// Универсальный ответ со списком элементов и метаданными пагинации.
/// </summary>
/// <typeparam name="T">Тип элемента.</typeparam>
public class PaginatedResponse<T>
{
    /// <summary>Элементы текущей страницы.</summary>
    public IReadOnlyList<T> Items { get; set; } = Array.Empty<T>();

    /// <summary>Общее количество элементов.</summary>
    public int TotalCount { get; set; }

    /// <summary>Номер текущей страницы (начиная с 1).</summary>
    public int Page { get; set; }

    /// <summary>Размер страницы.</summary>
    public int PageSize { get; set; }
}
