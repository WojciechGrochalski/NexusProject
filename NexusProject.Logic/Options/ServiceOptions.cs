using NexusProject.Logic.Enums;
using NexusProject.Logic.Models;

namespace NexusProject.Logic.Options;

public class ServiceOptions
{
    public IEnumerable<ApiModel> Apis { get; set; } = [];
    public DateFormat DateFormat { get; set; } = DateFormat.YearMonthDay;
    public CurrencySortOrder CurrencySortOrder { get; set; } = CurrencySortOrder.ByCodeAsc;
}
