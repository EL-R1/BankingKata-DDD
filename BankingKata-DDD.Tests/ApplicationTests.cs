using BankingKata_DDD.Application.DTOs;
using BankingKata_DDD.Application.UseCases;
using BankingKata_DDD.Domain.Entities;
using BankingKata_DDD.Domain.Ports;
using BankingKata_DDD.Domain.ValueObjects;
using Moq;
using Xunit;

namespace BankingKata_DDD.Application.Tests;

public class BankAccountServiceTests
{
    private readonly Mock<IBankAccountRepository> _bankAccountRepoMock;
    private readonly Mock<ITransactionRepository> _transactionRepoMock;
    private readonly BankAccountService _service;

    public BankAccountServiceTests()
    {
        _bankAccountRepoMock = new Mock<IBankAccountRepository>();
        _transactionRepoMock = new Mock<ITransactionRepository>();
        _service = new BankAccountService(_bankAccountRepoMock.Object, _transactionRepoMock.Object);
    }

    [Fact]
    public void CreateAccount_ValidDto_ReturnsAccount()
    {
        var dto = new CreateAccountDto("ACC001", 1000, 500);

        var result = _service.CreateAccount(dto);

        Assert.Equal("ACC001", result.AccountNumber);
        Assert.Equal(1000, result.Balance);
        Assert.Equal(500, result.OverdraftLimit);
        _bankAccountRepoMock.Verify(r => r.Save(It.IsAny<BankAccount>()), Times.Once);
    }

    [Fact]
    public void CreateAccount_DuplicateAccount_ThrowsException()
    {
        _bankAccountRepoMock.Setup(r => r.Exists(AccountNumber.Create("ACC001"))).Returns(true);
        var dto = new CreateAccountDto("ACC001");

        Assert.Throws<InvalidOperationException>(() => _service.CreateAccount(dto));
    }

    [Fact]
    public void GetAccount_ExistingAccount_ReturnsAccount()
    {
        var account = new BankAccount(AccountNumber.Create("ACC001"), Money.FromDecimal(1000), Money.Zero);
        _bankAccountRepoMock.Setup(r => r.GetByAccountNumber(AccountNumber.Create("ACC001"))).Returns(account);

        var result = _service.GetAccount("ACC001");

        Assert.NotNull(result);
        Assert.Equal("ACC001", result.AccountNumber);
    }

    [Fact]
    public void GetAccount_NonExistingAccount_ReturnsNull()
    {
        _bankAccountRepoMock.Setup(r => r.GetByAccountNumber(AccountNumber.Create("ACC001"))).Returns((BankAccount?)null);

        var result = _service.GetAccount("ACC001");

        Assert.Null(result);
    }

    [Fact]
    public void Deposit_ValidAmount_UpdatesBalance()
    {
        var account = new BankAccount(AccountNumber.Create("ACC001"), Money.FromDecimal(100), Money.Zero);
        _bankAccountRepoMock.Setup(r => r.GetByAccountNumber(AccountNumber.Create("ACC001"))).Returns(account);

        var result = _service.Deposit("ACC001", Money.FromDecimal(50));

        Assert.Equal(150, result.Balance);
        _bankAccountRepoMock.Verify(r => r.Update(It.IsAny<BankAccount>()), Times.Once);
        _transactionRepoMock.Verify(r => r.Save(It.IsAny<Transaction>()), Times.Once);
    }

    [Fact]
    public void Deposit_NonExistingAccount_ThrowsException()
    {
        _bankAccountRepoMock.Setup(r => r.GetByAccountNumber(AccountNumber.Create("ACC001"))).Returns((BankAccount?)null);

        Assert.Throws<InvalidOperationException>(() => _service.Deposit("ACC001", Money.FromDecimal(50)));
    }

    [Fact]
    public void Withdraw_ValidAmount_UpdatesBalance()
    {
        var account = new BankAccount(AccountNumber.Create("ACC001"), Money.FromDecimal(100), Money.Zero);
        _bankAccountRepoMock.Setup(r => r.GetByAccountNumber(AccountNumber.Create("ACC001"))).Returns(account);

        var result = _service.Withdraw("ACC001", Money.FromDecimal(30));

        Assert.Equal(70, result.Balance);
    }

    [Fact]
    public void Withdraw_InsufficientFunds_ThrowsException()
    {
        var account = new BankAccount(AccountNumber.Create("ACC001"), Money.FromDecimal(100), Money.Zero);
        _bankAccountRepoMock.Setup(r => r.GetByAccountNumber(AccountNumber.Create("ACC001"))).Returns(account);

        Assert.Throws<InvalidOperationException>(() => _service.Withdraw("ACC001", Money.FromDecimal(150)));
    }

    [Fact]
    public void SetOverdraftLimit_ValidLimit_UpdatesOverdraft()
    {
        var account = new BankAccount(AccountNumber.Create("ACC001"), Money.FromDecimal(100), Money.Zero);
        _bankAccountRepoMock.Setup(r => r.GetByAccountNumber(AccountNumber.Create("ACC001"))).Returns(account);

        var result = _service.SetOverdraftLimit("ACC001", Money.FromDecimal(500));

        Assert.Equal(500, result.OverdraftLimit);
    }

    [Fact]
    public void GetStatement_ExistingAccount_ReturnsStatement()
    {
        var account = new BankAccount(AccountNumber.Create("ACC001"), Money.FromDecimal(150), Money.Zero);
        _bankAccountRepoMock.Setup(r => r.GetByAccountNumber(AccountNumber.Create("ACC001"))).Returns(account);
        _transactionRepoMock.Setup(r => r.GetByAccountNumberInRange(AccountNumber.Create("ACC001"), It.IsAny<DateTime>(), It.IsAny<DateTime>()))
            .Returns(new List<Transaction>());

        var result = _service.GetStatement("ACC001");

        Assert.Equal("ACC001", result.AccountNumber);
        Assert.Equal(150, result.Balance);
        Assert.Equal("Compte Courant", result.AccountType);
    }

    [Fact]
    public void GetStatementInRange_ValidDates_ReturnsStatement()
    {
        var account = new BankAccount(AccountNumber.Create("ACC001"), Money.FromDecimal(150), Money.Zero);
        _bankAccountRepoMock.Setup(r => r.GetByAccountNumber(AccountNumber.Create("ACC001"))).Returns(account);
        _transactionRepoMock.Setup(r => r.GetByAccountNumberInRange(AccountNumber.Create("ACC001"), It.IsAny<DateTime>(), It.IsAny<DateTime>()))
            .Returns(new List<Transaction>());

        var result = _service.GetStatementInRange("ACC001", DateTime.UtcNow.AddMonths(-2), DateTime.UtcNow);

        Assert.Equal("ACC001", result.AccountNumber);
    }
}

public class SavingsAccountServiceTests
{
    private readonly Mock<ISavingsAccountRepository> _savingsRepoMock;
    private readonly Mock<ITransactionRepository> _transactionRepoMock;
    private readonly SavingsAccountService _service;

    public SavingsAccountServiceTests()
    {
        _savingsRepoMock = new Mock<ISavingsAccountRepository>();
        _transactionRepoMock = new Mock<ITransactionRepository>();
        _service = new SavingsAccountService(_savingsRepoMock.Object, _transactionRepoMock.Object);
    }

    [Fact]
    public void CreateAccount_ValidDto_ReturnsAccount()
    {
        var dto = new CreateSavingsAccountDto("SAV001", 10000, 500);

        var result = _service.CreateAccount(dto);

        Assert.Equal("SAV001", result.AccountNumber);
        Assert.Equal(500, result.Balance);
        Assert.Equal(10000, result.DepositCeiling);
    }

    [Fact]
    public void CreateAccount_DuplicateAccount_ThrowsException()
    {
        _savingsRepoMock.Setup(r => r.Exists(AccountNumber.Create("SAV001"))).Returns(true);
        var dto = new CreateSavingsAccountDto("SAV001", 10000);

        Assert.Throws<InvalidOperationException>(() => _service.CreateAccount(dto));
    }

    [Fact]
    public void Deposit_ValidAmount_UpdatesBalance()
    {
        var account = new SavingsAccount(AccountNumber.Create("SAV001"), Money.FromDecimal(10000), Money.FromDecimal(100));
        _savingsRepoMock.Setup(r => r.GetByAccountNumber(AccountNumber.Create("SAV001"))).Returns(account);

        var result = _service.Deposit("SAV001", Money.FromDecimal(50));

        Assert.Equal(150, result.Balance);
        _savingsRepoMock.Verify(r => r.Update(It.IsAny<SavingsAccount>()), Times.Once);
        _transactionRepoMock.Verify(r => r.Save(It.IsAny<Transaction>()), Times.Once);
    }

    [Fact]
    public void Deposit_ExceedsCeiling_ThrowsException()
    {
        var account = new SavingsAccount(AccountNumber.Create("SAV001"), Money.FromDecimal(100), Money.FromDecimal(50));
        _savingsRepoMock.Setup(r => r.GetByAccountNumber(AccountNumber.Create("SAV001"))).Returns(account);

        Assert.Throws<InvalidOperationException>(() => _service.Deposit("SAV001", Money.FromDecimal(60)));
    }

    [Fact]
    public void Withdraw_ValidAmount_UpdatesBalance()
    {
        var account = new SavingsAccount(AccountNumber.Create("SAV001"), Money.FromDecimal(10000), Money.FromDecimal(100));
        _savingsRepoMock.Setup(r => r.GetByAccountNumber(AccountNumber.Create("SAV001"))).Returns(account);

        var result = _service.Withdraw("SAV001", Money.FromDecimal(30));

        Assert.Equal(70, result.Balance);
        _savingsRepoMock.Verify(r => r.Update(It.IsAny<SavingsAccount>()), Times.Once);
        _transactionRepoMock.Verify(r => r.Save(It.IsAny<Transaction>()), Times.Once);
    }

    [Fact]
    public void Withdraw_InsufficientFunds_ThrowsException()
    {
        var account = new SavingsAccount(AccountNumber.Create("SAV001"), Money.FromDecimal(10000), Money.FromDecimal(50));
        _savingsRepoMock.Setup(r => r.GetByAccountNumber(AccountNumber.Create("SAV001"))).Returns(account);

        Assert.Throws<InvalidOperationException>(() => _service.Withdraw("SAV001", Money.FromDecimal(100)));
    }
}