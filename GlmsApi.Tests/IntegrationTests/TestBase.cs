using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace GlmsApi.Tests.IntegrationTests
{
    // Base class with shared helper methods so we don't repeat ourselves in every test class
    public abstract class TestBase
    {
        protected readonly HttpClient Client;
        protected readonly JsonSerializerOptions JsonOpts = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        protected TestBase(ApiTestFactory factory)
        {
            Client = factory.CreateClient();
        }

        protected StringContent ToJson<T>(T obj)
        {
            return new StringContent(
                JsonSerializer.Serialize(obj),
                Encoding.UTF8,
                "application/json");
        }

        protected async Task AuthenticateAsync()
        {
            var login = new { Username = "admin", Password = "admin123" };
            var response = await Client.PostAsync("api/auth/login", ToJson(login));

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(json);
            var token = result.GetProperty("token").GetString();

            Client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        protected async Task<T?> Deserialize<T>(HttpResponseMessage response)
        {
            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(json, JsonOpts);
        }
    }
}
