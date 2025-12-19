namespace NexusProject.Logic.Dto;

public class RateDto
{
    public DateTime EffectiveDate { get; set; }
    public decimal Bid { get; set; }
    public decimal Ask { get; set; }
    public decimal Mid { get; set; }
}
