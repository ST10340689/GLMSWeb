using System.Net.Http.Json;
using GLMSInfrastructure.DTOs;
using System.Text.Json;

namespace GLMSWeb.Services
{
    public class ContractsApiService
    {
        private readonly HttpClient _http;

        public ContractsApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<ContractDto>> GetContracts()
        {
            try
            {
                // 1. Fetch the raw response first to ensure it's a success code
                var response = await _http.GetAsync("api/contracts");

                if (!response.IsSuccessStatusCode)
                {
                    // If the API returned a 400 or 500 error, return an empty list instead of crashing
                    return new List<ContractDto>();
                }

                // 2. Safely read out the JSON array
                return await response.Content.ReadFromJsonAsync<List<ContractDto>>()
                       ?? new List<ContractDto>();
            }
            catch (JsonException)
            {
                // Fallback safe assignment if the serialization structure doesn't align yet
                return new List<ContractDto>();
            }
        }

        public async Task<bool> CreateContract(ContractDto contract)
        {
            var response = await _http.PostAsJsonAsync("api/contracts", contract);
            return response.IsSuccessStatusCode;
        }
    }
}