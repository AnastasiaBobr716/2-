namespace Repit.Infrastructure.Configuration;

/// <summary>
/// Strongly-typed настройки приложения.
/// </summary>
public class AppSettingsOptions
{
    /// <summary>Имя секции в конфигурации.</summary>
    public const string SectionName = "AppSettings";

    /// <summary>URL фронтенда для CORS.</summary>
    public string FrontendUrl { get; set; } = "http://localhost:4200";

    /// <summary>Размер страницы по умолчанию.</summary>
    public int DefaultPageSize { get; set; } = 10;

    /// <summary>Максимальный размер страницы.</summary>
    public int MaxPageSize { get; set; } = 100;
}
