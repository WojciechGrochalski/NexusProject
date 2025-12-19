using MediatR;
using Microsoft.AspNetCore.Mvc;
using NexusProject.Logic.Queries.CalculateCurrency;
using NexusProject.Logic.Queries.GetCurrencyByCode;

namespace NexusProject.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CurrencyController : ControllerBase
{
    private readonly IMediator _mediator;

    public CurrencyController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{currencyCode}")]
    public async Task<IActionResult> GetCurrencyByCodeAndTable(string currencyCode)
    {
        var result = await _mediator.Send(new GetCurrencyByCodeQuery(currencyCode));
        return Ok(result);
    }

    [HttpGet("table")]
    public async Task<IActionResult> CalculateCurrencyTable([FromQuery] CalculateCurrencyQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}
