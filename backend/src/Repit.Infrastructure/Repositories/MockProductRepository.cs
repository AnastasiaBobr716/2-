using Microsoft.Extensions.Options;
using Repit.Domain.Common;
using Repit.Domain.Entities;
using Repit.Domain.Interfaces;
using Repit.Infrastructure.Configuration;
using Repit.Infrastructure.Persistence;

namespace Repit.Infrastructure.Repositories;

/// <summary>
/// Mock-реализация репозитория продуктов (in-memory).
/// </summary>
public class MockProductRepository : IProductRepository
{
    private readonly InMemoryDataStore _store;
    private readonly AppSettingsOptions _options;

    /// <summary>
    /// Создаёт репозиторий.
    /// </summary>
    /// <param name="store">Общее in-memory хранилище.</param>
    /// <param name="options">Настройки пагинации.</param>
    public MockProductRepository(InMemoryDataStore store, IOptions<AppSettingsOptions> options)
    {
        _store = store;
        _options = options.Value;
    }

    /// <inheritdoc />
    public async Task<PaginatedResponse<Product>> GetAsync(int page, int pageSize, string? search, CancellationToken ct)
    {
        await Task.Delay(10, ct);

        lock (_store.SyncRoot)
        {
            IEnumerable<Product> query = _store.Products;

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLowerInvariant();
                query = query.Where(p =>
                    p.Name.ToLowerInvariant().Contains(term) ||
                    p.Description.ToLowerInvariant().Contains(term));
            }

            var total = query.Count();
            var safePage = page < 1 ? 1 : page;
            var safeSize = Math.Clamp(pageSize < 1 ? _options.DefaultPageSize : pageSize, 1, _options.MaxPageSize);

            var items = query
                .Skip((safePage - 1) * safeSize)
                .Take(safeSize)
                .ToList();

            return new PaginatedResponse<Product>
            {
                Items = items,
                TotalCount = total,
                Page = safePage,
                PageSize = safeSize
            };
        }
    }

    /// <inheritdoc />
    public async Task<Product?> GetByIdAsync(int id, CancellationToken ct)
    {
        await Task.Delay(10, ct);

        lock (_store.SyncRoot)
        {
            return _store.Products.FirstOrDefault(p => p.Id == id);
        }
    }

    /// <inheritdoc />
    public async Task<Product> CreateAsync(Product product, CancellationToken ct)
    {
        await Task.Delay(10, ct);

        lock (_store.SyncRoot)
        {
            product.Id = _store.Products.Count == 0 ? 1 : _store.Products.Max(p => p.Id) + 1;
            if (product.CreatedAt == default)
            {
                product.CreatedAt = DateTime.UtcNow;
            }

            _store.Products.Add(product);
            return product;
        }
    }

    /// <inheritdoc />
    public async Task<Product?> UpdateAsync(Product product, CancellationToken ct)
    {
        await Task.Delay(10, ct);

        lock (_store.SyncRoot)
        {
            var existing = _store.Products.FirstOrDefault(p => p.Id == product.Id);
            if (existing is null)
            {
                return null;
            }

            existing.Name = product.Name;
            existing.Description = product.Description;
            existing.Price = product.Price;
            existing.Category = product.Category;
            existing.InStock = product.InStock;
            return existing;
        }
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        await Task.Delay(10, ct);

        lock (_store.SyncRoot)
        {
            var existing = _store.Products.FirstOrDefault(p => p.Id == id);
            if (existing is null)
            {
                return false;
            }

            _store.Products.Remove(existing);
            return true;
        }
    }
}
