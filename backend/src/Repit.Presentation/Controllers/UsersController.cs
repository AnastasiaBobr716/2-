using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Repit.Domain.Common;
using Repit.Domain.Entities;
using Repit.Domain.Exceptions;
using Repit.Domain.Interfaces;
using Repit.Domain.Services;
using Repit.Presentation.Common;
using Repit.Presentation.Dtos.Users;
using Repit.Presentation.Mapping;

namespace Repit.Presentation.Controllers;

/// <summary>
/// CRUD-операции над пользователями.
/// GET — публичные, POST/PUT/DELETE — под [Authorize] (требуется роль Admin).
/// </summary>
[ApiController]
[Route("api/users")]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _repository;
    private readonly IUserDomainService _domainService;
    private readonly IValidator<CreateUserDto> _createValidator;
    private readonly IValidator<UpdateUserDto> _updateValidator;

    /// <summary>
    /// Создаёт контроллер.
    /// </summary>
    /// <param name="repository">Репозиторий пользователей.</param>
    /// <param name="domainService">Доменный сервис пользователей.</param>
    /// <param name="createValidator">Валидатор создания.</param>
    /// <param name="updateValidator">Валидатор обновления.</param>
    public UsersController(
        IUserRepository repository,
        IUserDomainService domainService,
        IValidator<CreateUserDto> createValidator,
        IValidator<UpdateUserDto> updateValidator)
    {
        _repository = repository;
        _domainService = domainService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    /// <summary>
    /// Возвращает страницу пользователей или результаты поиска.
    /// </summary>
    /// <param name="page">Номер страницы (с 1).</param>
    /// <param name="pageSize">Размер страницы.</param>
    /// <param name="search">Строка поиска по имени, фамилии или email.</param>
    /// <param name="ct">Токен отмены.</param>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<PaginatedResponse<UserResponseDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<UserResponseDto>>), StatusCodes.Status200OK)]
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
            var found = result.Items.Select(u => u.ToDto()).ToList();
            return Ok(ApiResponse<IReadOnlyList<UserResponseDto>>.Ok(
                found,
                $"Найдено {result.TotalCount} пользователей."));
        }

        var paginated = new PaginatedResponse<UserResponseDto>
        {
            Items = result.Items.Select(u => u.ToDto()).ToList(),
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize
        };

        return Ok(ApiResponse<PaginatedResponse<UserResponseDto>>.Ok(paginated, "Пользователи загружены."));
    }

    /// <summary>
    /// Возвращает пользователя по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор пользователя.</param>
    /// <param name="ct">Токен отмены.</param>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<UserResponseDto>>> GetById(int id, CancellationToken ct = default)
    {
        if (id <= 0)
        {
            return BadRequest(ApiResponse<UserResponseDto>.Fail("Идентификатор должен быть больше 0."));
        }

        var user = await _repository.GetByIdAsync(id, ct);
        if (user is null)
        {
            return NotFound(ApiResponse<UserResponseDto>.Fail($"Пользователь с ID {id} не найден."));
        }

        return Ok(ApiResponse<UserResponseDto>.Ok(user.ToDto(), "Пользователь найден."));
    }

    /// <summary>
    /// Создаёт нового пользователя.
    /// </summary>
    /// <param name="dto">Данные пользователя.</param>
    /// <param name="ct">Токен отмены.</param>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<UserResponseDto>>> Create(
        [FromBody] CreateUserDto dto,
        CancellationToken ct = default)
    {
        var validation = await _createValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            return BadRequest(ApiResponse<UserResponseDto>.Fail(JoinErrors(validation)));
        }

        var user = new User
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Role = dto.Role,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        try
        {
            await _domainService.ValidateCreateAsync(user, ct);
        }
        catch (DomainException ex)
        {
            return BadRequest(ApiResponse<UserResponseDto>.Fail(ex.Message));
        }

        var created = await _repository.CreateAsync(user, ct);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            ApiResponse<UserResponseDto>.Ok(created.ToDto(), "Пользователь создан."));
    }

    /// <summary>
    /// Полностью обновляет пользователя.
    /// </summary>
    /// <param name="id">Идентификатор пользователя.</param>
    /// <param name="dto">Новые данные.</param>
    /// <param name="ct">Токен отмены.</param>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<UserResponseDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<UserResponseDto>>> Update(
        int id,
        [FromBody] UpdateUserDto dto,
        CancellationToken ct = default)
    {
        if (id <= 0)
        {
            return BadRequest(ApiResponse<UserResponseDto>.Fail("Идентификатор должен быть больше 0."));
        }

        dto.Id = id;

        var validation = await _updateValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            return BadRequest(ApiResponse<UserResponseDto>.Fail(JoinErrors(validation)));
        }

        var existing = await _repository.GetByIdAsync(id, ct);
        if (existing is null)
        {
            return NotFound(ApiResponse<UserResponseDto>.Fail($"Пользователь с ID {id} не найден."));
        }

        var user = new User
        {
            Id = id,
            FirstName = dto.FirstName ?? existing.FirstName,
            LastName = dto.LastName ?? existing.LastName,
            Email = dto.Email ?? existing.Email,
            Role = dto.Role ?? existing.Role,
            CreatedAt = existing.CreatedAt,
            IsActive = dto.IsActive ?? existing.IsActive
        };

        try
        {
            await _domainService.ValidateUpdateAsync(user, ct);
        }
        catch (DomainException ex)
        {
            return BadRequest(ApiResponse<UserResponseDto>.Fail(ex.Message));
        }

        var updated = await _repository.UpdateAsync(user, ct);
        if (updated is null)
        {
            return NotFound(ApiResponse<UserResponseDto>.Fail($"Пользователь с ID {id} не найден."));
        }

        return Ok(ApiResponse<UserResponseDto>.Ok(updated.ToDto(), "Пользователь обновлён."));
    }

    /// <summary>
    /// Удаляет пользователя.
    /// </summary>
    /// <param name="id">Идентификатор пользователя.</param>
    /// <param name="ct">Токен отмены.</param>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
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
            return NotFound(ApiResponse<bool>.Fail($"Пользователь с ID {id} не найден."));
        }

        return Ok(ApiResponse<bool>.Ok(true, "Пользователь удалён."));
    }

    private static string JoinErrors(FluentValidation.Results.ValidationResult validation) =>
        "Ошибка валидации: " + string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
}
