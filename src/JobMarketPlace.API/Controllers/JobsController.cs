using FluentValidation;
using JobMarketPlace.Application.DTOs;
using JobMarketPlace.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace JobMarketPlace.API.Controllers
{
    [Route("api")]
    [ApiController]
    public class JobsController : ControllerBase
    {
        private readonly IJobService _jobService;
        private readonly IValidator<CreateJobRequestDto> _validator;

        public JobsController(IJobService jobService,
                IValidator<CreateJobRequestDto> validator)
        {
            _jobService = jobService;
            _validator = validator;
        }


        [HttpPost("/v1/jobs")]
        
        public async Task<IActionResult> Create([FromBody] CreateJobRequestDto request)
        {
            var validation = await _validator.ValidateAsync(request);
            if (!validation.IsValid)
                return BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var job = await _jobService.CreateAsync(request);

            return Ok(job);
        }

        [HttpGet("/v1/jobs")]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 1;
            if (pageSize > 100) pageSize = 100;

            var jobs = await _jobService.GetAllAsync(page, pageSize);
            return Ok(jobs);
        }

        [HttpGet("/v1/jobs/{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var job = await _jobService.GetByIdAsync(id);
            return Ok(job);
        }

        [HttpPut("/v1/jobs/{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateJobRequestDto request)
        {
            var job = await _jobService.UpdateAsync(id, request);
            return Ok(job);
        }

        [HttpDelete("/v1/jobs/{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _jobService.DeleteAsync(id);
            return NoContent();
        }
    }
}
