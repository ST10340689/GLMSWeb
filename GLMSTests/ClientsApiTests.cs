using System.Net.Http.Json;
using GLMSInfrastructure.DTOs;
using Xunit;

namespace GLMSTests
{
    public class ClientsApiTests : IClassFixture<ApiTestFactory>
    {
        private readonly HttpClient _client;

        public ClientsApiTests(ApiTestFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetClients_Should_Return_OK()
        {
            var response = await _client.GetAsync("/api/clients");

            Assert.True(response.IsSuccessStatusCode);
        }

        [Fact]
        public async Task Create_And_Get_Contract_Should_Match()
        {
            var contract = new ContractDto
            {
                ClientId = 1,
                StartDate = System.DateTime.UtcNow,
                EndDate = System.DateTime.UtcNow.AddDays(30),
                ServiceLevel = "Premium",
                Status = 0,
                SignedAgreementPath = ""
            };

            var postResponse = await _client.PostAsJsonAsync("/api/contracts", contract);
            postResponse.EnsureSuccessStatusCode();

            var created = await postResponse.Content.ReadFromJsonAsync<ContractDto>();

            var getResponse = await _client.GetAsync($"/api/contracts/{created.Id}");
            getResponse.EnsureSuccessStatusCode();

            var fetched = await getResponse.Content.ReadFromJsonAsync<ContractDto>();

            Assert.Equal(contract.ServiceLevel, fetched.ServiceLevel);
            Assert.Equal(contract.ClientId, fetched.ClientId);
        }

        [Fact]
        public async Task CreateClient_Should_Return_Success()
        {
            var client = new ClientDto
            {
                Name = "Test Client",
                ContactDetails = "test@mail.com",
                Region = "EU"
            };

            var response = await _client.PostAsJsonAsync("/api/clients", client);

            Assert.True(response.IsSuccessStatusCode);
        }
    }
}