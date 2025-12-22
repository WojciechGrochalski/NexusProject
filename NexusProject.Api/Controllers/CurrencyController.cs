using MediatR;
using Microsoft.AspNetCore.Mvc;
using NexusProject.Logic.Commands.CalculateCurrency;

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

    [HttpPost]
    public async Task<IActionResult> CalculateCurrencyTable(CalculateCurrencyCommand query)
    {
        var result = await _mediator.Send(query);

        if (result == null)
        {
            return NoContent(); 
        }
        return Ok(result);
    }
}