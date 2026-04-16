using BankingKata_DDD.Application.DTOs;
using BankingKata_DDD.Domain.Entities;
using BankingKata_DDD.Domain.Ports;
using BankingKata_DDD.Domain.ValueObjects;

namespace BankingKata_DDD.Application.UseCases;

public class BankAccountService
{
    private readonly IBankAccountRepository _repository;
    private readonly ITransactionRepository _transactionRepository;

    public BankAccountService(IBankAccountRepository repository, ITransactionRepository transactionRepository)
    {
        _repository = repository;
        _transactionRepository = transactionRepository;
    }

    public BankAccountDto CreateAccount(CreateAccountDto dto)
    {
        var accountNumber = AccountNumber.Create(dto.AccountNumber);
        
        if (_repository.Exists(accountNumber))
            throw new InvalidOperationException($"Account {dto.AccountNumber} already exists");

        var account = new BankAccount(
            accountNumber, 
            Money.FromDecimal(dto.InitialBalance), 
            Money.FromDecimal(dto.OverdraftLimit)
        );
        
        var accountDto = ToDto(account);
        _repository.Save(account);
        return accountDto;
    }

    public BankAccountDto? GetAccount(string accountNumber)
    {
        var account = _repository.GetByAccountNumber(AccountNumber.Create(accountNumber));
        return account is null ? null : ToDto(account);
    }

    public IEnumerable<BankAccountDto> GetAllAccounts()
    {
        return _repository.GetAll().Select(ToDto);
    }

    public BankAccountDto Deposit(string accountNumber, Money amount)
    {
        var account = _repository.GetByAccountNumber(AccountNumber.Create(accountNumber))
            ?? throw new InvalidOperationException($"Account {accountNumber} not found");

        account.Deposit(amount);
        
        _repository.Update(account);
        
        RecordTransaction(accountNumber, amount, TransactionType.Deposit, account.Balance);
        
        return ToDto(account);
    }

    public BankAccountDto Withdraw(string accountNumber, Money amount)
    {
        var account = _repository.GetByAccountNumber(AccountNumber.Create(accountNumber))
            ?? throw new InvalidOperationException($"Account {accountNumber} not found");

        account.Withdraw(amount);
        
        _repository.Update(account);
        
        RecordTransaction(accountNumber, amount, TransactionType.Withdrawal, account.Balance);
        
        return ToDto(account);
    }

    public BankAccountDto SetOverdraftLimit(string accountNumber, Money limit)
    {
        var account = _repository.GetByAccountNumber(AccountNumber.Create(accountNumber))
            ?? throw new InvalidOperationException($"Account {accountNumber} not found");

        account.SetOverdraftLimit(limit);
        _repository.Update(account);
        return ToDto(account);
    }

    public StatementDto GetStatement(string accountNumber)
    {
        var account = _repository.GetByAccountNumber(AccountNumber.Create(accountNumber))
            ?? throw new InvalidOperationException($"Account {accountNumber} not found");

        var toDate = DateTime.UtcNow;
        var fromDate = toDate.AddMonths(-1);

        var transactions = _transactionRepository.GetByAccountNumberInRange(AccountNumber.Create(accountNumber), fromDate, toDate);

        return new StatementDto(
            account.AccountNumber.Value,
            "Compte Courant",
            account.Balance.Amount,
            toDate,
            transactions.Select(t => new OperationDto(t.Id, t.AccountNumber.Value, t.Amount.Amount, t.Type.ToString(), t.Date, t.BalanceAfterTransaction.Amount)).ToList()
        );
    }

    public StatementDto GetStatementInRange(string accountNumber, DateTime fromDate, DateTime toDate)
    {
        var account = _repository.GetByAccountNumber(AccountNumber.Create(accountNumber))
            ?? throw new InvalidOperationException($"Account {accountNumber} not found");

        var transactions = _transactionRepository.GetByAccountNumberInRange(AccountNumber.Create(accountNumber), fromDate, toDate);

        return new StatementDto(
            account.AccountNumber.Value,
            "Compte Courant",
            account.Balance.Amount,
            toDate,
            transactions.Select(t => new OperationDto(t.Id, t.AccountNumber.Value, t.Amount.Amount, t.Type.ToString(), t.Date, t.BalanceAfterTransaction.Amount)).ToList()
        );
    }

    private void RecordTransaction(string accountNumber, Money amount, TransactionType type, Money balanceAfter)
    {
        var transaction = new Transaction(
            AccountNumber.Create(accountNumber), 
            amount, 
            type, 
            balanceAfter
        );
        _transactionRepository.Save(transaction);
    }

    private static BankAccountDto ToDto(BankAccount account) =>
        new(account.AccountNumber.Value, account.Balance.Amount, account.OverdraftLimit.Amount);
}

public class SavingsAccountService
{
    private readonly ISavingsAccountRepository _repository;
    private readonly ITransactionRepository _transactionRepository;

    public SavingsAccountService(ISavingsAccountRepository repository, ITransactionRepository transactionRepository)
    {
        _repository = repository;
        _transactionRepository = transactionRepository;
    }

    public SavingsAccountDto CreateAccount(CreateSavingsAccountDto dto)
    {
        var accountNumber = AccountNumber.Create(dto.AccountNumber);
        
        if (_repository.Exists(accountNumber))
            throw new InvalidOperationException($"Savings account {dto.AccountNumber} already exists");

        var account = new SavingsAccount(
            accountNumber, 
            Money.FromDecimal(dto.DepositCeiling), 
            Money.FromDecimal(dto.InitialBalance)
        );
        
        _repository.Save(account);
        return ToDto(account);
    }

    public SavingsAccountDto? GetAccount(string accountNumber)
    {
        var account = _repository.GetByAccountNumber(AccountNumber.Create(accountNumber));
        return account is null ? null : ToDto(account);
    }

    public IEnumerable<SavingsAccountDto> GetAllAccounts()
    {
        return _repository.GetAll().Select(ToDto);
    }

    public SavingsAccountDto Deposit(string accountNumber, Money amount)
    {
        var account = _repository.GetByAccountNumber(AccountNumber.Create(accountNumber))
            ?? throw new InvalidOperationException($"Savings account {accountNumber} not found");

        account.Deposit(amount);
        _repository.Update(account);
        RecordTransaction(accountNumber, amount, TransactionType.Deposit, account.Balance);
        return ToDto(account);
    }

    public SavingsAccountDto Withdraw(string accountNumber, Money amount)
    {
        var account = _repository.GetByAccountNumber(AccountNumber.Create(accountNumber))
            ?? throw new InvalidOperationException($"Savings account {accountNumber} not found");

        account.Withdraw(amount);
        _repository.Update(account);
        RecordTransaction(accountNumber, amount, TransactionType.Withdrawal, account.Balance);
        return ToDto(account);
    }

    private void RecordTransaction(string accountNumber, Money amount, TransactionType type, Money balanceAfter)
    {
        var transaction = new Transaction(
            AccountNumber.Create(accountNumber), 
            amount, 
            type, 
            balanceAfter
        );
        _transactionRepository.Save(transaction);
    }

    private static SavingsAccountDto ToDto(SavingsAccount account) =>
        new(account.AccountNumber.Value, account.Balance.Amount, account.DepositCeiling.Amount);
}