using MediatR;
using Microsoft.AspNetCore.Mvc;
using NexusProject.Logic.Commands.CalculateCurrency;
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
    public async Task<IActionResult> GetCurrencyByCodeAndTable([FromQuery] GetCurrencyByCodeQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CalculateCurrencyTable(CalculateCurrencyCommand query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}