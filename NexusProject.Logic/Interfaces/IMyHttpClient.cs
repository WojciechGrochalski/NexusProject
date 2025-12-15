using NexusProject.Logic.Models;

namespace NexusProject.Logic.Interfaces;

public interface IMyHttpClient
{
    public Task<CurrencyNbp?> GetCurrencyDataAsync();
}
