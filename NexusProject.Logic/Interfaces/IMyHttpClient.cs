using NexusProject.Logic.Models;

namespace NexusProject.Logic.Interfaces;

public interface IMyHttpClient
{
    public Task<CurrencyNbp?> GetCurrencyDataFromTableCAsync(string currencyCode);
    public Task<CurrencyNbp?> GetCurrencyDataFromTableCAsync(string currencyCode, DateOnly startDate, DateOnly endDate);
}
