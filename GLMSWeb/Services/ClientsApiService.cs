using System.Net.Http.Json;
using GLMSInfrastructure.Models;

namespace GLMSWeb.Services
{
    public class ClientsApiService
    {
        private readonly HttpClient _http;

        public ClientsApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Client>> GetClients()
        {
            return await _http.GetFromJsonAsync<List<Client>>("api/clients")
                   ?? new List<Client>();
        }

        public async Task<Client?> GetClient(int id)
        {
            return await _http.GetFromJsonAsync<Client>($"api/clients/{id}");
        }

        public async Task<bool> CreateClient(Client client)
        {
            var response = await _http.PostAsJsonAsync("api/clients", client);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateClient(Client client)
        {
            var response = await _http.PutAsJsonAsync($"api/clients/{client.Id}", client);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteClient(int id)
        {
            var response = await _http.DeleteAsync($"api/clients/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}