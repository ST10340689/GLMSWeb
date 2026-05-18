using System.Text.Json;

namespace GLMSInfrastructure.Services
{
    public class CurrencyService
    {
        private readonly HttpClient _httpClient;

        public CurrencyService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<decimal> GetUsdToZarRate()
        {
            try
            {
                var response = await _httpClient.GetStringAsync(
                    "https://open.er-api.com/v6/latest/USD"
                );

                using var doc = JsonDocument.Parse(response);

                var root = doc.RootElement;

                
                if (root.TryGetProperty("rates", out JsonElement rates))
                {
                    
                    if (rates.TryGetProperty("ZAR", out JsonElement zarRate))
                    {
                        return zarRate.GetDecimal();
                    }
                }

                // fallback if API structure changes
                return 18.50m;
            }
            catch
            {
                // fallback if API fails completely
                return 18.50m;
            }
        }
    }
}