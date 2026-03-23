namespace JobMarketPlace.Domain.Entities
{
    public class Contractor
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Rating { get; set; }
    }
}
