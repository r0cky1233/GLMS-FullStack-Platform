using GlmsApi.Models;

namespace GlmsApi.Services
{
    public interface IServiceRequestService
    {
        Task<IEnumerable<ServiceRequest>> GetAllWithDetailsAsync();
        Task<ServiceRequest?> GetByIdAsync(int id);
        Task<(bool CanProceed, string ErrorMessage)> CreateRequestAsync(ServiceRequest request);
        Task<bool> UpdateAsync(ServiceRequest request);
    }
}
