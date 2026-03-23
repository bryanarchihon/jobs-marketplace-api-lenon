using JobMarketPlace.Application.Interfaces;
using JobMarketPlace.Domain.Entities;
using System.Collections.Concurrent;

namespace JobMarketPlace.Infrastructure.Persistence.InMemory
{
    public class InMemoryJobOfferRepository : IJobOfferRepository
    {
        private readonly ConcurrentDictionary<Guid, JobOffer> _store = new();

        public InMemoryJobOfferRepository()
        {

        }

        public Task<JobOffer?> GetByIdAsync(Guid id)
        {
            _store.TryGetValue(id, out var offer);
            return Task.FromResult(offer);
        }

        public Task<IReadOnlyList<JobOffer>> GetByJobIdAsync(Guid jobId)
        {
            var results = _store.Values
                .Where(o => o.JobId == jobId)
                .OrderByDescending(o => o.CreatedDate)
                .ToList();

            return Task.FromResult<IReadOnlyList<JobOffer>>(results);
        }

        public Task AddAsync(JobOffer jobOffer)
        {
            _store.TryAdd(jobOffer.Id, jobOffer);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(JobOffer jobOffer)
        {
            _store[jobOffer.Id] = jobOffer;
            return Task.CompletedTask;
        }

        public Task<bool> DeleteAsync(Guid id)
        {
            return Task.FromResult(_store.TryRemove(id, out _));
        }

        public Task UpdateRangeAsync(IEnumerable<JobOffer> jobOffers)
        {
            foreach (var offer in jobOffers)
                _store[offer.Id] = offer;

            return Task.CompletedTask;
        }
    }
}
