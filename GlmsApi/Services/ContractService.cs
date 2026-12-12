using GlmsApi.Models;
using GlmsApi.Repositories;

namespace GlmsApi.Services
{
    public class ContractService : IContractService
    {
        private readonly IContractRepository _contractRepo;

        public ContractService(IContractRepository contractRepo)
        {
            _contractRepo = contractRepo;
        }

        public async Task<IEnumerable<Contract>> GetAllWithClientAsync()
        {
            return await _contractRepo.GetAllWithClientAsync();
        }

        public async Task<Contract?> GetByIdAsync(int id)
        {
            return await _contractRepo.GetByIdAsync(id);
        }

        public async Task<Contract> CreateAsync(Contract contract)
        {
            return await _contractRepo.CreateAsync(contract);
        }

        public async Task<bool> UpdateStatusAsync(int id, string status)
        {
            return await _contractRepo.UpdateStatusAsync(id, status);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _contractRepo.DeleteAsync(id);
        }
    }
}
