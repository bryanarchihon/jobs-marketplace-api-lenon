using JobMarketPlace.Domain.Entities;
using JobMarketPlace.Domain.Enums;

namespace JobMarketPlace.Application.DTOs
{
    public record JobOfferResponse(
        Guid Id,
        Guid JobId,
        Guid ContractorId,
        double Price,
        DateTime CreatedAt,
        JobOfferStatusEnum Status)
    {
        public static JobOfferResponse FromEntity(JobOffer o) =>
            new(o.Id, o.JobId, o.ContractorId, o.Price, o.CreatedDate, o.Status);
    }
}
