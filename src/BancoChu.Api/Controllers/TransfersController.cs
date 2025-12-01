using Microsoft.AspNetCore.Mvc;
using BancoChu.Application.DTOs.Transfers;
using BancoChu.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace BancoChu.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
public class TransfersController : ControllerBase
{
    private readonly ITransferService _service;

    public TransfersController(ITransferService service)
    {
        _service = service;
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTransferRequest request)
    {
        var result = await _service.CreateAsync(request);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public IActionResult GetTransferSummary(Guid id)
    {
        return Ok(new
        {
            message = "Transfer lookup endpoint will be implemented in Step 3 (Statements).",
            transferId = id
        });
    }
}