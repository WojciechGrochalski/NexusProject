using NexusProject.Logic.Models;

namespace NexusProject.Logic.Interfaces;

public interface ICurrencyRepository
{
    public Task<CurrencyNbp?> GetCurrencyByCodeAsync(string code);
    public Task<CurrencyNbp?> GetCurrencyByCodeAndDateAsync(string code, DateOnly startDate, DateOnly endDate);
}
