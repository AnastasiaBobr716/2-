using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Repit.Domain.Common;
using Repit.Domain.Entities;
using Repit.Domain.Interfaces;
using Repit.Infrastructure.Configuration;
using Repit.Infrastructure.Persistence.Ef;

namespace Repit.Infrastructure.Repositories.Ef;

/// <summary>
/// EF Core реализация репозитория пользователей (PostgreSQL).
/// </summary>
public class EfUserRepository : IUserRepository
{
    private readonly RepitDbContext _db;
    private readonly AppSettingsOptions _options;

    /// <summary>
    /// Создаёт репозиторий пользователей.
    /// </summary>
    /// <param name="db">Контекст EF Core.</param>
    /// <param name="options">Настройки пагинации.</param>
    public EfUserRepository(RepitDbContext db, IOptions<AppSettingsOptions> options)
    {
        _db = db;
        _options = options.Value;
    }

    /// <inheritdoc />
    public async Task<PaginatedResponse<User>> GetAsync(int page, int pageSize, string? search, CancellationToken ct)
    {
        var safePage = page < 1 ? 1 : page;
        var safeSize = Math.Clamp(pageSize < 1 ? _options.DefaultPageSize : pageSize, 1, _options.MaxPageSize);

        var query = _db.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(u =>
                u.FirstName.ToLower().Contains(term) ||
                u.LastName.ToLower().Contains(term) ||
                u.Email.ToLower().Contains(term));
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(u => u.Id)
            .Skip((safePage - 1) * safeSize)
            .Take(safeSize)
            .ToListAsync(ct);

        return new PaginatedResponse<User>
        {
            Items = items,
            TotalCount = total,
            Page = safePage,
            PageSize = safeSize
        };
    }

    /// <inheritdoc />
    public async Task<User?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, ct);
    }

    /// <inheritdoc />
    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct)
    {
        var normalized = email.Trim().ToLowerInvariant();
        return await _db.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email.ToLower() == normalized, ct);
    }

    /// <inheritdoc />
    public async Task<User> CreateAsync(User user, CancellationToken ct)
    {
        if (user.CreatedAt == default)
        {
            user.CreatedAt = DateTime.UtcNow;
        }

        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);
        return user;
    }

    /// <inheritdoc />
    public async Task<User?> UpdateAsync(User user, CancellationToken ct)
    {
        var existing = await _db.Users.FirstOrDefaultAsync(u => u.Id == user.Id, ct);
        if (existing is null) return null;

        existing.FirstName = user.FirstName;
        existing.LastName = user.LastName;
        existing.Email = user.Email;
        existing.Role = user.Role;
        existing.IsActive = user.IsActive;
        existing.PasswordHash = user.PasswordHash ?? existing.PasswordHash;
        existing.PasswordSalt = user.PasswordSalt ?? existing.PasswordSalt;

        await _db.SaveChangesAsync(ct);
        return existing;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        var existing = await _db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);
        if (existing is null) return false;

        _db.Users.Remove(existing);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> EmailExistsAsync(string email, int? excludeId, CancellationToken ct)
    {
        var normalized = email.Trim().ToLowerInvariant();
        return await _db.Users.AsNoTracking()
            .AnyAsync(u => u.Email.ToLower() == normalized
                && (!excludeId.HasValue || u.Id != excludeId.Value), ct);
    }
}
