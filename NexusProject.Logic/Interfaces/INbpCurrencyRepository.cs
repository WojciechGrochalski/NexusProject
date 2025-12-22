using NexusProject.Logic.Models;

namespace NexusProject.Logic.Interfaces;

public interface INbpCurrencyRepository
{
    public Task<CurrencyNbp?> GetCurrencyByCodeAsync(string code, string url);
    public Task<CurrencyNbp?> GetCurrencyByCodeAndDateAsync(string code, DateOnly? startDate, DateOnly? endDate, string url);
}
