using System.Text.Json;

namespace TestSCIProductAPI.Services;

public class ExchangeRateService : IExchangeRateService
{
    private readonly HttpClient _httpClient;

    public ExchangeRateService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<decimal> GetExchangeRateAsync(string fromCurrency, string toCurrency)
    {
        // Using a free, no-auth exchange rate API for testing
        var response = await _httpClient.GetAsync($"https://open.er-api.com/v6/latest/{fromCurrency}");
        
        if (!response.IsSuccessStatusCode)
        {
            throw new Exception("Failed to fetch exchange rates");
        }

        var content = await response.Content.ReadAsStringAsync();
        
        using var jsonDoc = JsonDocument.Parse(content);
        var rates = jsonDoc.RootElement.GetProperty("rates");
        
        if (rates.TryGetProperty(toCurrency, out JsonElement rateElement))
        {
            return rateElement.GetDecimal();
        }

        throw new Exception($"Currency {toCurrency} not found.");
    }
}