using MediatR;
using Microsoft.AspNetCore.Mvc;
using NexusProject.Logic.Queries.GetConfiguration;

namespace NexusProject.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ConfigurationController : ControllerBase
{
    private readonly IMediator _mediator;

    public ConfigurationController(IMediator mediator)
    {
        _mediator = mediator;
    }


    [HttpGet]
    public async Task<IActionResult> GetConfiguration()
    {
        var result = await _mediator.Send(new GetConfigurationQuery());
        return Ok(result);
    }
}
