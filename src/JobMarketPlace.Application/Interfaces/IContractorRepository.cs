using JobMarketPlace.Domain.Entities;

namespace JobMarketPlace.Application.Interfaces
{
    public interface IContractorRepository
    {
        Task<Contractor?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<Contractor>> SearchAsync(string query, int page, int pageSize);
        Task AddAsync(Contractor contractor);
        Task<bool> ExistsAsync(Guid id);
    }
}
