using Microsoft.Extensions.Options;
using Npgsql;
using Repit.Domain.Common;
using Repit.Domain.Entities;
using Repit.Domain.Interfaces;
using Repit.Infrastructure.Configuration;

namespace Repit.Infrastructure.Repositories.Postgres;

/// <summary>
/// Raw SQL реализация репозитория упражнений через ADO.NET (Npgsql).
/// Все параметры передаются через NpgsqlParameter — защита от SQL-инъекций.
/// </summary>
public class NpgsqlExerciseRepository : IExerciseRepository
{
    // Аутентификация в приложении пока не реализована, поэтому упражнения,
    // созданные без явного владельца (UserId = 0), привязываются к демо-пользователю id = 1.
    private const int DefaultUserId = 1;

    private readonly NpgsqlDataSource _dataSource;
    private readonly AppSettingsOptions _options;

    /// <summary>
    /// Создаёт репозиторий упражнений.
    /// </summary>
    /// <param name="dataSource">Пул соединений Npgsql.</param>
    /// <param name="options">Настройки пагинации.</param>
    public NpgsqlExerciseRepository(NpgsqlDataSource dataSource, IOptions<AppSettingsOptions> options)
    {
        _dataSource = dataSource;
        _options = options.Value;
    }

    /// <inheritdoc />
    public async Task<PaginatedResponse<Exercise>> GetAsync(int page, int pageSize, string? search, CancellationToken ct)
    {
        var safePage = page < 1 ? 1 : page;
        var safeSize = Math.Clamp(pageSize < 1 ? _options.DefaultPageSize : pageSize, 1, _options.MaxPageSize);
        var offset = (safePage - 1) * safeSize;
        var hasSearch = !string.IsNullOrWhiteSpace(search);
        var term = hasSearch ? "%" + search!.Trim().ToLowerInvariant() + "%" : "";

        // COUNT
        var countSql = hasSearch
            ? "SELECT COUNT(*) FROM exercises WHERE LOWER(name) LIKE @term OR LOWER(description) LIKE @term"
            : "SELECT COUNT(*) FROM exercises";

        // DATA
        var dataSql = hasSearch
            ? "SELECT id, user_id, name, description, sets, reps, weight, duration, is_completed, completed_at " +
              "FROM exercises WHERE LOWER(name) LIKE @term OR LOWER(description) LIKE @term " +
              "ORDER BY id LIMIT @limit OFFSET @offset"
            : "SELECT id, user_id, name, description, sets, reps, weight, duration, is_completed, completed_at " +
              "FROM exercises ORDER BY id LIMIT @limit OFFSET @offset";

        await using var conn = await _dataSource.OpenConnectionAsync(ct);

        await using var countCmd = conn.CreateCommand();
        countCmd.CommandText = countSql;
        if (hasSearch) countCmd.Parameters.AddWithValue("term", term);
        var total = Convert.ToInt32(await countCmd.ExecuteScalarAsync(ct));

        await using var dataCmd = conn.CreateCommand();
        dataCmd.CommandText = dataSql;
        if (hasSearch) dataCmd.Parameters.AddWithValue("term", term);
        dataCmd.Parameters.AddWithValue("limit", safeSize);
        dataCmd.Parameters.AddWithValue("offset", offset);

        var items = new List<Exercise>();
        await using var reader = await dataCmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            items.Add(Map(reader));
        }

        return new PaginatedResponse<Exercise>
        {
            Items = items,
            TotalCount = total,
            Page = safePage,
            PageSize = safeSize
        };
    }

    /// <inheritdoc />
    public async Task<Exercise?> GetByIdAsync(int id, CancellationToken ct)
    {
        const string sql =
            "SELECT id, user_id, name, description, sets, reps, weight, duration, is_completed, completed_at " +
            "FROM exercises WHERE id = @id";

        await using var conn = await _dataSource.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.Parameters.AddWithValue("id", id);

        await using var reader = await cmd.ExecuteReaderAsync(ct);
        return await reader.ReadAsync(ct) ? Map(reader) : null;
    }

    /// <inheritdoc />
    public async Task<Exercise> CreateAsync(Exercise exercise, CancellationToken ct)
    {
        const string sql =
            "INSERT INTO exercises (user_id, name, description, sets, reps, weight, duration, is_completed, completed_at) " +
            "VALUES (@userId, @name, @desc, @sets, @reps, @weight, @duration, @isCompleted, @completedAt) " +
            "RETURNING id";

        await using var conn = await _dataSource.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        exercise.UserId = NormalizeUserId(exercise.UserId);
        AddExerciseParams(cmd, exercise);

        var newId = Convert.ToInt32(await cmd.ExecuteScalarAsync(ct));
        exercise.Id = newId;
        return exercise;
    }

    /// <inheritdoc />
    public async Task<Exercise?> UpdateAsync(Exercise exercise, CancellationToken ct)
    {
        const string sql =
            "UPDATE exercises SET user_id = @userId, name = @name, description = @desc, " +
            "sets = @sets, reps = @reps, weight = @weight, duration = @duration, " +
            "is_completed = @isCompleted, completed_at = @completedAt " +
            "WHERE id = @id";

        await using var conn = await _dataSource.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        exercise.UserId = NormalizeUserId(exercise.UserId);
        AddExerciseParams(cmd, exercise);
        cmd.Parameters.AddWithValue("id", exercise.Id);

        var affected = await cmd.ExecuteNonQueryAsync(ct);
        return affected == 0 ? null : exercise;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        const string sql = "DELETE FROM exercises WHERE id = @id";

        await using var conn = await _dataSource.OpenConnectionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.Parameters.AddWithValue("id", id);

        return await cmd.ExecuteNonQueryAsync(ct) > 0;
    }

    private static int NormalizeUserId(int userId) => userId > 0 ? userId : DefaultUserId;

    private static void AddExerciseParams(NpgsqlCommand cmd, Exercise e)
    {
        cmd.Parameters.AddWithValue("userId", NormalizeUserId(e.UserId));
        cmd.Parameters.AddWithValue("name", e.Name);
        cmd.Parameters.AddWithValue("desc", e.Description);
        cmd.Parameters.AddWithValue("sets", e.Sets);
        cmd.Parameters.AddWithValue("reps", e.Reps);
        cmd.Parameters.AddWithValue("weight", (object?)e.Weight ?? DBNull.Value);
        cmd.Parameters.AddWithValue("duration", (object?)e.Duration ?? DBNull.Value);
        cmd.Parameters.AddWithValue("isCompleted", e.IsCompleted);
        cmd.Parameters.AddWithValue("completedAt", (object?)e.CompletedAt ?? DBNull.Value);
    }

    private static Exercise Map(NpgsqlDataReader r)
    {
        return new Exercise
        {
            Id = r.GetInt32(r.GetOrdinal("id")),
            UserId = r.GetInt32(r.GetOrdinal("user_id")),
            Name = r.GetString(r.GetOrdinal("name")),
            Description = r.GetString(r.GetOrdinal("description")),
            Sets = r.GetInt32(r.GetOrdinal("sets")),
            Reps = r.GetInt32(r.GetOrdinal("reps")),
            Weight = r.IsDBNull(r.GetOrdinal("weight")) ? null : r.GetInt32(r.GetOrdinal("weight")),
            Duration = r.IsDBNull(r.GetOrdinal("duration")) ? null : r.GetInt32(r.GetOrdinal("duration")),
            IsCompleted = r.GetBoolean(r.GetOrdinal("is_completed")),
            CompletedAt = r.IsDBNull(r.GetOrdinal("completed_at")) ? null : r.GetDateTime(r.GetOrdinal("completed_at"))
        };
    }
}
