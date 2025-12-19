using NexusProject.Logic.Interfaces;
using NexusProject.Logic.Models;

namespace NexusProject.Repo.Repositories;

public class CurrencyRepository : ICurrencyRepository
{
    private readonly IMyHttpClient _myHttpClient;

    public CurrencyRepository(IMyHttpClient myHttpClient)
    {
        _myHttpClient = myHttpClient;
    }

    public async Task<CurrencyNbp?> GetCurrencyByCodeAsync(string code)
    {
        return await _myHttpClient.GetCurrencyDataFromTableCAsync(code);
    }

    public async Task<CurrencyNbp?> GetCurrencyByCodeAndDateAsync(string code, DateOnly startDate, DateOnly endDate)
    {
        return await _myHttpClient.GetCurrencyDataFromTableCAsync(code, startDate, endDate);
    }
}
