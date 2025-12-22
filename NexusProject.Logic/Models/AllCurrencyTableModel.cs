namespace NexusProject.Logic.Models;

public class AllCurrencyTableModel
{
    public DateTime EffectiveDate { get; set; }

    public IEnumerable<AllCurrenciesRate> Rates { get; set; } = [];
}

public class AllCurrenciesRate
{
    public decimal Bid { get; set; }
    public decimal Ask { get; set; }

    public string Code { get; set; } = null!;
    public string Currency { get; set; } = null!;
}
