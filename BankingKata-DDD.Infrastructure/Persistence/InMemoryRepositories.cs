using BankingKata_DDD.Domain.Entities;
using BankingKata_DDD.Domain.Ports;
using BankingKata_DDD.Domain.ValueObjects;

namespace BankingKata_DDD.Infrastructure.Persistence;

public class InMemoryBankAccountRepository : IBankAccountRepository
{
    private readonly Dictionary<string, BankAccount> _accounts = new();

    public bool Exists(AccountNumber accountNumber) => _accounts.ContainsKey(accountNumber.Value);

    public BankAccount? GetByAccountNumber(AccountNumber accountNumber)
    {
        _accounts.TryGetValue(accountNumber.Value, out var account);
        return account;
    }

    public IEnumerable<BankAccount> GetAll() => _accounts.Values;

    public void Save(BankAccount account)
    {
        _accounts[account.AccountNumber.Value] = account;
    }

    public void Update(BankAccount account)
    {
        _accounts[account.AccountNumber.Value] = account;
    }
}

public class InMemoryTransactionRepository : ITransactionRepository
{
    private readonly List<Transaction> _transactions = new();

    public void Save(Transaction transaction)
    {
        _transactions.Add(transaction);
    }

    public IEnumerable<Transaction> GetByAccountNumberInRange(AccountNumber accountNumber, DateTime fromDate, DateTime toDate)
    {
        return _transactions
            .Where(t => t.AccountNumber.Value == accountNumber.Value && t.Date >= fromDate && t.Date <= toDate)
            .OrderByDescending(t => t.Date);
    }
}

public class InMemorySavingsAccountRepository : ISavingsAccountRepository
{
    private readonly Dictionary<string, SavingsAccount> _accounts = new();

    public bool Exists(AccountNumber accountNumber) => _accounts.ContainsKey(accountNumber.Value);

    public SavingsAccount? GetByAccountNumber(AccountNumber accountNumber)
    {
        _accounts.TryGetValue(accountNumber.Value, out var account);
        return account;
    }

    public IEnumerable<SavingsAccount> GetAll() => _accounts.Values;

    public void Save(SavingsAccount account)
    {
        _accounts[account.AccountNumber.Value] = account;
    }

    public void Update(SavingsAccount account)
    {
        _accounts[account.AccountNumber.Value] = account;
    }
}