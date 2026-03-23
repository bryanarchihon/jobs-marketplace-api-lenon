using JobMarketPlace.Domain.Entities;

namespace JobMarketPlace.Application.DTOs
{
    public record CustomerResponse(
        Guid Id,
        string FirstName,
        string LastName)
    {
        public static CustomerResponse FromEntity(Customer c) =>
            new(c.Id, c.FirstName, c.LastName);
    }
}
