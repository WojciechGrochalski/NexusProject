using NexusProject.Logic.Models;

namespace NexusProject.Logic.Interfaces;

public interface IMyHttpClient
{
    public Task<CurrencyNbp?> GetCurrencyDataFromApiAsync(string url);
    Task<IEnumerable<AllCurrencyTableModel>> GetAllCurrencyDataFromApiAsync(string url);
}
