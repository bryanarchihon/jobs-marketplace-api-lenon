namespace JobMarketPlace.Domain.Entities
{
    public class Job
    {
        public Guid Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime DueDate { get; set; }
        public double Budget { get; set; }
        public string Description { get; set; } = string.Empty;
        public Guid CustomerId { get; set; }
        public Guid? AcceptedOfferId { get; set; }
    }
}
