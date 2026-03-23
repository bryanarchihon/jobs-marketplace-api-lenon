using JobMarketPlace.Application.DTOs;

namespace JobMarketPlace.Application.Interfaces
{
    public interface IJobService
    {
        Task<JobResponse> CreateAsync(CreateJobRequestDto request);
        Task<JobResponse> GetByIdAsync(Guid id);
        Task<IReadOnlyList<JobResponse>> GetAllAsync(int page, int pageSize);
        Task<JobResponse> UpdateAsync(Guid id, UpdateJobRequestDto request);
        Task DeleteAsync(Guid id);
    }
}
