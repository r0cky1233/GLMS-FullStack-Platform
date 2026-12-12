using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using ST10448759PROG3AP2.Models;

namespace ST10448759PROG3AP2.Services
{
    public class ApiService : IApiService
    {
        private readonly HttpClient _http;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly JsonSerializerOptions _jsonOpts = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        public ApiService(HttpClient http, IHttpContextAccessor httpContextAccessor)
        {
            _http = http;
            _httpContextAccessor = httpContextAccessor;
        }

        // Pull the stored JWT out of session and attach it to the outgoing request
        private void SetAuthHeader()
        {
            var token = _httpContextAccessor.HttpContext?.Session.GetString("JwtToken");
            if (!string.IsNullOrEmpty(token))
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        private StringContent ToJson<T>(T obj)
        {
            return new StringContent(JsonSerializer.Serialize(obj), Encoding.UTF8, "application/json");
        }

        // ── Auth ──────────────────────────────────────────────────────────────

        public async Task<string?> LoginAsync(string username, string password)
        {
            var payload = new { Username = username, Password = password };
            var response = await _http.PostAsync("api/auth/login", ToJson(payload));
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(json);
            return result.GetProperty("token").GetString();
        }

        // ── Clients ───────────────────────────────────────────────────────────

        public async Task<List<Client>> GetClientsAsync()
        {
            SetAuthHeader();
            var response = await _http.GetAsync("api/clients");
            if (!response.IsSuccessStatusCode) return new List<Client>();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Client>>(json, _jsonOpts) ?? new List<Client>();
        }

        public async Task<Client?> GetClientByIdAsync(int id)
        {
            SetAuthHeader();
            var response = await _http.GetAsync($"api/clients/{id}");
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Client>(json, _jsonOpts);
        }

        public async Task<bool> CreateClientAsync(Client client)
        {
            SetAuthHeader();
            var response = await _http.PostAsync("api/clients", ToJson(client));
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateClientAsync(Client client)
        {
            SetAuthHeader();
            var response = await _http.PutAsync($"api/clients/{client.ClientId}", ToJson(client));
            return response.IsSuccessStatusCode;
        }

        // ── Contracts ─────────────────────────────────────────────────────────

        public async Task<List<Contract>> GetContractsAsync(string? statusFilter = null)
        {
            SetAuthHeader();
            var url = string.IsNullOrWhiteSpace(statusFilter)
                ? "api/contracts"
                : $"api/contracts?status={Uri.EscapeDataString(statusFilter)}";

            var response = await _http.GetAsync(url);
            if (!response.IsSuccessStatusCode) return new List<Contract>();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Contract>>(json, _jsonOpts) ?? new List<Contract>();
        }

        public async Task<Contract?> GetContractByIdAsync(int id)
        {
            SetAuthHeader();
            var response = await _http.GetAsync($"api/contracts/{id}");
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Contract>(json, _jsonOpts);
        }

        public async Task<bool> CreateContractAsync(Contract contract)
        {
            SetAuthHeader();
            var response = await _http.PostAsync("api/contracts", ToJson(contract));
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateContractStatusAsync(int id, string status)
        {
            SetAuthHeader();
            var response = await _http.PatchAsync($"api/contracts/{id}/status", ToJson(status));
            return response.IsSuccessStatusCode;
        }

        // ── Service Requests ─────────────────────────────────────────────────

        public async Task<List<ServiceRequest>> GetServiceRequestsAsync()
        {
            SetAuthHeader();
            var response = await _http.GetAsync("api/servicerequests");
            if (!response.IsSuccessStatusCode) return new List<ServiceRequest>();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<ServiceRequest>>(json, _jsonOpts) ?? new List<ServiceRequest>();
        }

        public async Task<ServiceRequest?> GetServiceRequestByIdAsync(int id)
        {
            SetAuthHeader();
            var response = await _http.GetAsync($"api/servicerequests/{id}");
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ServiceRequest>(json, _jsonOpts);
        }

        public async Task<(bool success, string message)> CreateServiceRequestAsync(ServiceRequest request)
        {
            SetAuthHeader();
            var response = await _http.PostAsync("api/servicerequests", ToJson(request));

            if (response.IsSuccessStatusCode) return (true, string.Empty);

            // Try to pull the error message out of the API response body
            try
            {
                var json = await response.Content.ReadAsStringAsync();
                var err = JsonSerializer.Deserialize<JsonElement>(json);
                var msg = err.GetProperty("message").GetString() ?? "Something went wrong.";
                return (false, msg);
            }
            catch
            {
                return (false, "An unexpected error occurred.");
            }
        }
    }
}
