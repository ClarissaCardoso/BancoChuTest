using Microsoft.AspNetCore.Mvc;
using BancoChu.Application.Interfaces;
using BancoChu.Application.DTOs.Statements;
using Microsoft.AspNetCore.Authorization;
using BancoChu.Domain.Enums;

namespace BancoChu.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class StatementsController : ControllerBase
{
    private readonly IStatementService _service;

    public StatementsController(IStatementService service)
    {
        _service = service;
    }

    [Authorize(Roles = "User, Admin")]
    [HttpGet]
    public async Task<IActionResult> GetStatement(
    Guid accountId,
    [FromQuery] DateTime? startDate,
    [FromQuery] DateTime? endDate,
    [FromQuery] TransactionType? type,
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 20)
    {
        var request = new GetStatementRequest
        {
            AccountId = accountId,
            StartDate = startDate,
            EndDate = endDate,
            Type = type,
            Page = page,
            PageSize = pageSize
        };

        var response = await _service.GetAsync(request);
        return Ok(response);
    }
}