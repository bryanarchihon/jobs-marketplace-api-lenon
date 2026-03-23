using JobMarketPlace.Application.DTOs;
using JobMarketPlace.Application.Interfaces;

namespace JobMarketPlace.Application.Services
{
    public class ContractorService : IContractorService
    {
        private readonly IContractorRepository _repository;

        public ContractorService(IContractorRepository repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<ContractorResponse>> SearchAsync(string query, int page, int pageSize)
        {
            if (Guid.TryParse(query, out var id))
            {
                var contractor = await _repository.GetByIdAsync(id);
                return contractor is null
                    ? []
                    : [ContractorResponse.FromEntity(contractor)];
            }

            var results = await _repository.SearchAsync(query, page, pageSize);
            return results.Select(ContractorResponse.FromEntity).ToList();
        }

        public async Task<ContractorResponse?> GetByIdAsync(Guid id)
        {
            var contractor = await _repository.GetByIdAsync(id);
            return contractor is null ? null : ContractorResponse.FromEntity(contractor);
        }
    }
}
