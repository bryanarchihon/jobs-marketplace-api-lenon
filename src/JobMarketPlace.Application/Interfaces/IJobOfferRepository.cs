using JobMarketPlace.Domain.Entities;

namespace JobMarketPlace.Application.Interfaces
{
    public interface IJobOfferRepository
    {
        Task<JobOffer?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<JobOffer>> GetByJobIdAsync(Guid jobId);
        Task AddAsync(JobOffer jobOffer);
        Task UpdateAsync(JobOffer jobOffer);
        Task<bool> DeleteAsync(Guid id);
        Task UpdateRangeAsync(IEnumerable<JobOffer> jobOffers);
    }
}
