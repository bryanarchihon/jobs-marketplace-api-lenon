using JobMarketPlace.Application.Interfaces;
using JobMarketPlace.Domain.Entities;
using System.Collections.Concurrent;

namespace JobMarketPlace.Infrastructure.Persistence.InMemory
{
    public class InMemoryContractorRepository : IContractorRepository
    {
        private readonly ConcurrentDictionary<Guid, Contractor> _store = new();

        public InMemoryContractorRepository()
        {

        }

        public Task<Contractor?> GetByIdAsync(Guid id)
        {
            _store.TryGetValue(id, out var contractor);
            return Task.FromResult(contractor);
        }

        public Task<IReadOnlyList<Contractor>> SearchAsync(string query, int page, int pageSize)
        {
            var results = _store.Values
                .Where(c => c.Name.StartsWith(query, StringComparison.OrdinalIgnoreCase))
                .OrderBy(c => c.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Task.FromResult<IReadOnlyList<Contractor>>(results);
        }

        public Task AddAsync(Contractor contractor)
        {
            _store.TryAdd(contractor.Id, contractor);
            return Task.CompletedTask;
        }

        public Task<bool> ExistsAsync(Guid id)
        {
            return Task.FromResult(_store.ContainsKey(id));
        }
    }
}
