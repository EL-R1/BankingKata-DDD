namespace BankingKata_DDD.Domain.ValueObjects;

public record Money
{
    public decimal Amount { get; }

    public Money(decimal amount)
    {
        Amount = amount;
    }

    public static Money Zero => new(0);
    
    public static Money FromDecimal(decimal amount) => new(amount);
    
    public static Money Positive(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentException("Positive money amount cannot be negative", nameof(amount));
        return new Money(amount);
    }
    
    public Money Add(Money other) => new(Amount + other.Amount);
    public Money Subtract(Money other) => new(Amount - other.Amount);
    
    public bool IsPositive() => Amount > 0;
    public bool IsZero() => Amount == 0;
}

public record AccountNumber(string Value)
{
    public static AccountNumber Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Account number cannot be empty", nameof(value));
        return new AccountNumber(value);
    }
}