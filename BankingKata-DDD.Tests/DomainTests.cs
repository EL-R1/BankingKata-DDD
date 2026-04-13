using BankingKata_DDD.Domain.Entities;
using Xunit;

namespace BankingKata_DDD.Domain.Tests;

public class BankAccountTests
{
    [Fact]
    public void Constructor_ValidParameters_CreatesAccount()
    {
        var account = new BankAccount("ACC001", 1000, 500);

        Assert.Equal("ACC001", account.AccountNumber);
        Assert.Equal(1000, account.Balance);
        Assert.Equal(500, account.OverdraftLimit);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyAccountNumber_ThrowsArgumentException(string? accountNumber)
    {
        Assert.Throws<ArgumentException>(() => new BankAccount(accountNumber!));
    }

    [Fact]
    public void Constructor_NegativeOverdraftLimit_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new BankAccount("ACC001", 0, -100));
    }

    [Fact]
    public void Deposit_ValidAmount_IncreasesBalance()
    {
        var account = new BankAccount("ACC001", 100);
        account.Deposit(50);

        Assert.Equal(150, account.Balance);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Deposit_InvalidAmount_ThrowsArgumentException(decimal amount)
    {
        var account = new BankAccount("ACC001");
        Assert.Throws<ArgumentException>(() => account.Deposit(amount));
    }

    [Fact]
    public void Withdraw_ValidAmount_DecreasesBalance()
    {
        var account = new BankAccount("ACC001", 100);
        account.Withdraw(30);

        Assert.Equal(70, account.Balance);
    }

    [Fact]
    public void Withdraw_WithOverdraft_AllowsWithdrawal()
    {
        var account = new BankAccount("ACC001", 100, 200);
        account.Withdraw(250);

        Assert.Equal(-150, account.Balance);
    }

    [Fact]
    public void Withdraw_InsufficientFunds_ThrowsInvalidOperationException()
    {
        var account = new BankAccount("ACC001", 100, 0);
        Assert.Throws<InvalidOperationException>(() => account.Withdraw(150));
    }

    [Fact]
    public void SetOverdraftLimit_ValidLimit_UpdatesOverdraft()
    {
        var account = new BankAccount("ACC001");
        account.SetOverdraftLimit(500);

        Assert.Equal(500, account.OverdraftLimit);
    }

    [Fact]
    public void SetOverdraftLimit_NegativeLimit_ThrowsArgumentException()
    {
        var account = new BankAccount("ACC001");
        Assert.Throws<ArgumentException>(() => account.SetOverdraftLimit(-100));
    }
}

public class SavingsAccountTests
{
    [Fact]
    public void Constructor_ValidParameters_CreatesAccount()
    {
        var account = new SavingsAccount("SAV001", 10000, 500);

        Assert.Equal("SAV001", account.AccountNumber);
        Assert.Equal(500, account.Balance);
        Assert.Equal(10000, account.DepositCeiling);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyAccountNumber_ThrowsArgumentException(string? accountNumber)
    {
        Assert.Throws<ArgumentException>(() => new SavingsAccount(accountNumber!, 1000));
    }

    [Fact]
    public void Constructor_ZeroDepositCeiling_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new SavingsAccount("SAV001", 0));
    }

    [Fact]
    public void Constructor_InitialBalanceExceedsCeiling_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new SavingsAccount("SAV001", 1000, 1500));
    }

    [Fact]
    public void Deposit_ValidAmount_IncreasesBalance()
    {
        var account = new SavingsAccount("SAV001", 10000, 100);
        account.Deposit(50);

        Assert.Equal(150, account.Balance);
    }

    [Fact]
    public void Deposit_ExceedsCeiling_ThrowsInvalidOperationException()
    {
        var account = new SavingsAccount("SAV001", 100, 50);
        Assert.Throws<InvalidOperationException>(() => account.Deposit(60));
    }

    [Fact]
    public void Withdraw_ValidAmount_DecreasesBalance()
    {
        var account = new SavingsAccount("SAV001", 10000, 100);
        account.Withdraw(30);

        Assert.Equal(70, account.Balance);
    }

    [Fact]
    public void Withdraw_InsufficientFunds_ThrowsInvalidOperationException()
    {
        var account = new SavingsAccount("SAV001", 10000, 50);
        Assert.Throws<InvalidOperationException>(() => account.Withdraw(100));
    }
}

public class TransactionTests
{
    [Fact]
    public void Constructor_ValidParameters_CreatesTransaction()
    {
        var transaction = new Transaction("ACC001", 100, TransactionType.Deposit, 200);

        Assert.Equal("ACC001", transaction.AccountNumber);
        Assert.Equal(100, transaction.Amount);
        Assert.Equal(TransactionType.Deposit, transaction.Type);
        Assert.Equal(200, transaction.BalanceAfterTransaction);
    }

    [Fact]
    public void Constructor_EmptyAccountNumber_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Transaction("", 100, TransactionType.Deposit, 200));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Constructor_InvalidAmount_ThrowsArgumentException(decimal amount)
    {
        Assert.Throws<ArgumentException>(() => new Transaction("ACC001", amount, TransactionType.Deposit, 200));
    }
}