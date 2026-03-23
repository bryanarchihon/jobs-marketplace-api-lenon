using JobMarketPlace.Application.DTOs;

namespace JobMarketPlace.Application.Interfaces
{
    public interface ICustomerService
    {
        Task<IReadOnlyList<CustomerResponse>> SearchAsync(string query, int page, int pageSize);
        Task<CustomerResponse?> GetByIdAsync(Guid id);
        Task<CustomerResponse> CreateAsync(CreateCustomerRequestDto request);
    }
}
