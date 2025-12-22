namespace NexusProject.Logic.Models;

public class CurrencyNbp : CurrencyModel
{
    public IEnumerable<Rate> Rates { get; set; } = new List<Rate>();
}
