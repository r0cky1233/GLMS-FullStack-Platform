using System.Net;
using Xunit;
using GlmsApi.Models;

namespace GlmsApi.Tests.IntegrationTests
{
    public class ServiceRequestsIntegrationTests : TestBase, IClassFixture<ApiTestFactory>
    {
        public ServiceRequestsIntegrationTests(ApiTestFactory factory) : base(factory) { }

        // Helpers to set up the chain: client → contract → service request
        private async Task<int> CreateClientAsync()
        {
            var client = new Client { Name = "SR Test Client", Region = "WC", Contact = "0840000000" };
            var response = await Client.PostAsync("api/clients", ToJson(client));
            var created = await Deserialize<Client>(response);
            return created!.ClientId;
        }

        private async Task<int> CreateContractAsync(int clientId, string status = "Active")
        {
            var contract = new Contract
            {
                ClientId = clientId,
                Status = status,
                EndDate = status == "Active" ? DateTime.Now.AddYears(1) : DateTime.Now.AddDays(-30)
            };
            var response = await Client.PostAsync("api/contracts", ToJson(contract));
            var created = await Deserialize<Contract>(response);
            return created!.ContractId;
        }

        [Fact]
        public async Task GetServiceRequests_ReturnsOk()
        {
            await AuthenticateAsync();

            var response = await Client.GetAsync("api/servicerequests");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var json = await response.Content.ReadAsStringAsync();
            Assert.NotNull(json);
        }

        [Fact]
        public async Task CreateServiceRequest_OnActiveContract_ReturnsCreated()
        {
            await AuthenticateAsync();

            var clientId = await CreateClientAsync();
            var contractId = await CreateContractAsync(clientId, "Active");

            var sr = new ServiceRequest
            {
                ContractId = contractId,
                Description = "Routine maintenance check",
                Cost = 2500.00m,
                Status = "In Progress"
            };

            var response = await Client.PostAsync("api/servicerequests", ToJson(sr));

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task CreateThenReadServiceRequest_DataIntegrityCheck()
        {
            await AuthenticateAsync();

            var clientId = await CreateClientAsync();
            var contractId = await CreateContractAsync(clientId, "Active");

            var sr = new ServiceRequest
            {
                ContractId = contractId,
                Description = "Data integrity test request",
                Cost = 1000.00m,
                Status = "In Progress"
            };

            // Create
            var createResponse = await Client.PostAsync("api/servicerequests", ToJson(sr));
            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

            var created = await Deserialize<ServiceRequest>(createResponse);
            Assert.NotNull(created);
            Assert.True(created!.ServiceRequestId > 0);

            // Read back - verify the data matches
            var getResponse = await Client.GetAsync($"api/servicerequests/{created.ServiceRequestId}");
            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

            var fetched = await Deserialize<ServiceRequest>(getResponse);
            Assert.NotNull(fetched);
            Assert.Equal("Data integrity test request", fetched!.Description);
            Assert.Equal(1000.00m, fetched.Cost);
            Assert.Equal(contractId, fetched.ContractId);
        }

        [Fact]
        public async Task CreateServiceRequest_OnExpiredContract_ReturnsBadRequest()
        {
            await AuthenticateAsync();

            var clientId = await CreateClientAsync();
            var contractId = await CreateContractAsync(clientId, "Expired");

            var sr = new ServiceRequest
            {
                ContractId = contractId,
                Description = "Should not be allowed",
                Cost = 500.00m,
                Status = "In Progress"
            };

            // This should fail - business rule from Part 2 now enforced in the API
            var response = await Client.PostAsync("api/servicerequests", ToJson(sr));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task CreateServiceRequest_OnOnHoldContract_ReturnsBadRequest()
        {
            await AuthenticateAsync();

            var clientId = await CreateClientAsync();
            var contractId = await CreateContractAsync(clientId, "On Hold");

            var sr = new ServiceRequest
            {
                ContractId = contractId,
                Description = "This should also be blocked",
                Cost = 750.00m,
                Status = "In Progress"
            };

            var response = await Client.PostAsync("api/servicerequests", ToJson(sr));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task GetServiceRequest_NotFound_Returns404()
        {
            await AuthenticateAsync();

            var response = await Client.GetAsync("api/servicerequests/99999");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
