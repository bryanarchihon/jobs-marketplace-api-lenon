using JobMarketPlace.Domain.Enums;

namespace JobMarketPlace.Domain.Entities
{
    public class JobOffer
    {
        public Guid Id { get; set; }
        public Guid JobId { get; set; }
        public Guid ContractorId { get;set; }
        public double Price { get; set; }
        public DateTime CreatedDate { get; set; }
        public JobOfferStatusEnum Status { get; set; }
    }
}
