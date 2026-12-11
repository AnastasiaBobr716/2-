using Repit.Domain.Common;
using Repit.Domain.Entities;

namespace Repit.Domain.Interfaces;

/// <summary>
/// Контракт репозитория продуктов.
/// </summary>
public interface IProductRepository
{
    /// <summary>Возвращает страницу продуктов с необязательным поиском.</summary>
    Task<PaginatedResponse<Product>> GetAsync(int page, int pageSize, string? search, CancellationToken ct);

    /// <summary>Возвращает продукт по идентификатору или null.</summary>
    Task<Product?> GetByIdAsync(int id, CancellationToken ct);

    /// <summary>Создаёт продукт.</summary>
    Task<Product> CreateAsync(Product product, CancellationToken ct);

    /// <summary>Обновляет продукт. Возвращает null, если запись не найдена.</summary>
    Task<Product?> UpdateAsync(Product product, CancellationToken ct);

    /// <summary>Удаляет продукт. Возвращает false, если запись не найдена.</summary>
    Task<bool> DeleteAsync(int id, CancellationToken ct);
}
