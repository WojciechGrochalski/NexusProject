using NexusProject.Logic.Exceptions;
using NexusProject.Logic.Interfaces;
using NexusProject.Logic.Models;
using System.Net.Http.Json;

namespace NexusProject.Repo.Repositories;

public class MyHttpClient : IMyHttpClient
{
    private readonly HttpClient _httpClient;

    public MyHttpClient()
    {
        _httpClient = new HttpClient();
    }


    public async Task<CurrencyNbp?> GetCurrencyDataAsync()
    {
        var url = $"https://api.nbp.pl/api/exchangerates/rates/c/gbp/last/10/?format=json";

        try
        {
            var result = await _httpClient.GetFromJsonAsync<CurrencyNbp?>(url);
            return result;
        }
        catch (HttpRequestException e)
        {
            // Handle HTTP errors (e.g., 404, 500)
            Console.WriteLine($"Error calling API: {e.Message}");
            throw new GlobalException($"Error calling API: {e.Message}");
        }
    }
}
