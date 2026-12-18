namespace Repit.Infrastructure.Configuration;

/// <summary>
/// Параметры JWT-токена. Секрет (SecretKey) хранится в user-secrets, не в appsettings.json.
/// </summary>
public class JwtSettings
{
    /// <summary>Имя секции конфигурации.</summary>
    public const string SectionName = "Jwt";

    /// <summary>Издатель токена (обычно URL бэкенда).</summary>
    public string Issuer { get; set; } = "repit-api";

    /// <summary>Аудитория токена (обычно URL фронтенда или имя приложения).</summary>
    public string Audience { get; set; } = "repit-web";

    /// <summary>Срок жизни токена в минутах.</summary>
    public int ExpiryMinutes { get; set; } = 60;

    /// <summary>Симметричный ключ подписи (минимум 32 символа). Из user-secrets.</summary>
    public string SecretKey { get; set; } = string.Empty;
}
