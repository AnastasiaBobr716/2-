using NSubstitute;
using Repit.Domain.Entities;
using Repit.Domain.Exceptions;
using Repit.Domain.Interfaces;
using Repit.Domain.Services;

namespace Repit.Tests.Domain;

/// <summary>
/// Тесты доменного сервиса упражнений.
/// </summary>
public class ExerciseDomainServiceTests
{
    private readonly IExerciseRepository _repository = Substitute.For<IExerciseRepository>();

    private ExerciseDomainService CreateService() => new(_repository);

    /// <summary>
    /// Переключение невыполненного упражнения ставит completedAt.
    /// </summary>
    [Fact]
    public async Task ToggleCompleteAsync_WhenNotCompleted_MarksCompletedAndSetsTimestamp()
    {
        var exercise = new Exercise
        {
            Id = 1,
            Name = "Отжимания",
            IsCompleted = false,
            CompletedAt = null
        };

        _repository.GetByIdAsync(1, Arg.Any<CancellationToken>()).Returns(exercise);
        _repository.UpdateAsync(Arg.Any<Exercise>(), Arg.Any<CancellationToken>())
            .Returns(call => call.Arg<Exercise>());

        var result = await CreateService().ToggleCompleteAsync(1, CancellationToken.None);

        Assert.True(result.IsCompleted);
        Assert.NotNull(result.CompletedAt);
    }

    /// <summary>
    /// Повторное переключение снимает completedAt.
    /// </summary>
    [Fact]
    public async Task ToggleCompleteAsync_WhenCompleted_UnmarksAndClearsTimestamp()
    {
        var exercise = new Exercise
        {
            Id = 2,
            Name = "Приседания",
            IsCompleted = true,
            CompletedAt = DateTime.UtcNow
        };

        _repository.GetByIdAsync(2, Arg.Any<CancellationToken>()).Returns(exercise);
        _repository.UpdateAsync(Arg.Any<Exercise>(), Arg.Any<CancellationToken>())
            .Returns(call => call.Arg<Exercise>());

        var result = await CreateService().ToggleCompleteAsync(2, CancellationToken.None);

        Assert.False(result.IsCompleted);
        Assert.Null(result.CompletedAt);
    }

    /// <summary>
    /// Несуществующее упражнение приводит к NotFoundException.
    /// </summary>
    [Fact]
    public async Task ToggleCompleteAsync_WhenMissing_ThrowsNotFoundException()
    {
        _repository.GetByIdAsync(99, Arg.Any<CancellationToken>()).Returns((Exercise?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => CreateService().ToggleCompleteAsync(99, CancellationToken.None));
    }
}
