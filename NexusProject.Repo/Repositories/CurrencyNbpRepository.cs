using Microsoft.EntityFrameworkCore;
using NexusProject.Logic.Interfaces;
using NexusProject.Logic.Models;

namespace NexusProject.Repo.Repositories;

public class CurrencyNbpRepository : RepositoryBase<CurrencyNbp>, ICurrencyNbpRepository
{
    public CurrencyNbpRepository(NexusDbContext context) : base(context)
    {
    }


    public async Task<IEnumerable<CurrencyNbp>> GetByAllByDateAsync(DateTime date)
    {
        return await _dbSet
           .Where(c => c.Rates.Any(rate =>
               rate.EffectiveDate.Date == date.Date
           ))
           .ToListAsync();
    }

    public async Task<CurrencyNbp?> GetByCodeAndDateRangeAsync(string code, DateTime startDate, DateTime endDate)
    {
        return await _dbSet
           .Where(c => c.Code == code)
            .Include(c => c.Rates
            .Where(rate =>
                rate.EffectiveDate.Date >= startDate.Date &&
                rate.EffectiveDate.Date <= endDate.Date))
        .FirstOrDefaultAsync();
    }
}
