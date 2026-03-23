using JobMarketPlace.Application.DTOs;

namespace JobMarketPlace.Application.Interfaces
{
    public interface IContractorService
    {
        Task<IReadOnlyList<ContractorResponse>> SearchAsync(string query, int page, int pageSize);
        Task<ContractorResponse?> GetByIdAsync(Guid id);
    }
}
