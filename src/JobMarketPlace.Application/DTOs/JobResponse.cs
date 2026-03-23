using JobMarketPlace.Domain.Entities;

namespace JobMarketPlace.Application.DTOs
{
    public record JobResponse(
        Guid Id,
        DateTime StartDate,
        DateTime DueDate,
        double Budget,
        string Description,
        Guid CustomerId,
        Guid? AcceptedOfferId)
    {
        public static JobResponse FromEntity(Job j) =>
                new (j.Id, j.StartDate, j.DueDate, j.Budget, j.Description, j.CustomerId, j.AcceptedOfferId);
    }
}
