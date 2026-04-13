namespace BankingKata_DDD.Application.DTOs;

public record BankAccountDto(string AccountNumber, decimal Balance, decimal OverdraftLimit);

public record CreateAccountDto(string AccountNumber, decimal InitialBalance = 0, decimal OverdraftLimit = 0);

public record TransactionDto(decimal Amount);

public record SetOverdraftDto(decimal OverdraftLimit);

public record SavingsAccountDto(string AccountNumber, decimal Balance, decimal DepositCeiling);

public record CreateSavingsAccountDto(string AccountNumber, decimal DepositCeiling, decimal InitialBalance = 0);

public record OperationDto(Guid Id, string AccountNumber, decimal Amount, string Type, DateTime Date, decimal BalanceAfterTransaction);

public record StatementDto(string AccountNumber, string AccountType, decimal Balance, DateTime StatementDate, List<OperationDto> Transactions);