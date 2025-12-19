
namespace NexusProject.Logic.Dto;

public class CurrencyDto
{
    public string Code { get; set; } = null!;
    public IEnumerable<RateDto> Rates { get; set; } = [];
}
