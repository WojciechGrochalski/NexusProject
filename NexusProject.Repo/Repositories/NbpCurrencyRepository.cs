using NexusProject.Logic.Interfaces;
using NexusProject.Logic.Models;

namespace NexusProject.Repo.Repositories;

public class NbpCurrencyRepository : INbpCurrencyRepository
{
    private readonly IMyHttpClient _myHttpClient;

    public NbpCurrencyRepository(IMyHttpClient myHttpClient)
    {
        _myHttpClient = myHttpClient;
    }

    public async Task<CurrencyNbp?> GetCurrencyByCodeAsync(string code, string url)
    {
        var relativeUrl = $"{url}/c/{code}/today/?format=json";
        return await _myHttpClient.GetCurrencyDataFromTableCAsync(code, relativeUrl);
    }

    public async Task<CurrencyNbp?> GetCurrencyByCodeAndDateAsync(string code, DateOnly startDate, DateOnly endDate, string url)
    {
        var relativeUrl = $"{url}/c/{code}/{startDate:yyyy-MM-dd}/{endDate:yyyy-MM-dd}/?format=json";
        return await _myHttpClient.GetCurrencyDataFromTableCAsync(code, startDate, endDate, relativeUrl);
    }
}
