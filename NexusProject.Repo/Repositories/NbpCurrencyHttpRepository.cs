using NexusProject.Logic.Interfaces;
using NexusProject.Logic.Models;

namespace NexusProject.Repo.Repositories;

public class NbpCurrencyHttpRepository : INbpCurrencyHttpRepository
{
    private readonly IMyHttpClient _myHttpClient;
    private readonly ICurrencyNbpRepository _currencyNbpRepository;

    public NbpCurrencyHttpRepository(IMyHttpClient myHttpClient, ICurrencyNbpRepository currencyNbpRepository)
    {
        _myHttpClient = myHttpClient;
        _currencyNbpRepository = currencyNbpRepository;
    }

    public async Task<CurrencyNbp?> GetLastCurrencyByCode(string code, string url)
    {
        var relativeUrl = $"{url}rates/c/{code}/last/1/?format=json";
        return await _myHttpClient.GetCurrencyDataFromApiAsync(relativeUrl);
    }


    public async Task<IEnumerable<AllCurrencyTableModel>> GetAllCurrencyByDateAsync(DateOnly startDate, DateOnly endDate, string url)
    {
        var relativeUrl = $"{url}tables/c/{startDate:yyyy-MM-dd}/{endDate:yyyy-MM-dd}/?format=json";
        return await _myHttpClient.GetAllCurrencyDataFromApiAsync(relativeUrl);
    }

    public async Task<CurrencyNbp?> GetCurrencyByCodeAndDateAsync(string code, DateOnly? startDate, DateOnly? endDate, string url)
    {
        DateOnly parsedStartDate = startDate ?? DateOnly.FromDateTime(DateTime.Today);
        DateOnly parsedEndDate = endDate ?? DateOnly.FromDateTime(DateTime.Today);

        var dataFromDb = await _currencyNbpRepository.GetIfExsitsByCodeAndDateRangeAsync(code,
            parsedStartDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc), parsedEndDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc));

        if (dataFromDb != null)
        {
            // Removing duplicates if exsists
            dataFromDb.Rates = dataFromDb.Rates.DistinctBy(r => r.EffectiveDate);
            return dataFromDb;
        }

        var relativeUrl = $"{url}rates/c/{code}/{startDate:yyyy-MM-dd}/{endDate:yyyy-MM-dd}/?format=json";

        if (parsedStartDate == DateOnly.FromDateTime(DateTime.Today) && parsedEndDate == DateOnly.FromDateTime(DateTime.Today))
        {
            relativeUrl = $"{url}rates/c/{code}/today/?format=json";
        }
        return await _myHttpClient.GetCurrencyDataFromApiAsync(relativeUrl);
    }
}
