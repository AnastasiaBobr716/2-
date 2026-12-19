using NSubstitute;
using Repit.Domain.Entities;
using Repit.Domain.Enums;
using Repit.Domain.Interfaces;
using Repit.Infrastructure.Auth;

namespace Repit.Tests.Auth;

// Проверки логики входа и установки пароля с изолированными зависимостями.
public class AuthServiceTests
{
    // Репозиторий и хешер заменены подменами, чтобы тестировать только AuthService.
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IPasswordHasher _hasher = Substitute.For<IPasswordHasher>();

    // Создаёт сервис с теми же подменами, что настроены в тесте.
    private AuthService CreateService() => new(_users, _hasher);

    // Фабрика стандартной активной учётной записи с сохранёнными хешем и солью.
    private static User CreateUser() => new()
    {
        Id = 17,
        FirstName = "Анна",
        LastName = "Иванова",
        Email = "anna@example.com",
        Role = UserRole.User,
        IsActive = true,
        PasswordHash = "stored-hash",
        PasswordSalt = "stored-salt"
    };

    // Проверяем пустые, пробельные и неполные учётные данные.
    [Theory]
    [InlineData("", "password")]
    [InlineData("   ", "password")]
    [InlineData("anna@example.com", "")]
    public async Task AuthenticateAsync_RejectsMissingCredentialsWithoutRepositoryLookup(
        string email,
        string password)
    {
        // Пытаемся войти с некорректным набором логина и пароля.
        var result = await CreateService().AuthenticateAsync(email, password, CancellationToken.None);

        // Вход отклонён и база не опрашивалась по заведомо пустому email.
        Assert.Null(result);
        await _users.DidNotReceive()
            .GetByEmailAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AuthenticateAsync_ReturnsNullWhenUserDoesNotExist()
    {
        // Настраиваем репозиторий так, будто искомой записи нет.
        _users.GetByEmailAsync("anna@example.com", Arg.Any<CancellationToken>())
            .Returns((User?)null);

        // Выполняем вход и проверяем результат.
        var result = await CreateService().AuthenticateAsync(
            "anna@example.com", "password", CancellationToken.None);

        // Неизвестный пользователь не проходит вход; проверка пароля не вызывается.
        Assert.Null(result);
        _hasher.DidNotReceiveWithAnyArgs().VerifyPassword(default!, default!, default!);
    }

    [Fact]
    public async Task AuthenticateAsync_RejectsInactiveUser()
    {
        // Подготавливаем существующую, но отключённую учётную запись.
        var user = CreateUser();
        user.IsActive = false;
        _users.GetByEmailAsync(user.Email, Arg.Any<CancellationToken>()).Returns(user);

        // Сервис должен отказать до проверки пароля.
        var result = await CreateService().AuthenticateAsync(
            user.Email, "password", CancellationToken.None);

        // Неактивный пользователь не аутентифицируется, хешер не вызывается.
        Assert.Null(result);
        _hasher.DidNotReceiveWithAnyArgs().VerifyPassword(default!, default!, default!);
    }

    // Пароль нельзя проверить, если в хранилище не хватает хеша или соли.
    [Theory]
    [InlineData(null, "stored-salt")]
    [InlineData("stored-hash", null)]
    [InlineData("", "stored-salt")]
    [InlineData("stored-hash", "")]
    public async Task AuthenticateAsync_RejectsUserWithoutStoredPassword(
        string? hash,
        string? salt)
    {
        // Удаляем одно из обязательных значений пароля.
        var user = CreateUser();
        user.PasswordHash = hash;
        user.PasswordSalt = salt;
        _users.GetByEmailAsync(user.Email, Arg.Any<CancellationToken>()).Returns(user);

        // Пробуем войти для пользователя с неполными данными пароля.
        var result = await CreateService().AuthenticateAsync(
            user.Email, "password", CancellationToken.None);

        // Вход отклоняется до вызова хешера.
        Assert.Null(result);
        _hasher.DidNotReceiveWithAnyArgs().VerifyPassword(default!, default!, default!);
    }

    [Fact]
    public async Task AuthenticateAsync_ReturnsUserWhenPasswordMatches()
    {
        // Подготавливаем пользователя и успешный результат проверки хеша.
        var user = CreateUser();
        _users.GetByEmailAsync(user.Email, Arg.Any<CancellationToken>()).Returns(user);
        _hasher.VerifyPassword("password", user.PasswordHash!, user.PasswordSalt!).Returns(true);

        // Выполняем попытку входа с корректным паролем.
        var result = await CreateService().AuthenticateAsync(
            user.Email, "password", CancellationToken.None);

        // Сервис возвращает исходную запись пользователя.
        Assert.Same(user, result);
    }

    [Fact]
    public async Task AuthenticateAsync_ReturnsNullWhenPasswordDoesNotMatch()
    {
        // Репозиторий находит пользователя, но хешер отклоняет пароль.
        var user = CreateUser();
        _users.GetByEmailAsync(user.Email, Arg.Any<CancellationToken>()).Returns(user);
        _hasher.VerifyPassword("wrong", user.PasswordHash!, user.PasswordSalt!).Returns(false);

        // Передаём неверный пароль в сценарий аутентификации.
        var result = await CreateService().AuthenticateAsync(
            user.Email, "wrong", CancellationToken.None);

        // Несовпавший пароль не раскрывает данные пользователя.
        Assert.Null(result);
    }

    [Fact]
    public async Task SetPasswordAsync_ReturnsFalseWhenUserIsMissing()
    {
        // Указываем, что пользователь с таким id не найден.
        _users.GetByIdAsync(17, Arg.Any<CancellationToken>()).Returns((User?)null);

        // Пытаемся назначить пароль отсутствующему пользователю.
        var result = await CreateService().SetPasswordAsync(
            17, "NewPassword1!", CancellationToken.None);

        // Операция неуспешна, хеширование и сохранение не выполняются.
        Assert.False(result);
        _hasher.DidNotReceiveWithAnyArgs().HashPassword(default!);
        await _users.DidNotReceiveWithAnyArgs().UpdateAsync(default!, default);
    }

    [Fact]
    public async Task SetPasswordAsync_HashesAndSavesPassword()
    {
        // Настраиваем найденного пользователя и результат хеширования.
        var user = CreateUser();
        _users.GetByIdAsync(user.Id, Arg.Any<CancellationToken>()).Returns(user);
        _hasher.HashPassword("NewPassword1!").Returns(("new-hash", "new-salt"));
        // Подмена репозитория возвращает объект, который получила на сохранение.
        _users.UpdateAsync(Arg.Any<User>(), Arg.Any<CancellationToken>())
            .Returns(call => call.Arg<User>());

        // Устанавливаем новый пароль через сервис.
        var result = await CreateService().SetPasswordAsync(
            user.Id, "NewPassword1!", CancellationToken.None);

        // Проверяем результат и то, что в пользователя записаны только хеш и соль.
        Assert.True(result);
        Assert.Equal("new-hash", user.PasswordHash);
        Assert.Equal("new-salt", user.PasswordSalt);
        // Репозиторий должен получить обновлённого пользователя ровно один раз.
        await _users.Received(1).UpdateAsync(user, Arg.Any<CancellationToken>());
    }
}
