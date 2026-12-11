using Repit.Domain.Entities;
using Repit.Domain.Enums;

namespace Repit.Infrastructure.Persistence;

/// <summary>
/// Потокобезопасное in-memory хранилище (заглушка вместо реальной БД).
/// </summary>
public class InMemoryDataStore
{
    /// <summary>Объект синхронизации для доступа к коллекциям.</summary>
    public object SyncRoot { get; } = new();

    /// <summary>Пользователи.</summary>
    public List<User> Users { get; } = new();

    /// <summary>Продукты.</summary>
    public List<Product> Products { get; } = new();

    /// <summary>Упражнения.</summary>
    public List<Exercise> Exercises { get; } = new();

    /// <summary>
    /// Создаёт хранилище и заполняет его тестовыми данными.
    /// </summary>
    public InMemoryDataStore()
    {
        Seed();
    }

    private void Seed()
    {
        Users.AddRange(new[]
        {
            new User
            {
                Id = 1,
                FirstName = "Иван",
                LastName = "Петров",
                Email = "ivan.petrov@example.com",
                Role = UserRole.Admin,
                CreatedAt = new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Utc),
                IsActive = true
            },
            new User
            {
                Id = 2,
                FirstName = "Мария",
                LastName = "Сидорова",
                Email = "maria.sidorova@example.com",
                Role = UserRole.User,
                CreatedAt = new DateTime(2024, 2, 20, 0, 0, 0, DateTimeKind.Utc),
                IsActive = true
            },
            new User
            {
                Id = 3,
                FirstName = "Алексей",
                LastName = "Козлов",
                Email = "alexey.kozlov@example.com",
                Role = UserRole.Manager,
                CreatedAt = new DateTime(2024, 3, 10, 0, 0, 0, DateTimeKind.Utc),
                IsActive = false
            },
            new User
            {
                Id = 4,
                FirstName = "Елена",
                LastName = "Новикова",
                Email = "elena.novikova@example.com",
                Role = UserRole.User,
                CreatedAt = new DateTime(2024, 4, 5, 0, 0, 0, DateTimeKind.Utc),
                IsActive = true
            },
            new User
            {
                Id = 5,
                FirstName = "Дмитрий",
                LastName = "Волков",
                Email = "dmitry.volkov@example.com",
                Role = UserRole.Guest,
                CreatedAt = new DateTime(2024, 5, 12, 0, 0, 0, DateTimeKind.Utc),
                IsActive = true
            }
        });

        Products.AddRange(new[]
        {
            new Product
            {
                Id = 1,
                Name = "Ноутбук",
                Description = "Мощный ноутбук для работы и игр",
                Price = 89990m,
                Category = ProductCategory.Electronics,
                InStock = true,
                CreatedAt = new DateTime(2024, 1, 10, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 2,
                Name = "Футболка",
                Description = "Удобная хлопковая футболка",
                Price = 1990m,
                Category = ProductCategory.Clothing,
                InStock = true,
                CreatedAt = new DateTime(2024, 2, 15, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 3,
                Name = "Книга \"Angular\"",
                Description = "Полное руководство по Angular",
                Price = 3500m,
                Category = ProductCategory.Books,
                InStock = false,
                CreatedAt = new DateTime(2024, 3, 20, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 4,
                Name = "Кофемашина",
                Description = "Автоматическая кофемашина",
                Price = 45990m,
                Category = ProductCategory.Electronics,
                InStock = true,
                CreatedAt = new DateTime(2024, 4, 5, 0, 0, 0, DateTimeKind.Utc)
            },
            new Product
            {
                Id = 5,
                Name = "Шоколад",
                Description = "Молочный шоколад 70% какао",
                Price = 450m,
                Category = ProductCategory.Food,
                InStock = true,
                CreatedAt = new DateTime(2024, 5, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        });

        Exercises.AddRange(new[]
        {
            new Exercise
            {
                Id = 1,
                Name = "Отжимания",
                Description = "Классические отжимания от пола",
                Sets = 3,
                Reps = 15,
                IsCompleted = true,
                CompletedAt = new DateTime(2026, 10, 8, 10, 30, 0, DateTimeKind.Utc)
            },
            new Exercise
            {
                Id = 2,
                Name = "Приседания",
                Description = "Приседания со штангой",
                Sets = 4,
                Reps = 12,
                Weight = 60,
                IsCompleted = true,
                CompletedAt = new DateTime(2026, 10, 8, 10, 45, 0, DateTimeKind.Utc)
            },
            new Exercise
            {
                Id = 3,
                Name = "Планка",
                Description = "Статическое упражнение на кор",
                Sets = 3,
                Reps = 1,
                Duration = 60,
                IsCompleted = true,
                CompletedAt = new DateTime(2026, 10, 8, 11, 0, 0, DateTimeKind.Utc)
            },
            new Exercise
            {
                Id = 4,
                Name = "Подтягивания",
                Description = "Подтягивания на турнике",
                Sets = 3,
                Reps = 10,
                IsCompleted = false
            }
        });
    }
}
