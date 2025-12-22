using Microsoft.Extensions.Logging;
using NexusProject.Logic.Exceptions;
using NexusProject.Logic.Interfaces;
using NexusProject.Logic.Models;
using System.Net.Http.Json;

namespace NexusProject.Repo.Repositories;

public class MyHttpClient : IMyHttpClient
{
    private readonly IHttpClientFactory _clientFactory;
    private readonly ILogger<MyHttpClient> _logger;

    public MyHttpClient(IHttpClientFactory clientFactory, ILogger<MyHttpClient> logger)
    {
        _clientFactory = clientFactory;
        _logger = logger;
    }

    public async Task<IEnumerable<AllCurrencyTableModel>> GetAllCurrencyDataFromApiAsync(string url)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        using (HttpClient _httpClient = _clientFactory.CreateClient())
        {
            try
            {
                var response = await _httpClient.SendAsync(request);

                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<IEnumerable<AllCurrencyTableModel>>();
                return result ?? [];
            }
            catch (HttpRequestException e)
            {
                _logger.LogError($"Error calling API: {e.Message}");
                if (e.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    _logger.LogError($"Currency not found");
                    throw new NotFoundException($"Currency not found");
                }
                throw new GlobalException($"Error calling API: {e.Message}");
            }
        }
    }

    public async Task<CurrencyNbp?> GetCurrencyDataFromApiAsync(string url)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        using (HttpClient _httpClient = _clientFactory.CreateClient())
        {
            try
            {
                var response = await _httpClient.SendAsync(request);

                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<CurrencyNbp?>();
                return result;
            }
            catch (HttpRequestException e)
            {
                _logger.LogError($"Error calling API: {e.Message}");
                if (e.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    _logger.LogError($"Currency not found");
                    throw new NotFoundException($"Currency not found");
                }
                // Handle HTTP errors (e.g., 404, 500)
                Console.WriteLine($"Error calling API: {e.Message}");
                throw new GlobalException($"Error calling API: {e.Message}");
            }
            catch (Exception e)
            {
                _logger.LogError($"Error calling API: {e.Message}");
                throw new NotFoundException($"Error calling API: {e.Message}");
            }
        }
    }
}
