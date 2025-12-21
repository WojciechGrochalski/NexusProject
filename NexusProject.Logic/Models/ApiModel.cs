
namespace NexusProject.Logic.Models;

public class ApiModel
{
    public string Name { get; set; } = null!;
    public string Url { get; set; } = null!;
    public IEnumerable<CurrencyModel> SupportedCurrencies { get; set; } = [];
}
