using JobMarketPlace.Application.Interfaces;
using JobMarketPlace.Domain.Entities;
using System.Collections.Concurrent;

namespace JobMarketPlace.Infrastructure.Persistence.InMemory
{
    public class InMemoryJobRepository : IJobRepository
    {
        private readonly ConcurrentDictionary<Guid, Job> _store = new();

        public Task<Job?> GetByIdAsync(Guid id)
        {
            _store.TryGetValue(id, out var job);
            return Task.FromResult(job);
        }

        public Task<IReadOnlyList<Job>> GetAllAsync(int page, int pageSize)
        {
            var results = _store.Values
                .OrderByDescending(j => j.StartDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Task.FromResult<IReadOnlyList<Job>>(results);
        }

        public Task AddAsync(Job job)
        {
            _store.TryAdd(job.Id, job);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Job job)
        {
            _store[job.Id] = job;
            return Task.CompletedTask;
        }

        public Task<bool> DeleteAsync(Guid id)
        {
            return Task.FromResult(_store.TryRemove(id, out _));
        }

        public Task<bool> ExistsAsync(Guid id)
        {
            return Task.FromResult(_store.ContainsKey(id));
        }
    }
}
