using JobMarketPlace.Domain.Entities;

namespace JobMarketPlace.Application.DTOs
{
    public record ContractorResponse(Guid Id, string Name, decimal Rating)
    {
        public static ContractorResponse FromEntity(Contractor c) =>
            new(c.Id, c.Name, c.Rating);
    }
}
