using JobMarketPlace.API.Authentication;
using JobMarketPlace.Application.DTOs;
using JobMarketPlace.Application.Interfaces;
using JobMarketPlace.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JobMarketPlace.API.Controllers
{
    [Route("api")]
    [ApiController]
    [RoleAuthorize(RoleEnum.Basic, RoleEnum.Admin)]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpPost("/v1/customers")]
        [RoleAuthorize(RoleEnum.Admin)]
        public async Task<IActionResult> Create([FromBody] CreateCustomerRequestDto request)
        {
            var job = await _customerService.CreateAsync(request);

            return Ok(job);
        }

        [HttpGet("/v1/customers")]
        public async Task<IActionResult> Search(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
        {
            if (string.IsNullOrWhiteSpace(search))
                return BadRequest(new { error = "The 'search' query parameter is required." });

            if (search.Length > 100)
                return BadRequest(new { error = "Search query must not exceed 100 characters." });

            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 1;
            if (pageSize > 100) pageSize = 100;

            var results = await _customerService.SearchAsync(search.Trim(), page, pageSize);
            return Ok(results);
        }

        [HttpGet("/v1/customers/{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var customer = await _customerService.GetByIdAsync(id);
            return customer is null ? NotFound() : Ok(customer);
        }
    }
}
