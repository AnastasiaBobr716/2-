using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Repit.Domain.Common;
using Repit.Domain.Entities;
using Repit.Domain.Enums;
using Repit.Domain.Interfaces;
using Repit.Domain.Services;
using Repit.Presentation.Common;
using Repit.Presentation.Controllers;
using Repit.Presentation.Dtos.Users;
using Repit.Presentation.Validators;


namespace Repit.Tests.Presentation;

/// <summary>
/// Тесты UsersController.
/// </summary>
public class UsersControllerTests
{
    private readonly IUserRepository _repository = Substitute.For<IUserRepository>();
    private readonly IUserDomainService _domainService = Substitute.For<IUserDomainService>();

    private UsersController CreateController() => new(
        _repository,
        _domainService,
        new CreateUserDtoValidator(),
        new UpdateUserDtoValidator());

    private static User CreateUser() => new()
    {
        Id = 1,
        FirstName = "Иван",
        LastName = "Петров",
        Email = "ivan.petrov@example.com",
        Role = UserRole.Admin,
        CreatedAt = DateTime.UtcNow,
        IsActive = true
    };

    /// <summary>
    /// GET возвращает 200 и пагинированный список.
    /// </summary>
    [Fact]
    public async Task Get_ReturnsOkWithPaginatedUsers()
    {
        _repository.GetAsync(1, 10, null, Arg.Any<CancellationToken>())
            .Returns(new PaginatedResponse<User>
            {
                Items = new[] { CreateUser() },
                TotalCount = 1,
                Page = 1,
                PageSize = 10
            });

        var result = await CreateController().Get(1, 10, null, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<ApiResponse<PaginatedResponse<UserResponseDto>>>(ok.Value);
        Assert.True(payload.Success);
        Assert.NotNull(payload.Data);
        Assert.Single(payload.Data!.Items);
        Assert.Equal(1, payload.Data.TotalCount);
    }

    /// <summary>
    /// GET несуществующего пользователя возвращает 404.
    /// </summary>
    [Fact]
    public async Task GetById_WhenMissing_ReturnsNotFound()
    {
        _repository.GetByIdAsync(99, Arg.Any<CancellationToken>()).Returns((User?)null);

        var result = await CreateController().GetById(99, CancellationToken.None);

        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    /// <summary>
    /// POST с валидными данными возвращает 201.
    /// </summary>
    [Fact]
    public async Task Create_WithValidData_ReturnsCreated()
    {
        _repository.CreateAsync(Arg.Any<User>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                var user = call.Arg<User>();
                user.Id = 10;
                return user;
            });

        var dto = new CreateUserDto
        {
            FirstName = "Ольга",
            LastName = "Смирнова",
            Email = "olga.smirnova@example.com",
            Role = UserRole.User
        };

        var result = await CreateController().Create(dto, CancellationToken.None);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(201, created.StatusCode);
    }

    /// <summary>
    /// POST с пустым email возвращает 400.
    /// </summary>
    [Fact]
    public async Task Create_WithEmptyEmail_ReturnsBadRequest()
    {
        var dto = new CreateUserDto
        {
            FirstName = "Ольга",
            LastName = "Смирнова",
            Email = string.Empty,
            Role = UserRole.User
        };

        var result = await CreateController().Create(dto, CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    /// <summary>
    /// DELETE существующего пользователя возвращает 200 с ApiResponse&lt;bool&gt;.
    /// </summary>
    [Fact]
    public async Task Delete_WhenExists_ReturnsOkWithTrue()
    {
        _repository.DeleteAsync(1, Arg.Any<CancellationToken>()).Returns(true);

        var result = await CreateController().Delete(1, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var payload = Assert.IsType<ApiResponse<bool>>(ok.Value);
        Assert.True(payload.Success);
        Assert.True(payload.Data);
    }

    /// <summary>
    /// DELETE несуществующего пользователя возвращает 404.
    /// </summary>
    [Fact]
    public async Task Delete_WhenMissing_ReturnsNotFound()
    {
        _repository.DeleteAsync(99, Arg.Any<CancellationToken>()).Returns(false);

        var result = await CreateController().Delete(99, CancellationToken.None);

        Assert.IsType<NotFoundObjectResult>(result.Result);
    }
}
