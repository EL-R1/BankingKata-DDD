using Microsoft.AspNetCore.Mvc;
using BankingKata_DDD.Application.DTOs;
using BankingKata_DDD.Application.UseCases;
using BankingKata_DDD.Domain.ValueObjects;

namespace BankingKata_DDD.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SavingsController : ControllerBase
{
    private readonly SavingsAccountService _service;

    public SavingsController(SavingsAccountService service)
    {
        _service = service;
    }

    [HttpGet]
    public ActionResult<IEnumerable<SavingsAccountDto>> GetAll()
    {
        return Ok(_service.GetAllAccounts());
    }

    [HttpGet("{accountNumber}")]
    public ActionResult<SavingsAccountDto> Get(string accountNumber)
    {
        var account = _service.GetAccount(accountNumber);
        if (account is null)
            return NotFound(new { message = $"Savings account {accountNumber} not found" });
        return Ok(account);
    }

    [HttpPost]
    public ActionResult<SavingsAccountDto> Create([FromBody] CreateSavingsAccountDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        
        try
        {
            var account = _service.CreateAccount(dto);
            return CreatedAtAction(nameof(Get), new { accountNumber = account.AccountNumber }, account);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{accountNumber}/deposit")]
    public ActionResult<SavingsAccountDto> Deposit(string accountNumber, [FromBody] TransactionDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        
        try
        {
            var account = _service.Deposit(accountNumber, Money.FromDecimal(dto.Amount));
            return Ok(account);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{accountNumber}/withdraw")]
    public ActionResult<SavingsAccountDto> Withdraw(string accountNumber, [FromBody] TransactionDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        
        try
        {
            var account = _service.Withdraw(accountNumber, Money.FromDecimal(dto.Amount));
            return Ok(account);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}