namespace Repit.Domain.ValueObjects;

/// <summary>
/// Денежная сумма с валютой.
/// </summary>
public sealed record Money
{
    /// <summary>Сумма.</summary>
    public decimal Amount { get; }

    /// <summary>Код валюты (ISO 4217).</summary>
    public string Currency { get; }

    private Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    /// <summary>
    /// Создаёт денежную сумму.
    /// </summary>
    /// <param name="amount">Неотрицательная сумма.</param>
    /// <param name="currency">Код валюты, по умолчанию RUB.</param>
    /// <exception cref="Exceptions.DomainValidationException">Если сумма или валюта некорректны.</exception>
    public static Money Create(decimal amount, string currency = "RUB")
    {
        if (amount < 0)
        {
            throw new Exceptions.DomainValidationException("Сумма не может быть отрицательной.");
        }

        if (string.IsNullOrWhiteSpace(currency) || currency.Trim().Length != 3)
        {
            throw new Exceptions.DomainValidationException("Некорректный код валюты.");
        }

        return new Money(amount, currency.Trim().ToUpperInvariant());
    }
}
