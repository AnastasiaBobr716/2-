using Microsoft.EntityFrameworkCore;
using Repit.Domain.Entities;
using Repit.Infrastructure.Persistence.Ef;

namespace Repit.Tests.Database;

public class RepitDbContextTests
{
    private static RepitDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<RepitDbContext>()
            .UseInMemoryDatabase($"repit-tests-{Guid.NewGuid()}")
            .Options;

        return new RepitDbContext(options);
    }

    [Fact]
    public async Task User_CanBeSavedAndReadBack()
    {
        await using var context = CreateContext();
        var user = new User
        {
            FirstName = "Anna",
            LastName = "Smith",
            Email = "anna@example.com",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(user);
        await context.SaveChangesAsync();

        var saved = await context.Users.SingleAsync(x => x.Email == "anna@example.com");

        Assert.Equal("Anna", saved.FirstName);
        Assert.Equal("Smith", saved.LastName);
        Assert.True(saved.IsActive);
        Assert.NotEqual(0, saved.Id);
    }

    [Fact]
    public void UserMapping_HasExpectedTableAndUniqueEmailIndex()
    {
        using var context = CreateContext();
        var entity = context.Model.FindEntityType(typeof(User));

        Assert.NotNull(entity);
        Assert.Equal("users", entity!.GetTableName());

        var emailProperty = entity.FindProperty(nameof(User.Email));
        Assert.NotNull(emailProperty);
        Assert.Equal("email", emailProperty!.GetColumnName());

        var emailIndex = entity.GetIndexes()
            .SingleOrDefault(index => index.Properties.Any(property => property.Name == nameof(User.Email)));

        Assert.NotNull(emailIndex);
        Assert.True(emailIndex!.IsUnique);
    }

    [Fact]
    public void ExerciseRelationship_UsesCascadeDelete()
    {
        using var context = CreateContext();
        var exercise = context.Model.FindEntityType(typeof(Exercise));

        Assert.NotNull(exercise);

        var foreignKey = exercise!.GetForeignKeys()
            .SingleOrDefault(key => key.PrincipalEntityType.ClrType == typeof(User));

        Assert.NotNull(foreignKey);
        Assert.Equal(DeleteBehavior.Cascade, foreignKey!.DeleteBehavior);
    }
}
