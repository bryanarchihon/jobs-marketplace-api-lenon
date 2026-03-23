using FluentValidation;
using JobMarketPlace.Application.DTOs;

namespace Marketplace.Application.Validators;

public class CreateJobOfferValidator : AbstractValidator<CreateJobOfferRequestDto>
{
    public CreateJobOfferValidator()
    {
        RuleFor(x => x.JobId)
            .NotEmpty().WithMessage("Job ID is required.");

        RuleFor(x => x.ContractorId)
            .NotEmpty().WithMessage("Contractor ID is required.");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("Price must be greater than zero.");
    }
}
