using System.Net;
using Xunit;
using GlmsApi.Models;

namespace GlmsApi.Tests.IntegrationTests
{
    public class ContractsIntegrationTests : TestBase, IClassFixture<ApiTestFactory>
    {
        public ContractsIntegrationTests(ApiTestFactory factory) : base(factory) { }

        // Helper - creates a client and returns its ID
        private async Task<int> CreateTestClientAsync()
        {
            var client = new Client { Name = "Contract Test Client", Region = "GP", Contact = "0829999999" };
            var response = await Client.PostAsync("api/clients", ToJson(client));
            var created = await Deserialize<Client>(response);
            return created!.ClientId;
        }

        [Fact]
        public async Task GetContracts_ReturnsOk()
        {
            await AuthenticateAsync();

            var response = await Client.GetAsync("api/contracts");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var json = await response.Content.ReadAsStringAsync();
            Assert.NotNull(json);
        }

        [Fact]
        public async Task CreateContract_ReturnsCreated()
        {
            await AuthenticateAsync();
            var clientId = await CreateTestClientAsync();

            var contract = new Contract
            {
                ClientId = clientId,
                Status = "Active",
                EndDate = DateTime.Now.AddYears(2)
            };

            var response = await Client.PostAsync("api/contracts", ToJson(contract));

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task CreateThenReadContract_DataIntegrityCheck()
        {
            await AuthenticateAsync();
            var clientId = await CreateTestClientAsync();

            var contract = new Contract
            {
                ClientId = clientId,
                Status = "Active",
                EndDate = new DateTime(2030, 12, 31)
            };

            // Create
            var createResponse = await Client.PostAsync("api/contracts", ToJson(contract));
            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

            var created = await Deserialize<Contract>(createResponse);
            Assert.NotNull(created);
            Assert.True(created!.ContractId > 0);

            // Read back
            var getResponse = await Client.GetAsync($"api/contracts/{created.ContractId}");
            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

            var fetched = await Deserialize<Contract>(getResponse);
            Assert.NotNull(fetched);
            Assert.Equal("Active", fetched!.Status);
            Assert.Equal(clientId, fetched.ClientId);
        }

        [Fact]
        public async Task UpdateContractStatus_ToExpired_ReturnsOk()
        {
            await AuthenticateAsync();
            var clientId = await CreateTestClientAsync();

            var contract = new Contract { ClientId = clientId, Status = "Active", EndDate = DateTime.Now.AddYears(1) };
            var createResponse = await Client.PostAsync("api/contracts", ToJson(contract));
            var created = await Deserialize<Contract>(createResponse);

            // PATCH the status
            var patchResponse = await Client.PatchAsync(
                $"api/contracts/{created!.ContractId}/status",
                ToJson("Expired"));

            Assert.Equal(HttpStatusCode.OK, patchResponse.StatusCode);
        }

        [Fact]
        public async Task GetContracts_WithStatusFilter_ReturnsFiltered()
        {
            await AuthenticateAsync();
            var clientId = await CreateTestClientAsync();

            // Create one active and one expired
            await Client.PostAsync("api/contracts", ToJson(new Contract { ClientId = clientId, Status = "Active", EndDate = DateTime.Now.AddYears(1) }));
            await Client.PostAsync("api/contracts", ToJson(new Contract { ClientId = clientId, Status = "Expired", EndDate = DateTime.Now.AddDays(-1) }));

            var response = await Client.GetAsync("api/contracts?status=Active");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var contracts = await Deserialize<List<Contract>>(response);
            Assert.NotNull(contracts);
            Assert.All(contracts!, c => Assert.Equal("Active", c.Status));
        }
    }
}
