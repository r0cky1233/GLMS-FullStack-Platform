using System.Net;
using Xunit;
using GlmsApi.Models;

namespace GlmsApi.Tests.IntegrationTests
{
    public class ClientsIntegrationTests : TestBase, IClassFixture<ApiTestFactory>
    {
        public ClientsIntegrationTests(ApiTestFactory factory) : base(factory) { }

        [Fact]
        public async Task GetClients_ReturnsOkAndList()
        {
            await AuthenticateAsync();

            var response = await Client.GetAsync("api/clients");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var json = await response.Content.ReadAsStringAsync();
            Assert.NotNull(json);
        }

        [Fact]
        public async Task CreateClient_ReturnsCreated()
        {
            await AuthenticateAsync();

            var newClient = new Client
            {
                Name = "Test Client",
                Region = "Gauteng",
                Contact = "0821234567"
            };

            var response = await Client.PostAsync("api/clients", ToJson(newClient));

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task CreateThenGetClient_DataIntegrityCheck()
        {
            await AuthenticateAsync();

            // Create
            var newClient = new Client
            {
                Name = "Rishabh Test",
                Region = "KZN",
                Contact = "0831111111"
            };

            var createResponse = await Client.PostAsync("api/clients", ToJson(newClient));
            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

            var created = await Deserialize<Client>(createResponse);
            Assert.NotNull(created);
            Assert.True(created!.ClientId > 0);

            // Read back
            var getResponse = await Client.GetAsync($"api/clients/{created.ClientId}");
            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

            var fetched = await Deserialize<Client>(getResponse);
            Assert.NotNull(fetched);
            Assert.Equal("Rishabh Test", fetched!.Name);
            Assert.Equal("KZN", fetched.Region);
        }

        [Fact]
        public async Task GetClient_NotFound_Returns404()
        {
            await AuthenticateAsync();

            var response = await Client.GetAsync("api/clients/99999");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task GetClients_WithoutToken_Returns401()
        {
            // No auth - should be blocked
            var response = await Client.GetAsync("api/clients");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}
