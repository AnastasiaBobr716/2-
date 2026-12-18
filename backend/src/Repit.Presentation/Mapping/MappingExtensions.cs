using Repit.Domain.Entities;
using Repit.Presentation.Dtos.Exercises;
using Repit.Presentation.Dtos.Products;
using Repit.Presentation.Dtos.Users;

namespace Repit.Presentation.Mapping;

/// <summary>
/// Преобразования доменных сущностей в DTO ответов.
/// </summary>
public static class MappingExtensions
{
    /// <summary>Преобразует пользователя в DTO.</summary>
    public static UserResponseDto ToDto(this User user) => new()
    {
        Id = user.Id,
        FirstName = user.FirstName,
        LastName = user.LastName,
        Email = user.Email,
        Role = user.Role,
        CreatedAt = user.CreatedAt,
        IsActive = user.IsActive
    };

    /// <summary>Преобразует продукт в DTO.</summary>
    public static ProductResponseDto ToDto(this Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Description = product.Description,
        Price = product.Price,
        Category = product.Category,
        InStock = product.InStock,
        CreatedAt = product.CreatedAt
    };

    /// <summary>Преобразует упражнение в DTO.</summary>
    public static ExerciseResponseDto ToDto(this Exercise exercise) => new()
    {
        Id = exercise.Id,
        Name = exercise.Name,
        Description = exercise.Description,
        Sets = exercise.Sets,
        Reps = exercise.Reps,
        Weight = exercise.Weight,
        Duration = exercise.Duration,
        IsCompleted = exercise.IsCompleted,
        CompletedAt = exercise.CompletedAt
    };
}
