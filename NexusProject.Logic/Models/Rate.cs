namespace NexusProject.Logic.Models;

public class Rate : BaseModel
{
    public DateTime EffectiveDate { get; set; }
    public decimal Bid { get; set; }
    public decimal Ask { get; set; }
    public decimal Mid { get; set; }

    public string? Code { get; set; }
    public string? Currency { get; set; }

    public Guid CurrencyNbpId { get; set; }
    public CurrencyNbp CurrencyNbp { get; set; } = null!;
}
