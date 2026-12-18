using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Repit.Domain.Entities;
using Repit.Domain.Exceptions;
using Repit.Domain.Interfaces;
using Repit.Domain.Services;
using Repit.Presentation.Common;
using Repit.Presentation.Controllers;
using Repit.Presentation.Dtos.Exercises;
using Repit.Presentation.Validators;

namespace Repit.Tests.Presentation;

/// <summary>
/// Тесты ExercisesController.
/// </summary>
public class ExercisesControllerTests
{
    private readonly IExerciseRepository _repository = Substitute.For<IExerciseRepository>();
    private readonly IExerciseDomainService _domainService = Substitute.For<IExerciseDomainService>();
    private readonly ICurrentUserService _currentUser = Substitute.For<ICurrentUserService>();

    private ExercisesController CreateController()
    {
        _currentUser.UserId.Returns(1);
        _currentUser.IsAuthenticated.Returns(true);
        _currentUser.Role.Returns("Admin");

        return new ExercisesController(
            _repository,
            _domainService,
            _currentUser,
            new CreateExerciseDtoValidator(),
            new UpdateExerciseDtoValidator());
    }

    /// <summary>
    /// PATCH toggle-complete возвращает 200 и обновлённое упражнение.
    /// </summary>
    [Fact]
    public async Task ToggleComplete_ReturnsOkWithUpdatedExercise()
    {
        var exercise = new Exercise
        {
            Id = 4,
            Name = "Подтягивания",
            Sets = 3,
            Reps = 10,
            IsCompleted = true,
            CompletedAt = DateTime.UtcNow
        };

        _domainService.ToggleCompleteAsync(4, Arg.Any<CancellationToken>()).Returns(exercise);

        var result = await CreateController().ToggleComplete(4, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<ApiResponse<ExerciseResponseDto>>(ok.Value);
        Assert.True(payload.Success);
        Assert.True(payload.Data!.IsCompleted);
    }

    /// <summary>
    /// PATCH несуществующего упражнения возвращает 404.
    /// </summary>
    [Fact]
    public async Task ToggleComplete_WhenMissing_ReturnsNotFound()
    {
        _domainService.ToggleCompleteAsync(99, Arg.Any<CancellationToken>())
            .Returns<Task<Exercise>>(_ => throw new NotFoundException("Упражнение с ID 99 не найдено."));

        var result = await CreateController().ToggleComplete(99, CancellationToken.None);

        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    /// <summary>
    /// POST с невалидным количеством подходов возвращает 400.
    /// </summary>
    [Fact]
    public async Task Create_WithInvalidSets_ReturnsBadRequest()
    {
        var dto = new CreateExerciseDto
        {
            Name = "Выпады",
            Description = "Выпады с гантелями",
            Sets = 0,
            Reps = 12
        };

        var result = await CreateController().Create(dto, CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }
}
