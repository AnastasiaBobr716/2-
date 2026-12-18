using Microsoft.EntityFrameworkCore;
using Repit.Domain.Entities;
using Repit.Domain.Enums;
using Repit.Infrastructure.Persistence.Ef;

namespace Repit.Tests.Database;

public class RepitPostgresIntegrationTests
{
    [Fact]
    public async Task PostgreSql_PersistsUsersAndProducts_AndEnforcesUniqueUserEmail()
    {
        var connectionString = Environment.GetEnvironmentVariable("TEST_DATABASE_CONNECTION");
        Assert.False(string.IsNullOrWhiteSpace(connectionString),
            "Задайте TEST_DATABASE_CONNECTION из GitHub Secret TEST_DB_PASSWORD.");

        var options = new DbContextOptionsBuilder<RepitDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        string email;
        await using (var context = new RepitDbContext(options))
        {
            Assert.Equal("repit_test", context.Database.GetDbConnection().Database);
            await context.Database.EnsureCreatedAsync();

            email = $"db-test-{Guid.NewGuid():N}@example.test";
            context.Users.Add(new User
            {
                FirstName = "Database",
                LastName = "Test",
                Email = email,
                Role = UserRole.User,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                PasswordHash = "test-hash",
                PasswordSalt = "test-salt"
            });
            await context.SaveChangesAsync();

            var storedUser = await context.Users.SingleAsync(x => x.Email == email);
            Assert.Equal("Database", storedUser.FirstName);
            Assert.Equal("test-hash", storedUser.PasswordHash);

            var product = new Product
            {
                Name = $"Integration product {Guid.NewGuid():N}",
                Description = "Created by automated PostgreSQL test",
                Price = 12.50m,
                Category = ProductCategory.Other,
                InStock = true,
                CreatedAt = DateTime.UtcNow
            };
            context.Products.Add(product);
            await context.SaveChangesAsync();

            var storedProduct = await context.Products.SingleAsync(x => x.Name == product.Name);
            Assert.Equal(12.50m, storedProduct.Price);
            Assert.Equal(ProductCategory.Other, storedProduct.Category);
        }

        await using var conflictContext = new RepitDbContext(options);
        conflictContext.Users.Add(new User
        {
            FirstName = "Duplicate",
            LastName = "Email",
            Email = email,
            Role = UserRole.User,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => conflictContext.SaveChangesAsync());
    }

    [Fact]
    public void EfModel_MapsExpectedTablesAndUniqueEmailIndex()
    {
        var options = new DbContextOptionsBuilder<RepitDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        using var context = new RepitDbContext(options);

        Assert.Equal("users", context.Model.FindEntityType(typeof(User))!.GetTableName());
        Assert.Equal("products", context.Model.FindEntityType(typeof(Product))!.GetTableName());

        var userEntity = context.Model.FindEntityType(typeof(User))!;
        Assert.Contains(userEntity.GetIndexes(), index =>
            index.IsUnique && index.Properties.Any(property => property.Name == nameof(User.Email)));
    }
}
