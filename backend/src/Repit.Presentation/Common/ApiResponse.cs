namespace Repit.Presentation.Common;

/// <summary>
/// Универсальная обёртка ответа API. Контракт совпадает с фронтендом.
/// </summary>
/// <typeparam name="T">Тип полезной нагрузки.</typeparam>
public class ApiResponse<T>
{
    /// <summary>Данные ответа (null при ошибке).</summary>
    public T? Data { get; set; }

    /// <summary>Признак успеха.</summary>
    public bool Success { get; set; }

    /// <summary>Человекочитаемое сообщение.</summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>Метка времени формирования ответа (UTC).</summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Создаёт успешный ответ.
    /// </summary>
    /// <param name="data">Данные.</param>
    /// <param name="message">Сообщение.</param>
    public static ApiResponse<T> Ok(T data, string message) => new()
    {
        Data = data,
        Success = true,
        Message = message,
        Timestamp = DateTime.UtcNow
    };

    /// <summary>
    /// Создаёт ответ с ошибкой.
    /// </summary>
    /// <param name="message">Сообщение об ошибке.</param>
    public static ApiResponse<T> Fail(string message) => new()
    {
        Data = default,
        Success = false,
        Message = message,
        Timestamp = DateTime.UtcNow
    };
}
