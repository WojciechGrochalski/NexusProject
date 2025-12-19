using NexusProject.Logic.Exceptions;
using NexusProject.Logic.Interfaces;
using NexusProject.Logic.Models;
using System.Net.Http.Json;

namespace NexusProject.Repo.Repositories;

public class MyHttpClient : IMyHttpClient
{
    private readonly HttpClient _httpClient;

    public MyHttpClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<CurrencyNbp?> GetCurrencyDataFromTableCAsync(string currencyCode)
    {
        var relativeUrl = $"c/{currencyCode}/today/?format=json";
        var request = new HttpRequestMessage(HttpMethod.Get, relativeUrl);

        try
        {
            var response = await _httpClient.SendAsync(request);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<CurrencyNbp?>();
            return result;
        }
        catch (HttpRequestException e)
        {
            if (e.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                throw new NotFoundException($"Currency with code {currencyCode} not found");
            }
            // Handle HTTP errors (e.g., 404, 500)
            Console.WriteLine($"Error calling API: {e.Message}");
            throw new GlobalException($"Error calling API: {e.Message}");
        }
    }

    public async Task<CurrencyNbp?> GetCurrencyDataFromTableCAsync(string currencyCode, DateOnly startDate, DateOnly endDate)
    {
        var relativeUrl = $"c/{currencyCode}/{startDate:yyyy-MM-dd}/{endDate:yyyy-MM-dd}/?format=json";
        var request = new HttpRequestMessage(HttpMethod.Get, relativeUrl);

        try
        {
            var response = await _httpClient.SendAsync(request);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<CurrencyNbp?>();
            return result;
        }
        catch (HttpRequestException e)
        {
            if (e.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                throw new NotFoundException($"Currency with code {currencyCode} not found");
            }
            // Handle HTTP errors (e.g., 404, 500)
            Console.WriteLine($"Error calling API: {e.Message}");
            throw new GlobalException($"Error calling API: {e.Message}");
        }
    }
}
