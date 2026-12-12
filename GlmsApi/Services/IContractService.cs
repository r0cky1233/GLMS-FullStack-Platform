using GlmsApi.Models;

namespace GlmsApi.Services
{
    public interface IContractService
    {
        Task<IEnumerable<Contract>> GetAllWithClientAsync();
        Task<Contract?> GetByIdAsync(int id);
        Task<Contract> CreateAsync(Contract contract);
        Task<bool> UpdateStatusAsync(int id, string status);
        Task<bool> DeleteAsync(int id);
    }
}