using Microsoft.EntityFrameworkCore;
using Repit.Domain.Entities;

namespace Repit.Infrastructure.Persistence.Ef;

/// <summary>
/// EF Core DbContext для базы данных repit (PostgreSQL).
/// Используется репозиториями пользователей и продуктов.
/// </summary>
public class RepitDbContext : DbContext
{
    /// <summary>Пользователи.</summary>
    public DbSet<User> Users => Set<User>();

    /// <summary>Продукты.</summary>
    public DbSet<Product> Products => Set<Product>();

    /// <summary>Упражнения.</summary>
    public DbSet<Exercise> Exercises => Set<Exercise>();

    /// <summary>
    /// Создаёт контекст базы данных.
    /// </summary>
    /// <param name="options">Параметры EF Core.</param>
    public RepitDbContext(DbContextOptions<RepitDbContext> options) : base(options) { }

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ── users ──
        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("users");
            e.HasKey(u => u.Id);
            e.Property(u => u.Id).HasColumnName("id").ValueGeneratedOnAdd();
            e.Property(u => u.FirstName).HasColumnName("first_name").HasMaxLength(50).IsRequired();
            e.Property(u => u.LastName).HasColumnName("last_name").HasMaxLength(50).IsRequired();
            e.Property(u => u.Email).HasColumnName("email").HasMaxLength(254).IsRequired();
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.PasswordHash).HasColumnName("password_hash");
            e.Property(u => u.PasswordSalt).HasColumnName("password_salt");
            e.Property(u => u.Role).HasColumnName("role").HasConversion<int>();
            e.Property(u => u.CreatedAt).HasColumnName("created_at").HasColumnType("timestamptz");
            e.Property(u => u.IsActive).HasColumnName("is_active");

            e.HasMany(u => u.Exercises)
                .WithOne(x => x.User!)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ── products ──
        modelBuilder.Entity<Product>(e =>
        {
            e.ToTable("products");
            e.HasKey(p => p.Id);
            e.Property(p => p.Id).HasColumnName("id").ValueGeneratedOnAdd();
            e.Property(p => p.Name).HasColumnName("name").HasMaxLength(120).IsRequired();
            e.Property(p => p.Description).HasColumnName("description").IsRequired();
            e.Property(p => p.Price).HasColumnName("price").HasColumnType("numeric(18,2)");
            e.Property(p => p.Category).HasColumnName("category").HasConversion<int>();
            e.Property(p => p.InStock).HasColumnName("in_stock");
            e.Property(p => p.CreatedAt).HasColumnName("created_at").HasColumnType("timestamptz");
            // Метод GetPrice() возвращает value object Money и не является свойством,
            // поэтому EF Core не маппит его в колонку без дополнительной настройки.
        });

        // ── exercises ──
        modelBuilder.Entity<Exercise>(e =>
        {
            e.ToTable("exercises");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
            e.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(120).IsRequired();
            e.Property(x => x.Description).HasColumnName("description").IsRequired();
            e.Property(x => x.Sets).HasColumnName("sets");
            e.Property(x => x.Reps).HasColumnName("reps");
            e.Property(x => x.Weight).HasColumnName("weight");
            e.Property(x => x.Duration).HasColumnName("duration");
            e.Property(x => x.IsCompleted).HasColumnName("is_completed");
            e.Property(x => x.CompletedAt).HasColumnName("completed_at").HasColumnType("timestamptz");

            e.HasOne(x => x.User)
                .WithMany(u => u.Exercises)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
