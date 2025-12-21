namespace NexusProject.Logic.Models;

public class Rate : BaseModel
{
    public DateTime EffectiveDate { get; set; }
    public decimal Bid { get; set; }
    public decimal Ask { get; set; }
    public decimal Mid { get; set; }
}
