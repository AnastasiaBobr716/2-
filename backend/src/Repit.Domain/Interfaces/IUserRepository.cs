using Repit.Domain.Common;
using Repit.Domain.Entities;

namespace Repit.Domain.Interfaces;

/// <summary>
/// Контракт репозитория пользователей.
/// </summary>
public interface IUserRepository
{
    /// <summary>Возвращает страницу пользователей с необязательным поиском.</summary>
    Task<PaginatedResponse<User>> GetAsync(int page, int pageSize, string? search, CancellationToken ct);

    /// <summary>Возвращает пользователя по идентификатору или null.</summary>
    Task<User?> GetByIdAsync(int id, CancellationToken ct);

    /// <summary>Возвращает пользователя по email (без учёта регистра) или null.</summary>
    Task<User?> GetByEmailAsync(string email, CancellationToken ct);

    /// <summary>Создаёт пользователя.</summary>
    Task<User> CreateAsync(User user, CancellationToken ct);

    /// <summary>Обновляет пользователя. Возвращает null, если запись не найдена.</summary>
    Task<User?> UpdateAsync(User user, CancellationToken ct);

    /// <summary>Удаляет пользователя. Возвращает false, если запись не найдена.</summary>
    Task<bool> DeleteAsync(int id, CancellationToken ct);

    /// <summary>Проверяет существование email (без учёта регистра).</summary>
    Task<bool> EmailExistsAsync(string email, int? excludeId, CancellationToken ct);
}
