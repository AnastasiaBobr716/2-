using Repit.Domain.Entities;
using Repit.Domain.Enums;
using Repit.Domain.Exceptions;
using Repit.Domain.Interfaces;
using Repit.Domain.ValueObjects;

namespace Repit.Domain.Services;

/// <summary>
/// Реализация бизнес-правил для пользователей.
/// </summary>
public class UserDomainService : IUserDomainService
{
    private readonly IUserRepository _repository;

    /// <summary>
    /// Создаёт сервис.
    /// </summary>
    /// <param name="repository">Репозиторий пользователей.</param>
    public UserDomainService(IUserRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task ValidateCreateAsync(User user, CancellationToken ct)
    {
        var email = NormalizeAndValidateBaseFields(user);

        if (await _repository.EmailExistsAsync(email, null, ct))
        {
            throw new DomainValidationException($"Пользователь с email {email} уже существует.");
        }
    }

    /// <inheritdoc />
    public async Task ValidateUpdateAsync(User user, CancellationToken ct)
    {
        var email = NormalizeAndValidateBaseFields(user);

        if (await _repository.EmailExistsAsync(email, user.Id, ct))
        {
            throw new DomainValidationException($"Пользователь с email {email} уже существует.");
        }
    }

    private static string NormalizeAndValidateBaseFields(User user)
    {
        if (user is null)
        {
            throw new DomainValidationException("Пользователь не передан.");
        }

        ValidateName(user.FirstName, "Имя");
        ValidateName(user.LastName, "Фамилия");

        if (!Enum.IsDefined(typeof(UserRole), user.Role))
        {
            throw new DomainValidationException("Недопустимая роль пользователя.");
        }

        var email = Email.Create(user.Email);
        user.Email = email.Value;
        user.FirstName = user.FirstName.Trim();
        user.LastName = user.LastName.Trim();

        return email.Value;
    }

    private static void ValidateName(string? value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainValidationException($"{fieldName} не может быть пустым.");
        }

        var trimmed = value.Trim();
        if (trimmed.Length < 2 || trimmed.Length > 50)
        {
            throw new DomainValidationException($"{fieldName} должно содержать от 2 до 50 символов.");
        }
    }
}
