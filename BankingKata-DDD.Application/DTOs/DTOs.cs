using System.ComponentModel.DataAnnotations;

namespace BankingKata_DDD.Application.DTOs;

public record BankAccountDto(string AccountNumber, decimal Balance, decimal OverdraftLimit);

public record CreateAccountDto(
    [Required] string AccountNumber, 
    [Range(0, double.MaxValue)] decimal InitialBalance = 0, 
    [Range(0, double.MaxValue)] decimal OverdraftLimit = 0);

public record TransactionDto([Range(0.01, double.MaxValue)] decimal Amount);

public record SetOverdraftDto([Range(0, double.MaxValue)] decimal OverdraftLimit);

public record SavingsAccountDto(string AccountNumber, decimal Balance, decimal DepositCeiling);

public record CreateSavingsAccountDto(
    [Required] string AccountNumber, 
    [Range(0.01, double.MaxValue)] decimal DepositCeiling, 
    [Range(0, double.MaxValue)] decimal InitialBalance = 0);

public record OperationDto(Guid Id, string AccountNumber, decimal Amount, string Type, DateTime Date, decimal BalanceAfterTransaction);

public record StatementDto(string AccountNumber, string AccountType, decimal Balance, DateTime StatementDate, List<OperationDto> Transactions);