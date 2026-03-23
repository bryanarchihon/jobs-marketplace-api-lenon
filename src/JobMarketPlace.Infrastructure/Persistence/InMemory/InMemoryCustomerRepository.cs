using JobMarketPlace.Application.Interfaces;
using JobMarketPlace.Domain.Entities;
using System.Collections.Concurrent;

namespace JobMarketPlace.Infrastructure.Persistence.InMemory
{
    public class InMemoryCustomerRepository : ICustomerRepository
    {
        private readonly ConcurrentDictionary<Guid, Customer> _store = new();

        public Task AddAsync(Customer customer)
        {
            _store.TryAdd(customer.Id, customer);
            return Task.CompletedTask;
        }

        public Task<bool> ExistsAsync(Guid id)
        {
            return Task.FromResult(_store.ContainsKey(id));
        }

        public Task<Customer?> GetByIdAsync(Guid id)
        {
            _store.TryGetValue(id, out var customer);
            return Task.FromResult(customer);
        }

        public Task<IReadOnlyList<Customer>> SearchAsync(string query, int page, int pageSize)
        {
            var results = _store.Values
                .Where(x => x.LastName.StartsWith(query, StringComparison.OrdinalIgnoreCase)
                         || x.FirstName.StartsWith(query, StringComparison.OrdinalIgnoreCase))
                .OrderBy(o => o.LastName)
                .ThenBy(o => o.FirstName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Task.FromResult<IReadOnlyList<Customer>>(results);
        }
    }
}
