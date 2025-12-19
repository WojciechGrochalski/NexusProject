using NexusProject.Logic.Dto;
using NexusProject.Logic.Interfaces;

namespace NexusProject.Repo.Services;

public class CalculationService : ICalculationService
{
    public CalculateDataDto CalculateTable(CurrencyDto? sourceCurrency, CurrencyDto? targetCurrency)
    {
        if (sourceCurrency is not null && targetCurrency is not null)
        {
            CalculateDataDto calculateData = new()
            {
                Table = [.. sourceCurrency.Rates
                 .Join(
                     targetCurrency.Rates,
                     r1 => r1.EffectiveDate.Date,
                     r2 => r2.EffectiveDate.Date,
                      (rateA, rateB) => new CalculatedTableDto
                      {
                         CodeA = sourceCurrency.Code,
                         CodeB = targetCurrency.Code,
                         EffectiveDate = rateA.EffectiveDate,
                         CrossRate = CalculateCrossRate( rateA.Ask, rateB.Ask)
                      }
                 )],
                MaxAskValue = Math.Round(sourceCurrency.Rates.Max(r => r.Ask), 4),
                MinAskAvlue = Math.Round(sourceCurrency.Rates.Min(r => r.Ask), 4),
            };

            return calculateData;
        }
        else
        {
            CalculateDataDto calculateData = new()
            {
                Table = sourceCurrency is null ? [.. targetCurrency!.Rates.Select(rate => new CalculatedTableDto
                {
                    CodeA = "PLN",
                    CodeB = targetCurrency.Code,
                    EffectiveDate = rate.EffectiveDate,
                    CrossRate = CalculateCrossRate(1m, rate.Ask)
                })]
                : sourceCurrency.Rates.Select(rate => new CalculatedTableDto
                {
                    CodeA = sourceCurrency.Code,
                    CodeB = "PlN",
                    EffectiveDate = rate.EffectiveDate,
                    CrossRate = CalculateCrossRate(rate.Ask, 1m)
                }).ToList(),
                MaxAskValue = sourceCurrency is null ? Math.Round(1 / targetCurrency!.Rates.Max(r => r.Ask), 4) : Math.Round(sourceCurrency.Rates.Max(r => r.Ask), 4),
                MinAskAvlue = sourceCurrency is null ? Math.Round(1 / targetCurrency!.Rates.Min(r => r.Ask), 4) : Math.Round(sourceCurrency.Rates.Min(r => r.Ask), 4),
            };

            return calculateData;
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
}
