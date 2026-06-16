using System.Net.Http.Json;
using GLMSInfrastructure.Models;

namespace GLMSWeb.Services
{
    public class ServiceRequestsApiService
    {
        private readonly HttpClient _http;

        public ServiceRequestsApiService(HttpClient http)
        {
            _http = http;
        }

        // GET all service requests
        public async Task<List<ServiceRequest>> GetServiceRequests()
        {
            return await _http
                .GetFromJsonAsync<List<ServiceRequest>>("api/servicerequests")
                ?? new List<ServiceRequest>();
        }

        // GET single service request
        public async Task<ServiceRequest?> GetServiceRequest(int id)
        {
            return await _http
                .GetFromJsonAsync<ServiceRequest>($"api/servicerequests/{id}");
        }

        // CREATE service request
        public async Task<bool> CreateServiceRequest(ServiceRequest request)
        {
            var response = await _http.PostAsJsonAsync("api/servicerequests", request);
            return response.IsSuccessStatusCode;
        }

        // UPDATE service request
        public async Task<bool> UpdateServiceRequest(ServiceRequest request)
        {
            var response = await _http.PutAsJsonAsync(
                $"api/servicerequests/{request.Id}",
                request
            );

            return response.IsSuccessStatusCode;
        }

        // DELETE service request
        public async Task<bool> DeleteServiceRequest(int id)
        {
            var response = await _http.DeleteAsync($"api/servicerequests/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}