using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NexusProject.Logic.Consts;
using NexusProject.Logic.Interfaces;
using NexusProject.Logic.Models;
using NexusProject.Logic.Options;

namespace NexusProject.Logic.Seeds;

public class SeedDb
{
    private readonly ICurrencyNbpRepository _currencyNbpRepository;
    private readonly INbpCurrencyHttpRepository _nbpCurrencyHttpRepository;
    private readonly IRatesRepository _ratesRepository;
    private readonly ServiceOptions _options;
    private readonly ILogger<SeedDb> _logger;

    public SeedDb(
        ICurrencyNbpRepository currencyNbpRepository,
        INbpCurrencyHttpRepository nbpCurrencyHttpRepository,
        IRatesRepository ratesRepository,
        IOptions<ServiceOptions> options,
        ILogger<SeedDb> logger)
    {
        _currencyNbpRepository = currencyNbpRepository;
        _nbpCurrencyHttpRepository = nbpCurrencyHttpRepository;
        _ratesRepository = ratesRepository;
        _options = options.Value;
        _logger = logger;
    }

    public async Task UpdateDbWithDataRange(DateOnly startDate, DateOnly endDate, string apiName)
    {
        var currenciesFromDb = await _currencyNbpRepository.GetByAllAsync();

        if (!currenciesFromDb.Any())
        {
            await InitializeCurrenciesAsync(apiName);
            currenciesFromDb = await _currencyNbpRepository.GetByAllAsync();
        }

        var ratesFromDb = await _ratesRepository.GetFiltredAllAsync(r =>
        r.EffectiveDate.Date >= startDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc) &&
        r.EffectiveDate.Date <= endDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc));

        if (!ratesFromDb.Any())
        {
            DateOnly currentDay = startDate;
            while (currentDay <= endDate)
            {
                DayOfWeek dayOfWeek = currentDay.DayOfWeek;

                if (dayOfWeek != DayOfWeek.Saturday && dayOfWeek != DayOfWeek.Sunday)
                {
                    await ProcessDailyRatesAsync(currentDay, apiName, currenciesFromDb);
                }

                currentDay = currentDay.AddDays(1);
            }
        }

    }

    public async Task UpdateDbWithDataFromDay(DateOnly date, string apiName)
    {
        var currenciesFromDb = await _currencyNbpRepository.GetByAllAsync();

        if (!currenciesFromDb.Any())
        {
            await InitializeCurrenciesAsync(apiName);
            currenciesFromDb = await _currencyNbpRepository.GetByAllAsync();
        }
        await ProcessDailyRatesAsync(date, apiName, currenciesFromDb);

    }

    private async Task ProcessDailyRatesAsync(DateOnly date, string apiName, IEnumerable<CurrencyNbp> currenciesFromDb)
    {
        var apiConfig = _options.Apis?.FirstOrDefault(a => a.Name == apiName);
        if (apiConfig == null)
        {
            _logger.LogError("Nie odnaleziono konfiguracji dla API: {ApiName}", apiName);
            return;
        }

        var currencyIdLookup = currenciesFromDb.ToDictionary(c => c.Code, c => c.Id);

        var currencyDataList = await _nbpCurrencyHttpRepository.GetAllCurrencyByDateAsync(date, date, apiConfig.Url);

        var firstCurrencyData = currencyDataList?.FirstOrDefault();

        if (firstCurrencyData == null || !firstCurrencyData.Rates.Any())
        {
            _logger.LogWarning("Brak danych stawek do zapisu dla dnia {Date} z API {ApiName}.", date, apiName);
            return;
        }

        var ratesToInsert = MapRates(firstCurrencyData, currencyIdLookup);

        if (ratesToInsert.Any())
        {
            foreach (var rate in ratesToInsert)
            {
                await AddRateSafelyAsync(rate);
            }
            _logger.LogInformation("Pomyślnie zapisano {Count} stawek dla dnia {EffectiveDate}.", ratesToInsert.Count, firstCurrencyData.EffectiveDate);
        }
    }

    private List<Rate> MapRates(AllCurrencyTableModel currencyData, IReadOnlyDictionary<string, Guid> currencyIdLookup)
    {
        var ratesToInsert = new List<Rate>();
        var effectiveDate = currencyData.EffectiveDate;

        var utcEffectiveDate = DateTime.SpecifyKind(effectiveDate, DateTimeKind.Utc);

        foreach (var nbpRate in currencyData.Rates)
        {
            if (string.IsNullOrEmpty(nbpRate.Code) || !currencyIdLookup.TryGetValue(nbpRate.Code, out var currencyNbpId))
            {
                _logger.LogWarning("Pomijanie stawki: Waluta o kodzie '{Code}' nie została znaleziona w bazie CurrencyNbp.", nbpRate.Code);
                continue;
            }

            ratesToInsert.Add(new Rate()
            {
                CurrencyNbpId = currencyNbpId,
                EffectiveDate = utcEffectiveDate,
                Ask = nbpRate.Ask,
                Bid = nbpRate.Bid,
            });
        }

        return ratesToInsert;
    }

    private async Task InitializeCurrenciesAsync(string apiName)
    {
        var currencies = _options.Apis?
            .FirstOrDefault(a => a.Name == apiName)?
            .SupportedCurrencies
            .Where(c => c.Code != ConstValues.NbpPln)
            .ToList();

        if (currencies == null || currencies.Count == 0)
        {
            _logger.LogWarning("Brak walut do inicjalizacji w konfiguracji dla API: {ApiName}.", apiName);
            return;
        }

        foreach (var currency in currencies)
        {
            try
            {
                var apiConfig = _options.Apis?.FirstOrDefault(a => a.Name == apiName);
                if (apiConfig == null) continue;

                var currencyToAdd = await _nbpCurrencyHttpRepository.GetLastCurrencyByCode(currency.Code, apiConfig.Url);

                if (currencyToAdd != null)
                {
                    currencyToAdd.Rates = new List<Rate>();
                    await _currencyNbpRepository.AddAsync(currencyToAdd);
                    await Task.Delay(TimeSpan.FromMilliseconds(200));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas inicjalizacji waluty {Code}.", currency.Code);
            }
        }
    }

    private async Task AddRateSafelyAsync(Rate newRate)
    {
        var exists = await _ratesRepository.GetFirstOrDefaultAsync(r =>
            r.EffectiveDate == newRate.EffectiveDate &&
            r.CurrencyNbpId == newRate.CurrencyNbpId);

        if (exists == null)
        {
            await _ratesRepository.AddAsync(newRate);
        }
    }
}
