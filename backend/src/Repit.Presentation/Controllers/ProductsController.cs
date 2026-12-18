using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Repit.Domain.Common;
using Repit.Domain.Entities;
using Repit.Domain.Interfaces;
using Repit.Presentation.Common;
using Repit.Presentation.Dtos.Products;
using Repit.Presentation.Mapping;

namespace Repit.Presentation.Controllers;

/// <summary>
/// CRUD-операции над продуктами.
/// GET — публичные, POST/PUT/DELETE — под [Authorize].
/// </summary>
[ApiController]
[Route("api/products")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _repository;
    private readonly IValidator<CreateProductDto> _createValidator;
    private readonly IValidator<UpdateProductDto> _updateValidator;

    /// <summary>
    /// Создаёт контроллер.
    /// </summary>
    /// <param name="repository">Репозиторий продуктов.</param>
    /// <param name="createValidator">Валидатор создания.</param>
    /// <param name="updateValidator">Валидатор обновления.</param>
    public ProductsController(
        IProductRepository repository,
        IValidator<CreateProductDto> createValidator,
        IValidator<UpdateProductDto> updateValidator)
    {
        _repository = repository;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    /// <summary>
    /// Возвращает страницу продуктов или результаты поиска.
    /// </summary>
    /// <param name="page">Номер страницы (с 1).</param>
    /// <param name="pageSize">Размер страницы.</param>
    /// <param name="search">Строка поиска по названию или описанию.</param>
    /// <param name="ct">Токен отмены.</param>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<PaginatedResponse<ProductResponseDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ProductResponseDto>>), StatusCodes.Status200OK)]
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
            var found = result.Items.Select(p => p.ToDto()).ToList();
            return Ok(ApiResponse<IReadOnlyList<ProductResponseDto>>.Ok(
                found,
                $"Найдено {result.TotalCount} продуктов."));
        }

        var paginated = new PaginatedResponse<ProductResponseDto>
        {
            Items = result.Items.Select(p => p.ToDto()).ToList(),
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize
        };

        return Ok(ApiResponse<PaginatedResponse<ProductResponseDto>>.Ok(paginated, "Продукты загружены."));
    }

    /// <summary>
    /// Возвращает продукт по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор продукта.</param>
    /// <param name="ct">Токен отмены.</param>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<ProductResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ProductResponseDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProductResponseDto>>> GetById(int id, CancellationToken ct = default)
    {
        if (id <= 0)
        {
            return BadRequest(ApiResponse<ProductResponseDto>.Fail("Идентификатор должен быть больше 0."));
        }

        var product = await _repository.GetByIdAsync(id, ct);
        if (product is null)
        {
            return NotFound(ApiResponse<ProductResponseDto>.Fail($"Продукт с ID {id} не найден."));
        }

        return Ok(ApiResponse<ProductResponseDto>.Ok(product.ToDto(), "Продукт найден."));
    }

    /// <summary>
    /// Создаёт новый продукт.
    /// </summary>
    /// <param name="dto">Данные продукта.</param>
    /// <param name="ct">Токен отмены.</param>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<ProductResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<ProductResponseDto>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<ProductResponseDto>>> Create(
        [FromBody] CreateProductDto dto,
        CancellationToken ct = default)
    {
        var validation = await _createValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            return BadRequest(ApiResponse<ProductResponseDto>.Fail(JoinErrors(validation)));
        }

        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Category = dto.Category,
            InStock = dto.InStock ?? true,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _repository.CreateAsync(product, ct);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            ApiResponse<ProductResponseDto>.Ok(created.ToDto(), "Продукт создан."));
    }

    /// <summary>
    /// Полностью обновляет продукт.
    /// </summary>
    /// <param name="id">Идентификатор продукта.</param>
    /// <param name="dto">Новые данные.</param>
    /// <param name="ct">Токен отмены.</param>
    [HttpPut("{id:int}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<ProductResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<ProductResponseDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<ProductResponseDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ProductResponseDto>>> Update(
        int id,
        [FromBody] UpdateProductDto dto,
        CancellationToken ct = default)
    {
        if (id <= 0)
        {
            return BadRequest(ApiResponse<ProductResponseDto>.Fail("Идентификатор должен быть больше 0."));
        }

        dto.Id = id;

        var validation = await _updateValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
        {
            return BadRequest(ApiResponse<ProductResponseDto>.Fail(JoinErrors(validation)));
        }

        var existing = await _repository.GetByIdAsync(id, ct);
        if (existing is null)
        {
            return NotFound(ApiResponse<ProductResponseDto>.Fail($"Продукт с ID {id} не найден."));
        }

        var product = new Product
        {
            Id = id,
            Name = dto.Name ?? existing.Name,
            Description = dto.Description ?? existing.Description,
            Price = dto.Price ?? existing.Price,
            Category = dto.Category ?? existing.Category,
            InStock = dto.InStock ?? existing.InStock,
            CreatedAt = existing.CreatedAt
        };

        var updated = await _repository.UpdateAsync(product, ct);
        if (updated is null)
        {
            return NotFound(ApiResponse<ProductResponseDto>.Fail($"Продукт с ID {id} не найден."));
        }

        return Ok(ApiResponse<ProductResponseDto>.Ok(updated.ToDto(), "Продукт обновлён."));
    }

    /// <summary>
    /// Удаляет продукт.
    /// </summary>
    /// <param name="id">Идентификатор продукта.</param>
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
            return NotFound(ApiResponse<bool>.Fail($"Продукт с ID {id} не найден."));
        }

        return Ok(ApiResponse<bool>.Ok(true, "Продукт удалён."));
    }

    private static string JoinErrors(FluentValidation.Results.ValidationResult validation) =>
        "Ошибка валидации: " + string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
}
