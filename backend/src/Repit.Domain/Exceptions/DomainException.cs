namespace Repit.Domain.Exceptions;

/// <summary>
/// Базовое исключение доменного слоя с машиночитаемым кодом.
/// </summary>
public class DomainException : Exception
{
    /// <summary>Код ошибки (например, NOT_FOUND, VALIDATION_ERROR).</summary>
    public string Code { get; }

    /// <summary>
    /// Создаёт доменное исключение.
    /// </summary>
    /// <param name="code">Код ошибки.</param>
    /// <param name="message">Сообщение для клиента.</param>
    public DomainException(string code, string message) : base(message)
    {
        Code = code;
    }
}

/// <summary>
/// Исключение «сущность не найдена».
/// </summary>
public class NotFoundException : DomainException
{
    /// <summary>
    /// Создаёт исключение с кодом NOT_FOUND.
    /// </summary>
    /// <param name="message">Сообщение для клиента.</param>
    public NotFoundException(string message) : base("NOT_FOUND", message)
    {
    }
}

/// <summary>
/// Исключение нарушения бизнес-правил/валидации.
/// </summary>
public class DomainValidationException : DomainException
{
    /// <summary>
    /// Создаёт исключение с кодом VALIDATION_ERROR.
    /// </summary>
    /// <param name="message">Сообщение для клиента.</param>
    public DomainValidationException(string message) : base("VALIDATION_ERROR", message)
    {
    }
}
