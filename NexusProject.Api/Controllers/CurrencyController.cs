using Microsoft.AspNetCore.Mvc;
using NexusProject.Logic.Interfaces;

namespace NexusProject.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CurrencyController : ControllerBase
{
    private readonly IMyHttpClient _myHttpClient;
    public CurrencyController(IMyHttpClient myHttpClient)
    {
        _myHttpClient= myHttpClient;
    }

    [HttpGet]
    public async Task<IActionResult> GetCurrency()
    {
        var result = await _myHttpClient.GetCurrencyDataAsync();
        return Ok(result);
    }

}
