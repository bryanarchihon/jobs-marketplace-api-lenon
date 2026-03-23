using JobMarketPlace.Domain.Entities;

namespace JobMarketPlace.Application.Interfaces
{
    public interface ICustomerRepository
    {
        Task<Customer?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<Customer>> SearchAsync(string query, int page, int pageSize);
        Task AddAsync(Customer customer);
        Task<bool> ExistsAsync(Guid id);
    }
}
