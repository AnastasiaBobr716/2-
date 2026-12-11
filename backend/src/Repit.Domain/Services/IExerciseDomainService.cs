using Repit.Domain.Entities;

namespace Repit.Domain.Services;

/// <summary>
/// Доменный сервис упражнений: операции, содержащие бизнес-логику.
/// </summary>
public interface IExerciseDomainService
{
    /// <summary>
    /// Переключает статус выполнения упражнения и управляет датой завершения.
    /// </summary>
    Task<Exercise> ToggleCompleteAsync(int id, CancellationToken ct);
}
