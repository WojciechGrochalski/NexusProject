
namespace NexusProject.Logic.Dto;

public class CalculatedTableDto
{
    public string CodeA { get; set; } = null!;
    public string CodeB { get; set; } = null!;
    public DateTime EffectiveDate { get; set; }
    public decimal? CrossRate { get; set; }

}
