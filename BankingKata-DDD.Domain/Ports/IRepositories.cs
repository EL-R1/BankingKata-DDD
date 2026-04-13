namespace BankingKata_DDD.Domain.Ports;

public interface IBankAccountRepository
{
    bool Exists(string accountNumber);
    Entities.BankAccount? GetByAccountNumber(string accountNumber);
    IEnumerable<Entities.BankAccount> GetAll();
    void Save(Entities.BankAccount account);
    void Update(Entities.BankAccount account);
}

public interface ITransactionRepository
{
    void Save(Entities.Transaction transaction);
    IEnumerable<Entities.Transaction> GetByAccountNumberInRange(string accountNumber, DateTime fromDate, DateTime toDate);
}

public interface ISavingsAccountRepository
{
    bool Exists(string accountNumber);
    Entities.SavingsAccount? GetByAccountNumber(string accountNumber);
    IEnumerable<Entities.SavingsAccount> GetAll();
    void Save(Entities.SavingsAccount account);
    void Update(Entities.SavingsAccount account);
}