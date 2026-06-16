using GLMSInfrastructure.DTOs;
using System.Net.Http.Json;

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
            return await _http.GetFromJsonAsync<List<ContractDto>>("api/contracts")
                   ?? new List<ContractDto>();
        }

        public async Task<bool> CreateContract(ContractDto contract)
        {
            var response = await _http.PostAsJsonAsync("api/contracts", contract);
            return response.IsSuccessStatusCode;
        }
    }
}