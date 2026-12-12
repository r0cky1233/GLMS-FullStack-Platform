using GlmsApi.Models;

namespace GlmsApi.Repositories
{
    public interface IServiceRequestRepository
    {
        Task<IEnumerable<ServiceRequest>> GetAllAsync();
        Task<IEnumerable<ServiceRequest>> GetAllWithDetailsAsync();
        Task<ServiceRequest?> GetByIdAsync(int id);
        Task<ServiceRequest> CreateAsync(ServiceRequest request);
        Task<bool> UpdateAsync(ServiceRequest request);
    }
}
