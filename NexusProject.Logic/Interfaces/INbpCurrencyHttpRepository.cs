using NexusProject.Logic.Models;

namespace NexusProject.Logic.Interfaces;

public interface INbpCurrencyHttpRepository
{
    public Task<CurrencyNbp?> GetLastCurrencyByCode(string code, string url);
    Task<IEnumerable<AllCurrencyTableModel>> GetAllCurrencyByDateAsync(DateOnly startDate, DateOnly endDate, string url);
    public Task<CurrencyNbp?> GetCurrencyByCodeAndDateAsync(string code, DateOnly? startDate, DateOnly? endDate, string url);
}
