using NSubstitute;
using Repit.Domain.Entities;
using Repit.Domain.Enums;
using Repit.Domain.Exceptions;
using Repit.Domain.Interfaces;
using Repit.Domain.Services;

namespace Repit.Tests.Domain;

/// <summary>
/// Тесты доменного сервиса пользователей.
/// </summary>
public class UserDomainServiceTests
{
    private readonly IUserRepository _repository = Substitute.For<IUserRepository>();

    private UserDomainService CreateService() => new(_repository);

    private static User CreateValidUser(string email = "ivan.petrov@example.com") => new()
    {
        FirstName = "Иван",
        LastName = "Петров",
        Email = email,
        Role = UserRole.User
    };

    /// <summary>
    /// Некорректный email отклоняется.
    /// </summary>
    [Fact]
    public async Task ValidateCreateAsync_WithInvalidEmail_ThrowsDomainValidationException()
    {
        var user = CreateValidUser("invalid-email");

        await Assert.ThrowsAsync<DomainValidationException>(
            () => CreateService().ValidateCreateAsync(user, CancellationToken.None));
    }

    /// <summary>
    /// Дублирующийся email отклоняется.
    /// </summary>
    [Fact]
    public async Task ValidateCreateAsync_WithDuplicateEmail_ThrowsDomainValidationException()
    {
        var user = CreateValidUser();
        _repository.EmailExistsAsync("ivan.petrov@example.com", null, Arg.Any<CancellationToken>())
            .Returns(true);

        await Assert.ThrowsAsync<DomainValidationException>(
            () => CreateService().ValidateCreateAsync(user, CancellationToken.None));
    }

    /// <summary>
    /// Корректный пользователь проходит валидацию и email нормализуется.
    /// </summary>
    [Fact]
    public async Task ValidateCreateAsync_WithValidData_NormalizesEmail()
    {
        var user = CreateValidUser("  IVAN.PETROV@EXAMPLE.COM ");
        _repository.EmailExistsAsync("ivan.petrov@example.com", null, Arg.Any<CancellationToken>())
            .Returns(false);

        await CreateService().ValidateCreateAsync(user, CancellationToken.None);

        Assert.Equal("ivan.petrov@example.com", user.Email);
    }
}
