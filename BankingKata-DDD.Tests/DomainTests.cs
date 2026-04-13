using BankingKata_DDD.Domain.Entities;
using BankingKata_DDD.Domain.ValueObjects;
using Xunit;

namespace BankingKata_DDD.Domain.Tests;

public class BankAccountTests
{
    [Fact]
    public void Constructor_ValidParameters_CreatesAccount()
    {
        var account = new BankAccount(AccountNumber.Create("ACC001"), Money.FromDecimal(1000), Money.FromDecimal(500));

        Assert.Equal("ACC001", account.AccountNumber.Value);
        Assert.Equal(1000, account.Balance.Amount);
        Assert.Equal(500, account.OverdraftLimit.Amount);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyAccountNumber_ThrowsArgumentException(string? accountNumber)
    {
        Assert.Throws<ArgumentException>(() => AccountNumber.Create(accountNumber!));
    }

    [Fact]
    public void Constructor_NegativeOverdraftLimit_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new BankAccount(AccountNumber.Create("ACC001"), Money.Zero, Money.FromDecimal(-100)));
    }

    [Fact]
    public void Deposit_ValidAmount_IncreasesBalance()
    {
        var account = new BankAccount(AccountNumber.Create("ACC001"), Money.FromDecimal(100), Money.Zero);
        account.Deposit(Money.FromDecimal(50));

        Assert.Equal(150, account.Balance.Amount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Deposit_InvalidAmount_ThrowsArgumentException(decimal amount)
    {
        var account = new BankAccount(AccountNumber.Create("ACC001"), Money.Zero, Money.Zero);
        Assert.Throws<ArgumentException>(() => account.Deposit(Money.FromDecimal(amount)));
    }

    [Fact]
    public void Withdraw_ValidAmount_DecreasesBalance()
    {
        var account = new BankAccount(AccountNumber.Create("ACC001"), Money.FromDecimal(100), Money.Zero);
        account.Withdraw(Money.FromDecimal(30));

        Assert.Equal(70, account.Balance.Amount);
    }

    [Fact]
    public void Withdraw_WithOverdraft_AllowsWithdrawal()
    {
        var account = new BankAccount(AccountNumber.Create("ACC001"), Money.FromDecimal(100), Money.FromDecimal(200));
        account.Withdraw(Money.FromDecimal(250));

        Assert.Equal(-150, account.Balance.Amount);
    }

    [Fact]
    public void Withdraw_InsufficientFunds_ThrowsInvalidOperationException()
    {
        var account = new BankAccount(AccountNumber.Create("ACC001"), Money.FromDecimal(100), Money.Zero);
        Assert.Throws<InvalidOperationException>(() => account.Withdraw(Money.FromDecimal(150)));
    }

    [Fact]
    public void SetOverdraftLimit_ValidLimit_UpdatesOverdraft()
    {
        var account = new BankAccount(AccountNumber.Create("ACC001"), Money.Zero, Money.Zero);
        account.SetOverdraftLimit(Money.FromDecimal(500));

        Assert.Equal(500, account.OverdraftLimit.Amount);
    }

    [Fact]
    public void SetOverdraftLimit_NegativeLimit_ThrowsArgumentException()
    {
        var account = new BankAccount(AccountNumber.Create("ACC001"), Money.Zero, Money.Zero);
        Assert.Throws<ArgumentException>(() => account.SetOverdraftLimit(Money.FromDecimal(-100)));
    }
}

public class SavingsAccountTests
{
    [Fact]
    public void Constructor_ValidParameters_CreatesAccount()
    {
        var account = new SavingsAccount(AccountNumber.Create("SAV001"), Money.FromDecimal(10000), Money.FromDecimal(500));

        Assert.Equal("SAV001", account.AccountNumber.Value);
        Assert.Equal(500, account.Balance.Amount);
        Assert.Equal(10000, account.DepositCeiling.Amount);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyAccountNumber_ThrowsArgumentException(string? accountNumber)
    {
        Assert.Throws<ArgumentException>(() => new SavingsAccount(AccountNumber.Create(accountNumber!), Money.FromDecimal(1000), Money.Zero));
    }

    [Fact]
    public void Constructor_ZeroDepositCeiling_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new SavingsAccount(AccountNumber.Create("SAV001"), Money.Zero, Money.Zero));
    }

    [Fact]
    public void Constructor_InitialBalanceExceedsCeiling_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new SavingsAccount(AccountNumber.Create("SAV001"), Money.FromDecimal(1000), Money.FromDecimal(1500)));
    }

    [Fact]
    public void Deposit_ValidAmount_IncreasesBalance()
    {
        var account = new SavingsAccount(AccountNumber.Create("SAV001"), Money.FromDecimal(10000), Money.FromDecimal(100));
        account.Deposit(Money.FromDecimal(50));

        Assert.Equal(150, account.Balance.Amount);
    }

    [Fact]
    public void Deposit_ExceedsCeiling_ThrowsInvalidOperationException()
    {
        var account = new SavingsAccount(AccountNumber.Create("SAV001"), Money.FromDecimal(100), Money.FromDecimal(50));
        Assert.Throws<InvalidOperationException>(() => account.Deposit(Money.FromDecimal(60)));
    }

    [Fact]
    public void Withdraw_ValidAmount_DecreasesBalance()
    {
        var account = new SavingsAccount(AccountNumber.Create("SAV001"), Money.FromDecimal(10000), Money.FromDecimal(100));
        account.Withdraw(Money.FromDecimal(30));

        Assert.Equal(70, account.Balance.Amount);
    }

    [Fact]
    public void Withdraw_InsufficientFunds_ThrowsInvalidOperationException()
    {
        var account = new SavingsAccount(AccountNumber.Create("SAV001"), Money.FromDecimal(10000), Money.FromDecimal(50));
        Assert.Throws<InvalidOperationException>(() => account.Withdraw(Money.FromDecimal(100)));
    }
}

public class TransactionTests
{
    [Fact]
    public void Constructor_ValidParameters_CreatesTransaction()
    {
        var transaction = new Transaction(AccountNumber.Create("ACC001"), Money.FromDecimal(100), TransactionType.Deposit, Money.FromDecimal(200));

        Assert.Equal("ACC001", transaction.AccountNumber.Value);
        Assert.Equal(100, transaction.Amount.Amount);
        Assert.Equal(TransactionType.Deposit, transaction.Type);
        Assert.Equal(200, transaction.BalanceAfterTransaction.Amount);
    }

    [Fact]
    public void Constructor_InvalidAmount_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Transaction(AccountNumber.Create("ACC001"), Money.Zero, TransactionType.Deposit, Money.FromDecimal(200)));
    }
}