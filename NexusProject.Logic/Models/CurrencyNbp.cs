namespace NexusProject.Logic.Models;

public class CurrencyNbp : BaseModel
{
    public string Currency { get; set; } = null!;
    public string Code { get; set; } = null!;
    public IEnumerable<Rate> Rates { get; set; } = [];
}
