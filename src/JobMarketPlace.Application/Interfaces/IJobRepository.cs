using JobMarketPlace.Domain.Entities;

namespace JobMarketPlace.Application.Interfaces
{
    public interface IJobRepository
    {
        Task<Job?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<Job>> GetAllAsync(int page, int pageSize);
        Task AddAsync(Job job);
        Task UpdateAsync(Job job);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
    }
}
