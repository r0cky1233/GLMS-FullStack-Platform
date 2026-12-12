using System.Net;
using Xunit;

namespace GlmsApi.Tests.IntegrationTests
{
    public class AuthIntegrationTests : TestBase, IClassFixture<ApiTestFactory>
    {
        public AuthIntegrationTests(ApiTestFactory factory) : base(factory) { }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsToken()
        {
            var login = new { Username = "admin", Password = "admin123" };
            var response = await Client.PostAsync("api/auth/login", ToJson(login));

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var json = await response.Content.ReadAsStringAsync();
            Assert.Contains("token", json);
        }

        [Fact]
        public async Task Login_WrongPassword_ReturnsUnauthorized()
        {
            var login = new { Username = "admin", Password = "wrongpassword" };
            var response = await Client.PostAsync("api/auth/login", ToJson(login));

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task AccessProtectedEndpoint_WithoutToken_ReturnsUnauthorized()
        {
            // No auth header - should be rejected
            var response = await Client.GetAsync("api/contracts");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task AccessProtectedEndpoint_WithValidToken_ReturnsOk()
        {
            await AuthenticateAsync();

            var response = await Client.GetAsync("api/contracts");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}
