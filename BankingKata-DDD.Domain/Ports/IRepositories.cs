using BankingKata_DDD.Domain.Entities;
using BankingKata_DDD.Domain.ValueObjects;

namespace BankingKata_DDD.Domain.Ports;

public interface IBankAccountRepository
{
    bool Exists(AccountNumber accountNumber);
    BankAccount? GetByAccountNumber(AccountNumber accountNumber);
    IEnumerable<BankAccount> GetAll();
    void Save(BankAccount account);
    void Update(BankAccount account);
}

public interface ITransactionRepository
{
    void Save(Transaction transaction);
    IEnumerable<Transaction> GetByAccountNumberInRange(AccountNumber accountNumber, DateTime fromDate, DateTime toDate);
}

public interface ISavingsAccountRepository
{
    bool Exists(AccountNumber accountNumber);
    SavingsAccount? GetByAccountNumber(AccountNumber accountNumber);
    IEnumerable<SavingsAccount> GetAll();
    void Save(SavingsAccount account);
    void Update(SavingsAccount account);
}