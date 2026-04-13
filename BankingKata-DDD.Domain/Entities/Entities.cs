using BankingKata_DDD.Domain.ValueObjects;

namespace BankingKata_DDD.Domain.Entities;

public class BankAccount
{
    public AccountNumber AccountNumber { get; private set; }
    public Money Balance { get; private set; }
    public Money OverdraftLimit { get; private set; }

    public BankAccount(AccountNumber accountNumber, Money initialBalance, Money overdraftLimit)
    {
        if (overdraftLimit.Amount < 0)
            throw new ArgumentException("Overdraft limit cannot be negative", nameof(overdraftLimit));
        
        AccountNumber = accountNumber;
        Balance = initialBalance;
        OverdraftLimit = overdraftLimit;
    }

    public void Deposit(Money amount)
    {
        if (!amount.IsPositive())
            throw new ArgumentException("Deposit amount must be positive", nameof(amount));
        
        Balance = Balance.Add(amount);
    }

    public void Withdraw(Money amount)
    {
        if (!amount.IsPositive())
            throw new ArgumentException("Withdrawal amount must be positive", nameof(amount));
        
        var available = Balance.Add(OverdraftLimit);
        if (amount.Amount > available.Amount)
            throw new InvalidOperationException("Insufficient funds for withdrawal");
        
        Balance = Balance.Subtract(amount);
    }

    public void SetOverdraftLimit(Money limit)
    {
        if (limit.Amount < 0)
            throw new ArgumentException("Overdraft limit cannot be negative", nameof(limit));
        
        OverdraftLimit = limit;
    }
}

public enum TransactionType
{
    Deposit,
    Withdrawal
}

public class Transaction
{
    public Guid Id { get; private set; }
    public AccountNumber AccountNumber { get; private set; }
    public Money Amount { get; private set; }
    public TransactionType Type { get; private set; }
    public DateTime Date { get; private set; }
    public Money BalanceAfterTransaction { get; private set; }

    public Transaction(AccountNumber accountNumber, Money amount, TransactionType type, Money balanceAfterTransaction, DateTime? date = null)
    {
        if (!amount.IsPositive())
            throw new ArgumentException("Amount must be positive", nameof(amount));
        
        Id = Guid.NewGuid();
        AccountNumber = accountNumber;
        Amount = amount;
        Type = type;
        Date = date ?? DateTime.UtcNow;
        BalanceAfterTransaction = balanceAfterTransaction;
    }

    internal Transaction(Guid id, AccountNumber accountNumber, Money amount, TransactionType type, DateTime date, Money balanceAfterTransaction)
    {
        Id = id;
        AccountNumber = accountNumber;
        Amount = amount;
        Type = type;
        Date = date;
        BalanceAfterTransaction = balanceAfterTransaction;
    }
}

public class SavingsAccount
{
    public AccountNumber AccountNumber { get; private set; }
    public Money Balance { get; private set; }
    public Money DepositCeiling { get; private set; }

    public SavingsAccount(AccountNumber accountNumber, Money depositCeiling, Money initialBalance)
    {
        if (depositCeiling.Amount <= 0)
            throw new ArgumentException("Deposit ceiling must be positive", nameof(depositCeiling));
        if (initialBalance.Amount > depositCeiling.Amount)
            throw new ArgumentException("Initial balance cannot exceed deposit ceiling", nameof(initialBalance));
        
        AccountNumber = accountNumber;
        DepositCeiling = depositCeiling;
        Balance = initialBalance;
    }

    public void Deposit(Money amount)
    {
        if (!amount.IsPositive())
            throw new ArgumentException("Deposit amount must be positive", nameof(amount));
        
        var newBalance = Balance.Add(amount);
        if (newBalance.Amount > DepositCeiling.Amount)
            throw new InvalidOperationException($"Deposit would exceed the ceiling of {DepositCeiling.Amount}");
        
        Balance = newBalance;
    }

    public void Withdraw(Money amount)
    {
        if (!amount.IsPositive())
            throw new ArgumentException("Withdrawal amount must be positive", nameof(amount));
        
        if (amount.Amount > Balance.Amount)
            throw new InvalidOperationException("Insufficient funds for withdrawal");
        
        Balance = Balance.Subtract(amount);
    }
}