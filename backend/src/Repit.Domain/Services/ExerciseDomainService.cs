using Repit.Domain.Entities;
using Repit.Domain.Exceptions;
using Repit.Domain.Interfaces;

namespace Repit.Domain.Services;

/// <summary>
/// Реализация бизнес-логики упражнений.
/// </summary>
public class ExerciseDomainService : IExerciseDomainService
{
    private readonly IExerciseRepository _repository;

    /// <summary>
    /// Создаёт сервис.
    /// </summary>
    /// <param name="repository">Репозиторий упражнений.</param>
    public ExerciseDomainService(IExerciseRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task<Exercise> ToggleCompleteAsync(int id, CancellationToken ct)
    {
        if (id <= 0)
        {
            throw new DomainValidationException("Идентификатор упражнения должен быть больше нуля.");
        }

        var exercise = await _repository.GetByIdAsync(id, ct);
        if (exercise is null)
        {
            throw new NotFoundException($"Упражнение с ID {id} не найдено.");
        }

        exercise.IsCompleted = !exercise.IsCompleted;
        exercise.CompletedAt = exercise.IsCompleted ? DateTime.UtcNow : null;

        var updated = await _repository.UpdateAsync(exercise, ct);
        return updated ?? exercise;
    }
}
