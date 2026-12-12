using ST10448759PROG3AP2.Models;

namespace ST10448759PROG3AP2.Services
{
    public interface IApiService
    {
        Task<string?> LoginAsync(string username, string password);

        Task<List<Client>> GetClientsAsync();
        Task<Client?> GetClientByIdAsync(int id);
        Task<bool> CreateClientAsync(Client client);
        Task<bool> UpdateClientAsync(Client client);

        Task<List<Contract>> GetContractsAsync(string? statusFilter = null);
        Task<Contract?> GetContractByIdAsync(int id);
        Task<bool> CreateContractAsync(Contract contract);
        Task<bool> UpdateContractStatusAsync(int id, string status);

        Task<List<ServiceRequest>> GetServiceRequestsAsync();
        Task<ServiceRequest?> GetServiceRequestByIdAsync(int id);
        Task<(bool success, string message)> CreateServiceRequestAsync(ServiceRequest request);
    }
}
