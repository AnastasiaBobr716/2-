using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Repit.Domain.Common;
using Repit.Domain.Entities;
using Repit.Domain.Exceptions;
using Repit.Domain.Interfaces;
using Repit.Domain.Services;
using Repit.Presentation.Common;
using Repit.Presentation.Dtos.Exercises;
using Repit.Presentation.Mapping;

namespace Repit.Presentation.Controllers;

/// <summary>
/// CRUD-операции над упражнениями и управление статусом выполнения.
/// GET — публичные, POST/PUT/PATCH/DELETE — под [Authorize].
/// Создание/обновление используют ID аутентифицированного пользователя.
/// </summary>
[ApiController]
[Route("api/exercises")]
[Produces("application/json")]
public class ExercisesController : ControllerBase
{
    private readonly IExerciseRepository _repository;
    private readonly IExerciseDomainService _domainService;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<CreateExerciseDto> _createValidator;
    private readonly IValidator<UpdateExerciseDto> _updateValidator;

    /// <summary>
    /// Создаёт контроллер.
    /// </summary>
    /// <param name="repository">Репозиторий упражнений.</param>
    /// <param name="domainService">Доменный сервис упражнений.</param>
    /// <param name="currentUser">Сервис текущего аутентифицированного пользователя.</param>
    /// <param name="createValidator">Валидатор создания.</param>
    /// <param name="updateValidator">Валидатор обновления.</param>
    public ExercisesController(
        IExerciseRepository repository,
        IExerciseDomainService domainService,
        ICurrentUserService currentUser,
        IValidator<CreateExerciseDto> createValidator,
        IValidator<UpdateExerciseDto> updateValidator)
    {
        _repository = repository;
        _domainService = domainService;
        _currentUser = currentUser;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    /// <summary>
    /// Возвращает страницу упражнений или результаты поиска.
    /// </summary>
    /// <param name="page">Номер страницы (с 1).</param>
    /// <param name="pageSize">Размер страницы.</param>
    /// <param name="search">Строка поиска по названию или описанию.</param>
    /// <param name="ct">Токен отмены.</param>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<PaginatedResponse<ExerciseResponseDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ExerciseResponseDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<object>>> Get(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        CancellationToken ct = default)
    {
        if (page < 1)
        {
            return BadRequest(ApiResponse<object>.Fail("Параметр page должен быть больше 0."));
        }

        if (pageSize < 1)
        {
            return BadRequest(ApiResponse<object>.Fail("Параметр pageSize должен быть больше 0."));
        }

        var result = await _repository.GetAsync(page, pageSize, search, ct);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var found = result.Items.Select(e => e.ToDto()).ToList();
            return Ok(ApiResponse<IReadOnlyList<ExerciseResponseDto>>.Ok(
                found,
                $"Найдено {result.TotalCount} упражнений."));
        }

        var paginated = new PaginatedResponse<ExerciseResponseDto>
        {
            Items = result.Items.Select(e => e.ToDto()).ToList(),
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize
        };

        return Ok(ApiResponse<PaginatedResponse<ExerciseResponseDto>>.Ok(paginated, "Упражнения загружены."));
    }

    /// <summary>
    /// Возвращает упражнение по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор упражнения.</param>
    /// <param name="ct">Токен отмены.</param>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<ExerciseResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ExerciseResponseDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ExerciseResponseDto>>> GetById(int id, CancellationToken ct = default)
    {
        if (id <= 0)
        {
            return BadRequest(ApiResponse<ExerciseResponseDto>.Fail("Идентификатор должен быть больше 0."));
        }

        var exercise = await _repository.GetByIdAsync(id, ct);
        if (exercise is null)
        {
            return NotFound(ApiResponse<ExerciseResponseDto>.Fail($"Упражнение с ID {id} не найдено."));
        }

        return Ok(ApiResponse<ExerciseResponseDto>.Ok(exercise.ToDto(), "Упражнение найдено."));
    }

    /// <summary>
    /// Создаёт новое упражнение (залогиненный пользователь).
    /// </summary>
    /// <param name="dto">Данные упражнения.</param>
    /// <param name="ct">Токен отмены.</param>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<ExerciseResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<ExerciseResponseDto>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<ExerciseResponseDto>>> Create(
        [FromBody] CreateExerciseDto dto,
        CancellationToken ct = default)
    {
        var validation = await _createValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            return BadRequest(ApiResponse<ExerciseResponseDto>.Fail(JoinErrors(validation)));
        }

        // ID владельца берётся из аутентифицированного пользователя, а не из тела запроса.
        var exercise = new Exercise
        {
            UserId = _currentUser.UserId,
            Name = dto.Name,
            Description = dto.Description,
            Sets = dto.Sets,
            Reps = dto.Reps,
            Weight = dto.Weight,
            Duration = dto.Duration,
            IsCompleted = false,
            CompletedAt = null
        };

        var created = await _repository.CreateAsync(exercise, ct);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            ApiResponse<ExerciseResponseDto>.Ok(created.ToDto(), "Упражнение создано."));
    }

    /// <summary>
    /// Полностью обновляет упражнение (залогиненный пользователь).
    /// </summary>
    /// <param name="id">Идентификатор упражнения.</param>
    /// <param name="dto">Новые данные.</param>
    /// <param name="ct">Токен отмены.</param>
    [HttpPut("{id:int}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<ExerciseResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ExerciseResponseDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<ExerciseResponseDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ExerciseResponseDto>>> Update(
        int id,
        [FromBody] UpdateExerciseDto dto,
        CancellationToken ct = default)
    {
        if (id <= 0)
        {
            return BadRequest(ApiResponse<ExerciseResponseDto>.Fail("Идентификатор должен быть больше 0."));
        }

        dto.Id = id;

        var validation = await _updateValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            return BadRequest(ApiResponse<ExerciseResponseDto>.Fail(JoinErrors(validation)));
        }

        var existing = await _repository.GetByIdAsync(id, ct);
        if (existing is null)
        {
            return NotFound(ApiResponse<ExerciseResponseDto>.Fail($"Упражнение с ID {id} не найдено."));
        }

        // UserId сохраняется от владельца; менять владельца нельзя через этот эндпоинт.
        var exercise = new Exercise
        {
            Id = id,
            UserId = existing.UserId,
            Name = dto.Name ?? existing.Name,
            Description = dto.Description ?? existing.Description,
            Sets = dto.Sets ?? existing.Sets,
            Reps = dto.Reps ?? existing.Reps,
            Weight = dto.Weight ?? existing.Weight,
            Duration = dto.Duration ?? existing.Duration,
            IsCompleted = dto.IsCompleted ?? existing.IsCompleted,
            CompletedAt = existing.CompletedAt
        };

        var updated = await _repository.UpdateAsync(exercise, ct);
        if (updated is null)
        {
            return NotFound(ApiResponse<ExerciseResponseDto>.Fail($"Упражнение с ID {id} не найдено."));
        }

        return Ok(ApiResponse<ExerciseResponseDto>.Ok(updated.ToDto(), "Упражнение обновлено."));
    }

    /// <summary>
    /// Переключает статус выполнения упражнения (залогиненный пользователь).
    /// </summary>
    /// <param name="id">Идентификатор упражнения.</param>
    /// <param name="ct">Токен отмены.</param>
    [HttpPatch("{id:int}/toggle-complete")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<ExerciseResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ExerciseResponseDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<ExerciseResponseDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ExerciseResponseDto>>> ToggleComplete(
        int id,
        CancellationToken ct = default)
    {
        try
        {
            var exercise = await _domainService.ToggleCompleteAsync(id, ct);
            var message = exercise.IsCompleted
                ? "Упражнение отмечено как выполненное."
                : "Отметка о выполнении снята.";

            return Ok(ApiResponse<ExerciseResponseDto>.Ok(exercise.ToDto(), message));
        }
        catch (NotFoundException ex)
        {
            return NotFound(ApiResponse<ExerciseResponseDto>.Fail(ex.Message));
        }
        catch (DomainValidationException ex)
        {
            return BadRequest(ApiResponse<ExerciseResponseDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Удаляет упражнение (залогиненный пользователь).
    /// </summary>
    /// <param name="id">Идентификатор упражнения.</param>
    /// <param name="ct">Токен отмены.</param>
    [HttpDelete("{id:int}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(int id, CancellationToken ct = default)
    {
        if (id <= 0)
        {
            return BadRequest(ApiResponse<bool>.Fail("Идентификатор должен быть больше 0."));
        }

        var deleted = await _repository.DeleteAsync(id, ct);
        if (!deleted)
        {
            return NotFound(ApiResponse<bool>.Fail($"Упражнение с ID {id} не найдено."));
        }

        return Ok(ApiResponse<bool>.Ok(true, "Упражнение удалено."));
    }

    private static string JoinErrors(FluentValidation.Results.ValidationResult validation) =>
        "Ошибка валидации: " + string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
}
