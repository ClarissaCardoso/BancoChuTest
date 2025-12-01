using BancoChu.Application.DTOs.Accounts;
using BancoChu.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BancoChu.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class AccountsController : ControllerBase
{
    private readonly IAccountService _service;

    public AccountsController(IAccountService service)
    {
        _service = service;
    }

    [Authorize(Roles = "User, Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAccountRequest request)
    {
        var result = await _service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [Authorize(Roles = "User, Admin")]
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var account = await _service.GetByIdAsync(id);

        if (account is null)
            return NotFound("Account not found.");

        return Ok(account);
    }

    [Authorize(Roles = "User, Admin")]
    [HttpGet("document/{document}")]
    public async Task<IActionResult> GetByDocument(string document)
    {
        var account = await _service.GetByDocumentAsync(document);

        if (account is null)
            return NotFound("Account not found.");

        return Ok(account);
    }

    [Authorize(Roles = "User, Admin")]
    [HttpGet("number/{accountNumber}")]
    public async Task<IActionResult> GetByAccountNumber(string accountNumber)
    {
        var account = await _service.GetByAccountNumberAsync(accountNumber);

        if (account is null)
            return NotFound("Account not found.");

        return Ok(account);
    }

    [Authorize(Roles = "User, Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await _service.GetAllAsync();

        return Ok(list);
    }

    [Authorize(Roles = "User, Admin")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAccountRequest request)
    {
        await _service.UpdateAsync(id, request);

        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var entity = await _service.GetByIdAsync(id);

        if (entity == null)
            return NotFound("Account not found.");

        await _service.DeleteAsync(id);

        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id:guid}/credit")]
    public async Task<IActionResult> Credit(Guid id, [FromBody] ManualCreditRequest request)
    {
        request.AccountId = id;

        var transactionId = await _service.CreditAsync(request);

        return CreatedAtAction(
           nameof(Debit),
           new { id, transactionId },
           new { TransactionId = transactionId }
       );
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id:guid}/debit")]
    public async Task<IActionResult> Debit(Guid id, [FromBody] ManualDebitRequest request)
    {
        request.AccountId = id;

        var transactionId = await _service.DebitAsync(request);

        return CreatedAtAction(
            nameof(Debit),
            new { id, transactionId },
            new { TransactionId = transactionId }
        );
    }
}