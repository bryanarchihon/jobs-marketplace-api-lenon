using JobMarketPlace.Application.Interfaces;
using JobMarketPlace.Domain.Entities;

namespace JobMarketPlace.Infrastructure.Caching
{
    public class CachedContractorRepository : IContractorRepository
    {
        private readonly IContractorRepository _inner;
        private readonly ICache<Guid, Contractor> _cache;

        public CachedContractorRepository(IContractorRepository inner, ICache<Guid, Contractor> cache)
        {
            _inner = inner;
            _cache = cache;
        }

        public async Task<Contractor?> GetByIdAsync(Guid id)
        {
            if (_cache.TryGet(id, out var cached))
                return cached;

            var contractor = await _inner.GetByIdAsync(id);
            if (contractor is not null)
                _cache.Set(id, contractor);

            return contractor;
        }

        public Task<IReadOnlyList<Contractor>> SearchAsync(string query, int page, int pageSize)
        {
            return _inner.SearchAsync(query, page, pageSize);
        }

        public async Task AddAsync(Contractor contractor)
        {
            await _inner.AddAsync(contractor);
            _cache.Set(contractor.Id, contractor);
        }

        public Task<bool> ExistsAsync(Guid id)
        {
            if (_cache.TryGet(id, out _))
                return Task.FromResult(true);

            return _inner.ExistsAsync(id);
        }
    }
}
