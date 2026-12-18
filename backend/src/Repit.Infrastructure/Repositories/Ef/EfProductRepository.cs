using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Repit.Domain.Common;
using Repit.Domain.Entities;
using Repit.Domain.Interfaces;
using Repit.Infrastructure.Configuration;
using Repit.Infrastructure.Persistence.Ef;

namespace Repit.Infrastructure.Repositories.Ef;

/// <summary>
/// EF Core реализация репозитория продуктов (PostgreSQL).
/// </summary>
public class EfProductRepository : IProductRepository
{
    private readonly RepitDbContext _db;
    private readonly AppSettingsOptions _options;

    /// <summary>
    /// Создаёт репозиторий продуктов.
    /// </summary>
    /// <param name="db">Контекст EF Core.</param>
    /// <param name="options">Настройки пагинации.</param>
    public EfProductRepository(RepitDbContext db, IOptions<AppSettingsOptions> options)
    {
        _db = db;
        _options = options.Value;
    }

    /// <inheritdoc />
    public async Task<PaginatedResponse<Product>> GetAsync(int page, int pageSize, string? search, CancellationToken ct)
    {
        var safePage = page < 1 ? 1 : page;
        var safeSize = Math.Clamp(pageSize < 1 ? _options.DefaultPageSize : pageSize, 1, _options.MaxPageSize);

        var query = _db.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(p =>
                p.Name.ToLower().Contains(term) ||
                p.Description.ToLower().Contains(term));
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(p => p.Id)
            .Skip((safePage - 1) * safeSize)
            .Take(safeSize)
            .ToListAsync(ct);

        return new PaginatedResponse<Product>
        {
            Items = items,
            TotalCount = total,
            Page = safePage,
            PageSize = safeSize
        };
    }

    /// <inheritdoc />
    public async Task<Product?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await _db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    /// <inheritdoc />
    public async Task<Product> CreateAsync(Product product, CancellationToken ct)
    {
        if (product.CreatedAt == default)
        {
            product.CreatedAt = DateTime.UtcNow;
        }

        _db.Products.Add(product);
        await _db.SaveChangesAsync(ct);
        return product;
    }

    /// <inheritdoc />
    public async Task<Product?> UpdateAsync(Product product, CancellationToken ct)
    {
        var existing = await _db.Products.FirstOrDefaultAsync(p => p.Id == product.Id, ct);
        if (existing is null) return null;

        existing.Name = product.Name;
        existing.Description = product.Description;
        existing.Price = product.Price;
        existing.Category = product.Category;
        existing.InStock = product.InStock;

        await _db.SaveChangesAsync(ct);
        return existing;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        var existing = await _db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (existing is null) return false;

        _db.Products.Remove(existing);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
