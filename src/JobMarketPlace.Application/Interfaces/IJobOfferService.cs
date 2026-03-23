using JobMarketPlace.Application.DTOs;

namespace JobMarketPlace.Application.Interfaces
{
    public interface IJobOfferService
    {
        Task<JobOfferResponse> CreateAsync(CreateJobOfferRequestDto request);
        Task<JobOfferResponse> GetByIdAsync(Guid id);
        Task<IReadOnlyList<JobOfferResponse>> GetByJobIdAsync(Guid jobId);
        Task<JobOfferResponse> AcceptAsync(Guid offerId);
        Task DeleteAsync(Guid id);
    }
}
