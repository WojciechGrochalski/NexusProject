using NexusProject.Logic.Consts;
using NexusProject.Logic.Dto;
using NexusProject.Logic.Interfaces;

namespace NexusProject.Repo.Services;

public class CalculationService : ICalculationService
{
    public CalculateDataDto CalculateTable(CurrencyDto? sourceCurrency, CurrencyDto? targetCurrency)
    {
        if (sourceCurrency is not null && targetCurrency is not null)
        {
            return CalculateDataForTwoDifferentCurrencies(sourceCurrency, targetCurrency);
        }
        else
        {
            return CalculateDataForPln(sourceCurrency, targetCurrency);
        }
    }

    public decimal CalculateCrossRate(decimal sourceCurrencyAskPrice, decimal targetCurrencyAskPrice)
    {
        if (sourceCurrencyAskPrice != 0 && targetCurrencyAskPrice != 0)
        {
            return Math.Round(sourceCurrencyAskPrice / targetCurrencyAskPrice, 4);
        }

        return 0.0m;
    }

    private CalculateDataDto CalculateDataForTwoDifferentCurrencies(CurrencyDto sourceCurrency, CurrencyDto targetCurrency)
    {
        var crossRatesTable = sourceCurrency.Rates
               .Join(
                   targetCurrency.Rates,
                   rateA => rateA.EffectiveDate.Date,
                   rateB => rateB.EffectiveDate.Date,
                   (rateA, rateB) => new CalculatedTableDto
                   {
                       CodeA = sourceCurrency.Code,
                       CodeB = targetCurrency.Code,
                       EffectiveDate = rateA.EffectiveDate,
                       CrossRate = CalculateCrossRate(rateA.Ask, rateB.Ask)
                   })
               .ToList();

        var sourceRates = sourceCurrency.Rates;
        decimal maxAskValue = Math.Round(sourceRates.Max(r => r.Ask), 4);
        decimal minAskValue = Math.Round(sourceRates.Min(r => r.Ask), 4);

        return new CalculateDataDto
        {
            Table = crossRatesTable,
            MaxAskValue = maxAskValue,
            MinAskValue = minAskValue,
        };
    }

    private CalculateDataDto CalculateDataForPln(CurrencyDto? sourceCurrency, CurrencyDto? targetCurrency)
    {
        const decimal PlnAskValue = 1m;
        var currencyWithRates = sourceCurrency ?? targetCurrency!;
        bool isSourcePln = sourceCurrency is null;

        var table = currencyWithRates.Rates.Select(rate => new CalculatedTableDto
        {
            CodeA = isSourcePln ? ConstValues.NbpPln : currencyWithRates.Code,
            CodeB = isSourcePln ? currencyWithRates.Code : ConstValues.NbpPln,
            EffectiveDate = rate.EffectiveDate,
            CrossRate = isSourcePln
                        ? CalculateCrossRate(PlnAskValue, rate.Ask) // PLN -> X
                        : CalculateCrossRate(rate.Ask, PlnAskValue)  // X -> PLN
        }).ToList();

        var minRate = currencyWithRates.Rates.Min(r => r.Ask);
        var maxRate = currencyWithRates.Rates.Max(r => r.Ask);

        decimal maxAskValue = isSourcePln
            ? Math.Round(PlnAskValue / minRate, 4)
            : Math.Round(maxRate, 4);

        decimal minAskValue = isSourcePln
            ? Math.Round(PlnAskValue / maxRate, 4)
            : Math.Round(minRate, 4);

        return new CalculateDataDto
        {
            Table = [.. table],
            MaxAskValue = maxAskValue,
            MinAskValue = minAskValue
        };
    }
}
