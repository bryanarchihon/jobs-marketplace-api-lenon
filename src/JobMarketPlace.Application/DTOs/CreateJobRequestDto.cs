namespace JobMarketPlace.Application.DTOs
{
    public class CreateJobRequestDto
    {
        public DateTime StartDate { get; set; }
        public DateTime DueDate { get; set; }
        public double Budget { get; set; }
        public string Description { get; set; } = string.Empty;
        public Guid CustomerId { get; set; }
    }
}
