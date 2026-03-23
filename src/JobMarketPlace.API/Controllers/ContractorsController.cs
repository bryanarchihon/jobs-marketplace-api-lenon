using JobMarketPlace.API.Authentication;
using JobMarketPlace.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobMarketPlace.API.Controllers
{
    [Route("api")]
    [ApiController]
    [RoleAuthorize(RoleEnum.Basic, RoleEnum.Admin)]
    public class ContractorsController : ControllerBase
    {
        private readonly IContractorService _contractorService;

        public ContractorsController(IContractorService contractorService)
        {
            _contractorService = contractorService;
        }

        [HttpGet("/v1/contractors")]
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

            var results = await _contractorService.SearchAsync(search.Trim(), page, pageSize);
            return Ok(results);
        }

        [HttpGet("/v1/contractors/{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var contractor = await _contractorService.GetByIdAsync(id);
            return contractor is null ? NotFound() : Ok(contractor);
        }
    }
}
