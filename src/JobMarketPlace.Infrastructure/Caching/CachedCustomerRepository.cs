using JobMarketPlace.Application.Interfaces;
using JobMarketPlace.Domain.Entities;

namespace JobMarketPlace.Infrastructure.Caching
{
    public class CachedCustomerRepository : ICustomerRepository
    {
        private readonly ICustomerRepository _inner;
        private readonly ICache<Guid, Customer> _cache;

        public CachedCustomerRepository(ICustomerRepository inner, ICache<Guid, Customer> cache)
        {
            _inner = inner;
            _cache = cache;
        }

        public async Task<Customer?> GetByIdAsync(Guid id)
        {
            if (_cache.TryGet(id, out var cached))
                return cached;

            var customer = await _inner.GetByIdAsync(id);
            if (customer is not null)
                _cache.Set(id, customer);

            return customer;
        }

        public Task<IReadOnlyList<Customer>> SearchAsync(string query, int page, int pageSize)
        {
            // Search always hits the store — caching individual search results adds complexity with little benefit
            return _inner.SearchAsync(query, page, pageSize);
        }

        public async Task AddAsync(Customer customer)
        {
            await _inner.AddAsync(customer);
            _cache.Set(customer.Id, customer);
        }

        public Task<bool> ExistsAsync(Guid id)
        {
            if (_cache.TryGet(id, out _))
                return Task.FromResult(true);

            return _inner.ExistsAsync(id);
        }
    }
}
