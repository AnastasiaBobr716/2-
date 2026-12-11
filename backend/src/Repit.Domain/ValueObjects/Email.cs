namespace Repit.Domain.ValueObjects;

/// <summary>
/// Email-адрес, гарантирующий корректный формат после создания.
/// </summary>
public sealed record Email
{
    private static readonly System.Text.RegularExpressions.Regex Pattern = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        System.Text.RegularExpressions.RegexOptions.Compiled |
        System.Text.RegularExpressions.RegexOptions.IgnoreCase);

    /// <summary>Нормализованное значение email.</summary>
    public string Value { get; }

    private Email(string value) => Value = value;

    /// <summary>
    /// Создаёт value object, проверяя формат адреса.
    /// </summary>
    /// <param name="value">Исходная строка email.</param>
    /// <exception cref="Exceptions.DomainValidationException">Если формат некорректен.</exception>
    public static Email Create(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new Exceptions.DomainValidationException("Email не может быть пустым.");
        }

        var normalized = value.Trim().ToLowerInvariant();

        if (normalized.Length > 254 || !Pattern.IsMatch(normalized))
        {
            throw new Exceptions.DomainValidationException($"Некорректный email: {value}.");
        }

        return new Email(normalized);
    }

    /// <summary>Возвращает нормализованную строку email.</summary>
    public override string ToString() => Value;
}
