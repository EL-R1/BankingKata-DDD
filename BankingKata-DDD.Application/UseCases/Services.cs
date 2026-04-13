using BankingKata_DDD.Application.DTOs;
using BankingKata_DDD.Domain.Entities;
using BankingKata_DDD.Domain.Ports;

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
        if (_repository.Exists(dto.AccountNumber))
            throw new InvalidOperationException($"Account {dto.AccountNumber} already exists");

        var account = new BankAccount(dto.AccountNumber, dto.InitialBalance, dto.OverdraftLimit);
        var accountDto = ToDto(account);
        _repository.Save(account);
        return accountDto;
    }

    public BankAccountDto? GetAccount(string accountNumber)
    {
        var account = _repository.GetByAccountNumber(accountNumber);
        return account is null ? null : ToDto(account);
    }

    public IEnumerable<BankAccountDto> GetAllAccounts()
    {
        return _repository.GetAll().Select(ToDto);
    }

    public BankAccountDto Deposit(string accountNumber, decimal amount)
    {
        var account = _repository.GetByAccountNumber(accountNumber)
            ?? throw new InvalidOperationException($"Account {accountNumber} not found");

        account.Deposit(amount);
        
        _repository.Update(account);
        
        RecordTransaction(accountNumber, amount, TransactionType.Deposit, account.Balance);
        
        return ToDto(account);
    }

    public BankAccountDto Withdraw(string accountNumber, decimal amount)
    {
        var account = _repository.GetByAccountNumber(accountNumber)
            ?? throw new InvalidOperationException($"Account {accountNumber} not found");

        account.Withdraw(amount);
        
        _repository.Update(account);
        
        RecordTransaction(accountNumber, amount, TransactionType.Withdrawal, account.Balance);
        
        return ToDto(account);
    }

    public BankAccountDto SetOverdraftLimit(string accountNumber, decimal limit)
    {
        var account = _repository.GetByAccountNumber(accountNumber)
            ?? throw new InvalidOperationException($"Account {accountNumber} not found");

        account.SetOverdraftLimit(limit);
        _repository.Update(account);
        return ToDto(account);
    }

    public StatementDto GetStatement(string accountNumber)
    {
        var account = _repository.GetByAccountNumber(accountNumber)
            ?? throw new InvalidOperationException($"Account {accountNumber} not found");

        var toDate = DateTime.UtcNow;
        var fromDate = toDate.AddMonths(-1);

        var transactions = _transactionRepository.GetByAccountNumberInRange(accountNumber, fromDate, toDate);

        return new StatementDto(
            account.AccountNumber,
            "Compte Courant",
            account.Balance,
            toDate,
            transactions.Select(t => new OperationDto(t.Id, t.AccountNumber, t.Amount, t.Type.ToString(), t.Date, t.BalanceAfterTransaction)).ToList()
        );
    }

    public StatementDto GetStatementInRange(string accountNumber, DateTime fromDate, DateTime toDate)
    {
        var account = _repository.GetByAccountNumber(accountNumber)
            ?? throw new InvalidOperationException($"Account {accountNumber} not found");

        var transactions = _transactionRepository.GetByAccountNumberInRange(accountNumber, fromDate, toDate);

        return new StatementDto(
            account.AccountNumber,
            "Compte Courant",
            account.Balance,
            toDate,
            transactions.Select(t => new OperationDto(t.Id, t.AccountNumber, t.Amount, t.Type.ToString(), t.Date, t.BalanceAfterTransaction)).ToList()
        );
    }

    private void RecordTransaction(string accountNumber, decimal amount, TransactionType type, decimal balanceAfter)
    {
        var transaction = new Transaction(accountNumber, amount, type, balanceAfter);
        _transactionRepository.Save(transaction);
    }

    private static BankAccountDto ToDto(BankAccount account) =>
        new(account.AccountNumber, account.Balance, account.OverdraftLimit);
}

public class SavingsAccountService
{
    private readonly ISavingsAccountRepository _repository;

    public SavingsAccountService(ISavingsAccountRepository repository)
    {
        _repository = repository;
    }

    public SavingsAccountDto CreateAccount(CreateSavingsAccountDto dto)
    {
        if (_repository.Exists(dto.AccountNumber))
            throw new InvalidOperationException($"Savings account {dto.AccountNumber} already exists");

        var account = new SavingsAccount(dto.AccountNumber, dto.DepositCeiling, dto.InitialBalance);
        _repository.Save(account);
        return ToDto(account);
    }

    public SavingsAccountDto? GetAccount(string accountNumber)
    {
        var account = _repository.GetByAccountNumber(accountNumber);
        return account is null ? null : ToDto(account);
    }

    public IEnumerable<SavingsAccountDto> GetAllAccounts()
    {
        return _repository.GetAll().Select(ToDto);
    }

    public SavingsAccountDto Deposit(string accountNumber, decimal amount)
    {
        var account = _repository.GetByAccountNumber(accountNumber)
            ?? throw new InvalidOperationException($"Savings account {accountNumber} not found");

        account.Deposit(amount);
        _repository.Update(account);
        return ToDto(account);
    }

    public SavingsAccountDto Withdraw(string accountNumber, decimal amount)
    {
        var account = _repository.GetByAccountNumber(accountNumber)
            ?? throw new InvalidOperationException($"Savings account {accountNumber} not found");

        account.Withdraw(amount);
        _repository.Update(account);
        return ToDto(account);
    }

    private static SavingsAccountDto ToDto(SavingsAccount account) =>
        new(account.AccountNumber, account.Balance, account.DepositCeiling);
}