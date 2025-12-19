using NexusProject.Logic.Dto;

namespace NexusProject.Logic.Interfaces;

public interface ICalculationService
{
    public CalculateDataDto CalculateTable(CurrencyDto? sourceCurrency, CurrencyDto? targetCurrency);

    public decimal CalculateCrossRate(decimal sourceCurrencyAskPrice, decimal targetCurrencyAskPrice);
}
