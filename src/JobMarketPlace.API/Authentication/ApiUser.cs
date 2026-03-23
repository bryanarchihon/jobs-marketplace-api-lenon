namespace JobMarketPlace.API.Authentication
{
    public class ApiUser
    {
        public Guid CustomerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public RoleEnum Role { get; set; }
    }
}
