using GlmsApi.Models;
using GlmsApi.Repositories;

namespace GlmsApi.Services
{
    public class ServiceRequestService : IServiceRequestService
    {
        private readonly IServiceRequestRepository _requestRepo;
        private readonly IContractRepository _contractRepo;

        public ServiceRequestService(IServiceRequestRepository requestRepo, IContractRepository contractRepo)
        {
            _requestRepo = requestRepo;
            _contractRepo = contractRepo;
        }

        public async Task<IEnumerable<ServiceRequest>> GetAllWithDetailsAsync()
        {
            return await _requestRepo.GetAllWithDetailsAsync();
        }

        public async Task<ServiceRequest?> GetByIdAsync(int id)
        {
            return await _requestRepo.GetByIdAsync(id);
        }

        public async Task<(bool CanProceed, string ErrorMessage)> CreateRequestAsync(ServiceRequest request)
        {
            // Run your business rules on the backend logic layer
            var contract = await _contractRepo.GetByIdAsync(request.ContractId);

            if (contract == null)
                return (false, "The specified contract does not exist.");

            if (contract.Status.Equals("Expired", StringComparison.OrdinalIgnoreCase))
                return (false, "Cannot log a service request against an Expired contract.");

            if (contract.Status.Equals("On Hold", StringComparison.OrdinalIgnoreCase))
                return (false, "Cannot log a service request against a contract that is On Hold.");

            await _requestRepo.CreateAsync(request);
            return (true, string.Empty);
        }

        public async Task<bool> UpdateAsync(ServiceRequest request)
        {
            return await _requestRepo.UpdateAsync(request);
        }
    }
}
