using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Repit.Domain.Interfaces;
using Repit.Infrastructure.Auth;
using Repit.Infrastructure.Configuration;
using Repit.Infrastructure.Persistence.Ef;
using Repit.Infrastructure.Repositories.Ef;
using Repit.Infrastructure.Repositories.Postgres;

namespace Repit.Infrastructure.Persistence;

/// <summary>
/// Регистрация persistence-слоя и подсистемы аутентификации.
/// </summary>
public static class StorageServiceCollectionExtensions
{
    /// <summary>
    /// Подключает PostgreSQL: регистрирует источник данных Npgsql, EF Core DbContext,
    /// реализации репозиториев и сервисы аутентификации (PBKDF2/JWT/текущий пользователь).
    /// </summary>
    /// <param name="services">Коллекция сервисов DI.</param>
    /// <param name="configuration">Конфигурация приложения.</param>
    public static IServiceCollection AddRepitStorage(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection не задан.");

        // NpgsqlDataSource (пул соединений) — singleton.
        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
        var dataSource = dataSourceBuilder.Build();
        services.AddSingleton(dataSource);

        // EF Core DbContext для User и Product.
        services.AddDbContext<RepitDbContext>(options =>
            options.UseNpgsql(dataSource));

        // Репозитории.
        services.AddScoped<IUserRepository, EfUserRepository>();
        services.AddScoped<IProductRepository, EfProductRepository>();
        services.AddScoped<IExerciseRepository, NpgsqlExerciseRepository>();

        // ── Auth (лаба №5) ──
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.AddSingleton<JwtTokenService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        return services;
    }
}
