using FluentValidation;
using JobMarketPlace.Application.DTOs;
using JobMarketPlace.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace JobMarketPlace.API.Controllers
{
    [Route("api")]
    [ApiController]
    public class JobOffersController : ControllerBase
    {
        private readonly IJobOfferService _jobOfferService;
        private readonly IValidator<CreateJobOfferRequestDto> _validator;

        public JobOffersController(
            IJobOfferService jobOfferService,
            IValidator<CreateJobOfferRequestDto> validator)
        {
            _jobOfferService = jobOfferService;
            _validator = validator;
        }

        [HttpGet("/v1/joboffer")]
        public async Task<IActionResult> GetByJobId([FromQuery] Guid jobId)
        {
            if (jobId == Guid.Empty)
                return BadRequest(new { error = "The 'jobId' query parameter is required." });

            var offers = await _jobOfferService.GetByJobIdAsync(jobId);
            return Ok(offers);
        }

        [HttpGet("/v1/joboffer/{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var offer = await _jobOfferService.GetByIdAsync(id);
            return Ok(offer);
        }

        [HttpPost("/v1/joboffer")]
        public async Task<IActionResult> Create([FromBody] CreateJobOfferRequestDto request)
        {
            var validation = await _validator.ValidateAsync(request);
            if (!validation.IsValid)
                return BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var offer = await _jobOfferService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = offer.Id }, offer);
        }

        [HttpPut("/v1/joboffer/{id:guid}/accept")]
        public async Task<IActionResult> Accept(Guid id)
        {
            var offer = await _jobOfferService.AcceptAsync(id);
            return Ok(offer);
        }

        [HttpDelete("/v1/joboffer/{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _jobOfferService.DeleteAsync(id);
            return NoContent();
        }
    }
}
