using BankingKata_DDD.Domain.Entities;
using BankingKata_DDD.Domain.ValueObjects;

namespace BankingKata_DDD.Domain.Services;

public class AccountCreationService
{
    public BankAccount CreateBankAccount(AccountNumber accountNumber, Money initialBalance, Money overdraftLimit)
    {
        return new BankAccount(accountNumber, initialBalance, overdraftLimit);
    }

    public SavingsAccount CreateSavingsAccount(AccountNumber accountNumber, Money depositCeiling, Money initialBalance)
    {
        if (initialBalance.Amount > depositCeiling.Amount)
            throw new ArgumentException("Initial balance cannot exceed deposit ceiling");
        
        return new SavingsAccount(accountNumber, depositCeiling, initialBalance);
    }
}