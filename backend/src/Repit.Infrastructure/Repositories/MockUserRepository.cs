using Microsoft.Extensions.Options;
using Repit.Domain.Common;
using Repit.Domain.Entities;
using Repit.Domain.Interfaces;
using Repit.Infrastructure.Configuration;
using Repit.Infrastructure.Persistence;

namespace Repit.Infrastructure.Repositories;

/// <summary>
/// Mock-реализация репозитория пользователей (in-memory).
/// </summary>
public class MockUserRepository : IUserRepository
{
    private readonly InMemoryDataStore _store;
    private readonly AppSettingsOptions _options;

    /// <summary>
    /// Создаёт репозиторий.
    /// </summary>
    /// <param name="store">Общее in-memory хранилище.</param>
    /// <param name="options">Настройки пагинации.</param>
    public MockUserRepository(InMemoryDataStore store, IOptions<AppSettingsOptions> options)
    {
        _store = store;
        _options = options.Value;
    }

    /// <inheritdoc />
    public async Task<PaginatedResponse<User>> GetAsync(int page, int pageSize, string? search, CancellationToken ct)
    {
        await Task.Delay(10, ct);

        lock (_store.SyncRoot)
        {
            IEnumerable<User> query = _store.Users;

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLowerInvariant();
                query = query.Where(u =>
                    u.FirstName.ToLowerInvariant().Contains(term) ||
                    u.LastName.ToLowerInvariant().Contains(term) ||
                    u.Email.ToLowerInvariant().Contains(term));
            }

            var total = query.Count();
            var safePage = page < 1 ? 1 : page;
            var safeSize = Math.Clamp(pageSize < 1 ? _options.DefaultPageSize : pageSize, 1, _options.MaxPageSize);

            var items = query
                .Skip((safePage - 1) * safeSize)
                .Take(safeSize)
                .ToList();

            return new PaginatedResponse<User>
            {
                Items = items,
                TotalCount = total,
                Page = safePage,
                PageSize = safeSize
            };
        }
    }

    /// <inheritdoc />
    public async Task<User?> GetByIdAsync(int id, CancellationToken ct)
    {
        await Task.Delay(10, ct);

        lock (_store.SyncRoot)
        {
            return _store.Users.FirstOrDefault(u => u.Id == id);
        }
    }

    /// <inheritdoc />
    public async Task<User> CreateAsync(User user, CancellationToken ct)
    {
        await Task.Delay(10, ct);

        lock (_store.SyncRoot)
        {
            user.Id = _store.Users.Count == 0 ? 1 : _store.Users.Max(u => u.Id) + 1;
            if (user.CreatedAt == default)
            {
                user.CreatedAt = DateTime.UtcNow;
            }

            _store.Users.Add(user);
            return user;
        }
    }

    /// <inheritdoc />
    public async Task<User?> UpdateAsync(User user, CancellationToken ct)
    {
        await Task.Delay(10, ct);

        lock (_store.SyncRoot)
        {
            var existing = _store.Users.FirstOrDefault(u => u.Id == user.Id);
            if (existing is null)
            {
                return null;
            }

            existing.FirstName = user.FirstName;
            existing.LastName = user.LastName;
            existing.Email = user.Email;
            existing.Role = user.Role;
            existing.IsActive = user.IsActive;
            return existing;
        }
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        await Task.Delay(10, ct);

        lock (_store.SyncRoot)
        {
            var existing = _store.Users.FirstOrDefault(u => u.Id == id);
            if (existing is null)
            {
                return false;
            }

            _store.Users.Remove(existing);
            return true;
        }
    }

    /// <inheritdoc />
    public async Task<bool> EmailExistsAsync(string email, int? excludeId, CancellationToken ct)
    {
        await Task.Delay(10, ct);

        lock (_store.SyncRoot)
        {
            var normalized = email.Trim().ToLowerInvariant();
            return _store.Users.Any(u =>
                u.Email.ToLowerInvariant() == normalized &&
                (!excludeId.HasValue || u.Id != excludeId.Value));
        }
    }
}
