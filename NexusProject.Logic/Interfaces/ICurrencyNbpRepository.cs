using NexusProject.Logic.Models;

namespace NexusProject.Logic.Interfaces;

public interface ICurrencyNbpRepository : IRrepositoryBase<CurrencyNbp>
{
    public Task<IEnumerable<CurrencyNbp>> GetByAllByDateAsync(DateTime date);
    public Task<CurrencyNbp?> GetByCodeAndDateRangeAsync(string code, DateTime startDate, DateTime endDate);
}
