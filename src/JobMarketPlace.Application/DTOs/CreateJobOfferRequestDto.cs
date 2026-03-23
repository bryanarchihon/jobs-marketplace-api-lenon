namespace JobMarketPlace.Application.DTOs
{
    public class CreateJobOfferRequestDto
    {
        public Guid JobId { get; set; }
        public Guid ContractorId { get; set; }
        public double Price { get; set; }
    }
}
