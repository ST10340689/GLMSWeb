using System.Net.Http.Json;
using GLMSInfrastructure.DTOs;
using Xunit;

namespace GLMSTests
{
    public class ServiceRequestsApiTests : IClassFixture<ApiTestFactory>
    {
        private readonly HttpClient _client;

        public ServiceRequestsApiTests(ApiTestFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetServiceRequests_Should_Return_OK()
        {
            var response = await _client.GetAsync("/api/servicerequests");

            Assert.True(response.IsSuccessStatusCode);
        }

        [Fact]
        public async Task Create_And_Get_ServiceRequest_Should_Match()
        {
            var request = new ServiceRequestDto
            {
                ContractId = 1,
                Description = "Integration Test Request",
                CostUSD = 100,
                CostZAR = 1850,
                ExchangeRate = 18.5m
            };

            var postResponse = await _client.PostAsJsonAsync("/api/servicerequests", request);
            postResponse.EnsureSuccessStatusCode();

            var created = await postResponse.Content.ReadFromJsonAsync<ServiceRequestDto>();

            var getResponse = await _client.GetAsync($"/api/servicerequests/{created.Id}");
            getResponse.EnsureSuccessStatusCode();

            var fetched = await getResponse.Content.ReadFromJsonAsync<ServiceRequestDto>();

            Assert.Equal(request.Description, fetched.Description);
            Assert.Equal(request.CostUSD, fetched.CostUSD);
        }

        [Fact]
        public async Task CreateServiceRequest_Should_Return_Success()
        {
            var request = new ServiceRequestDto
            {
                ContractId = 1, // must exist
                Description = "Integration Test Request",
                CostUSD = 100,
                CostZAR = 1850,
                ExchangeRate = 18.5m
            };

            var response = await _client.PostAsJsonAsync("/api/servicerequests", request);

            Assert.True(response.IsSuccessStatusCode);
        }
    }
}