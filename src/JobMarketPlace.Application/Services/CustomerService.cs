using JobMarketPlace.Application.DTOs;
using JobMarketPlace.Application.Interfaces;
using JobMarketPlace.Domain.Entities;

namespace JobMarketPlace.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<CustomerResponse> CreateAsync(CreateCustomerRequestDto request)
        {
            var customer = new Customer()
            {
                Id = Guid.NewGuid(),
                FirstName = request.FirstName,
                LastName = request.LastName
            };

            await _customerRepository.AddAsync(customer);

            return CustomerResponse.FromEntity(customer);
        }


        public async Task<IReadOnlyList<CustomerResponse>> SearchAsync(string query, int page, int pageSize)
        {
            if (Guid.TryParse(query, out var id))
            {
                var customer = await _customerRepository.GetByIdAsync(id);
                return customer is null
                    ? []
                    : [CustomerResponse.FromEntity(customer)];
            }

            var results = await _customerRepository.SearchAsync(query, page, pageSize);
            return results.Select(CustomerResponse.FromEntity).ToList();
        }

        public async Task<CustomerResponse?> GetByIdAsync(Guid id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            return customer is null ? null : CustomerResponse.FromEntity(customer);
        }
    }
}
