using Repit.Domain.Entities;

namespace Repit.Domain.Services;

/// <summary>
/// Доменный сервис пользователей: бизнес-правила создания и изменения.
/// </summary>
public interface IUserDomainService
{
    /// <summary>Проверяет данные нового пользователя (формат email, роль, уникальность).</summary>
    Task ValidateCreateAsync(User user, CancellationToken ct);

    /// <summary>Проверяет данные при обновлении пользователя.</summary>
    Task ValidateUpdateAsync(User user, CancellationToken ct);
}
