using Microsoft.Extensions.Options;
using Repit.Domain.Common;
using Repit.Domain.Entities;
using Repit.Domain.Interfaces;
using Repit.Infrastructure.Configuration;
using Repit.Infrastructure.Persistence;

namespace Repit.Infrastructure.Repositories;

/// <summary>
/// Mock-реализация репозитория упражнений (in-memory).
/// </summary>
public class MockExerciseRepository : IExerciseRepository
{
    private readonly InMemoryDataStore _store;
    private readonly AppSettingsOptions _options;

    /// <summary>
    /// Создаёт репозиторий.
    /// </summary>
    /// <param name="store">Общее in-memory хранилище.</param>
    /// <param name="options">Настройки пагинации.</param>
    public MockExerciseRepository(InMemoryDataStore store, IOptions<AppSettingsOptions> options)
    {
        _store = store;
        _options = options.Value;
    }

    /// <inheritdoc />
    public async Task<PaginatedResponse<Exercise>> GetAsync(int page, int pageSize, string? search, CancellationToken ct)
    {
        await Task.Delay(10, ct);

        lock (_store.SyncRoot)
        {
            IEnumerable<Exercise> query = _store.Exercises;

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLowerInvariant();
                query = query.Where(e =>
                    e.Name.ToLowerInvariant().Contains(term) ||
                    e.Description.ToLowerInvariant().Contains(term));
            }

            var total = query.Count();
            var safePage = page < 1 ? 1 : page;
            var safeSize = Math.Clamp(pageSize < 1 ? _options.DefaultPageSize : pageSize, 1, _options.MaxPageSize);

            var items = query
                .Skip((safePage - 1) * safeSize)
                .Take(safeSize)
                .ToList();

            return new PaginatedResponse<Exercise>
            {
                Items = items,
                TotalCount = total,
                Page = safePage,
                PageSize = safeSize
            };
        }
    }

    /// <inheritdoc />
    public async Task<Exercise?> GetByIdAsync(int id, CancellationToken ct)
    {
        await Task.Delay(10, ct);

        lock (_store.SyncRoot)
        {
            return _store.Exercises.FirstOrDefault(e => e.Id == id);
        }
    }

    /// <inheritdoc />
    public async Task<Exercise> CreateAsync(Exercise exercise, CancellationToken ct)
    {
        await Task.Delay(10, ct);

        lock (_store.SyncRoot)
        {
            exercise.Id = _store.Exercises.Count == 0 ? 1 : _store.Exercises.Max(e => e.Id) + 1;
            _store.Exercises.Add(exercise);
            return exercise;
        }
    }

    /// <inheritdoc />
    public async Task<Exercise?> UpdateAsync(Exercise exercise, CancellationToken ct)
    {
        await Task.Delay(10, ct);

        lock (_store.SyncRoot)
        {
            var existing = _store.Exercises.FirstOrDefault(e => e.Id == exercise.Id);
            if (existing is null)
            {
                return null;
            }

            existing.Name = exercise.Name;
            existing.Description = exercise.Description;
            existing.Sets = exercise.Sets;
            existing.Reps = exercise.Reps;
            existing.Weight = exercise.Weight;
            existing.Duration = exercise.Duration;
            existing.IsCompleted = exercise.IsCompleted;
            existing.CompletedAt = exercise.CompletedAt;
            return existing;
        }
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        await Task.Delay(10, ct);

        lock (_store.SyncRoot)
        {
            var existing = _store.Exercises.FirstOrDefault(e => e.Id == id);
            if (existing is null)
            {
                return false;
            }

            _store.Exercises.Remove(existing);
            return true;
        }
    }
}
