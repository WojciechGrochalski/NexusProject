namespace NexusProject.Logic.Models;

public class Rate
{
    public DateTime EffectiveDate { get; set; }
    public double Bid { get; set; }
    public double Ask { get; set; }
    public double Mid { get; set; }
}
