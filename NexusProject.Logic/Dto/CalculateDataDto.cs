
namespace NexusProject.Logic.Dto;

public class CalculateDataDto
{
    public decimal MaxAskValue { get; set; }
    public decimal MinAskAvlue { get; set; }
    public decimal AvgAskValue => Math.Round((MaxAskValue + MaxAskValue) / 2, 2);
    public IEnumerable<CalculatedTableDto> Table { get; set; } = [];
}
