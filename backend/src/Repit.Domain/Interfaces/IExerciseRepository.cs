using Repit.Domain.Common;
using Repit.Domain.Entities;

namespace Repit.Domain.Interfaces;

/// <summary>
/// Контракт репозитория упражнений.
/// </summary>
public interface IExerciseRepository
{
    /// <summary>Возвращает страницу упражнений с необязательным поиском.</summary>
    Task<PaginatedResponse<Exercise>> GetAsync(int page, int pageSize, string? search, CancellationToken ct);

    /// <summary>Возвращает упражнение по идентификатору или null.</summary>
    Task<Exercise?> GetByIdAsync(int id, CancellationToken ct);

    /// <summary>Создаёт упражнение.</summary>
    Task<Exercise> CreateAsync(Exercise exercise, CancellationToken ct);

    /// <summary>Обновляет упражнение. Возвращает null, если запись не найдена.</summary>
    Task<Exercise?> UpdateAsync(Exercise exercise, CancellationToken ct);

    /// <summary>Удаляет упражнение. Возвращает false, если запись не найдена.</summary>
    Task<bool> DeleteAsync(int id, CancellationToken ct);
}
