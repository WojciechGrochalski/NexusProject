namespace NexusProject.Logic.Options;

public class NBPServiceOptions
{
    public Uri BaseUrl { get; set; } = new Uri("https://api.nbp.pl/api/exchangerates/rates/");
}
