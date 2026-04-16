using Microsoft.AspNetCore.Mvc;
using BankingKata_DDD.Application.DTOs;
using BankingKata_DDD.Application.UseCases;
using BankingKata_DDD.Domain.ValueObjects;

namespace BankingKata_DDD.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly BankAccountService _service;

    public AccountsController(BankAccountService service)
    {
        _service = service;
    }

    [HttpGet]
    public ActionResult<IEnumerable<BankAccountDto>> GetAll()
    {
        return Ok(_service.GetAllAccounts());
    }

    [HttpGet("{accountNumber}")]
    public ActionResult<BankAccountDto> Get(string accountNumber)
    {
        var account = _service.GetAccount(accountNumber);
        if (account is null)
            return NotFound(new { message = $"Account {accountNumber} not found" });
        return Ok(account);
    }

    [HttpPost]
    public ActionResult<BankAccountDto> Create([FromBody] CreateAccountDto dto)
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
    public ActionResult<BankAccountDto> Deposit(string accountNumber, [FromBody] TransactionDto dto)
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
    public ActionResult<BankAccountDto> Withdraw(string accountNumber, [FromBody] TransactionDto dto)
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
            if (ex.Message.Contains("not found"))
                return NotFound(new { message = ex.Message });
            return BadRequest(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{accountNumber}/overdraft")]
    public ActionResult<BankAccountDto> SetOverdraft(string accountNumber, [FromBody] SetOverdraftDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        
        try
        {
            var account = _service.SetOverdraftLimit(accountNumber, Money.FromDecimal(dto.OverdraftLimit));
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

    [HttpGet("{accountNumber}/statement")]
    public ActionResult<StatementDto> GetStatement(string accountNumber, [FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
    {
        try
        {
            StatementDto statement;
            if (fromDate.HasValue && toDate.HasValue)
            {
                statement = _service.GetStatementInRange(accountNumber, fromDate.Value, toDate.Value);
            }
            else
            {
                statement = _service.GetStatement(accountNumber);
            }
            return Ok(statement);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}