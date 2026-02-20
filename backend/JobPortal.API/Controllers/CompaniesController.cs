using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using JobPortal.Application.DTOs.Company;
using JobPortal.Application.Interfaces;

namespace JobPortal.API.Controllers
{
    [Route("api/companies")]
    [ApiController]
    public class CompaniesController : ControllerBase
    {
        private readonly ICompanyService _companyService;

        public CompaniesController(ICompanyService companyService)
        {
            _companyService = companyService;
        }

        [HttpGet("profile")]
        [Authorize(Roles = "COMPANY")]
        public async Task<IActionResult> GetProfile()
        {
            var companyId = GetCompanyId();
            if (companyId == Guid.Empty) return Unauthorized();

            var company = await _companyService.GetCompanyProfileAsync(companyId);
            if (company == null) return NotFound(new { success = false, message = "Company not found" });

            return Ok(new { success = true, data = company });
        }

        [HttpPut("profile")]
        [Authorize(Roles = "COMPANY")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateCompanyDto dto)
        {
            var companyId = GetCompanyId();
            if (companyId == Guid.Empty) return Unauthorized();

            var updatedCompany = await _companyService.UpdateCompanyProfileAsync(companyId, dto);
            if (updatedCompany == null) return NotFound(new { success = false, message = "Company not found" });

            return Ok(new { success = true, data = updatedCompany });
        }

        [HttpPost("logo")]
        [HttpPost("upload-logo")]
        [Authorize(Roles = "COMPANY")]
        public async Task<IActionResult> UploadLogo([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { success = false, message = "Please upload a file" });

            var companyId = GetCompanyId();
            if (companyId == Guid.Empty) return Unauthorized();

            try
            {
                var company = await _companyService.UploadLogoAsync(companyId, file);
                return Ok(new
                {
                    success = true,
                    message = "Logo uploaded successfully",
                    data = company
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpGet("dashboard/stats")]
        [Authorize(Roles = "COMPANY")]
        public async Task<IActionResult> GetDashboardStats()
        {
            var companyId = GetCompanyId();
            if (companyId == Guid.Empty) return Unauthorized();

            var stats = await _companyService.GetDashboardStatsAsync(companyId);
            return Ok(new { success = true, data = stats });
        }

        [HttpGet("{slug}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetCompanyBySlug(string slug)
        {
            var company = await _companyService.GetCompanyBySlugAsync(slug);
            if (company == null) return NotFound(new { success = false, message = "Company not found" });

            return Ok(new { success = true, data = company });
        }
        
        [HttpGet("jobs")]
        [Authorize(Roles = "COMPANY")]
        public async Task<IActionResult> GetJobs([FromQuery] int page = 1, [FromQuery] int limit = 10, [FromQuery] string? search = null, [FromQuery] string? status = null, [FromQuery] string? sort = null)
        {
            var companyId = GetCompanyId();
            if (companyId == Guid.Empty) return Unauthorized();

            var (jobs, totalCount) = await _companyService.GetCompanyJobsAsync(companyId, page, limit, search, status, sort);

            // Calculate pagination
            var totalPages = (int)Math.Ceiling((double)totalCount / limit);

            return Ok(new
            {
                success = true,
                count = totalCount,
                totalPages = totalPages,
                currentPage = page,
                data = jobs
            });
        }

        [HttpGet("applicants")]
        [Authorize(Roles = "COMPANY")]
        public async Task<IActionResult> GetApplicants([FromQuery] int page = 1, [FromQuery] int limit = 10, [FromQuery] string? status = null, [FromQuery] string? date = null, [FromQuery] string? search = null, [FromQuery] string? sort = null)
        {
            var companyId = GetCompanyId();
            if (companyId == Guid.Empty) return Unauthorized();

            var (apps, totalCount) = await _companyService.GetCompanyApplicantsAsync(companyId, page, limit, status, date, search, sort);

            var totalPages = (int)Math.Ceiling((double)totalCount / limit);

            return Ok(new
            {
                success = true,
                count = totalCount,
                totalPages = totalPages,
                currentPage = page,
                data = apps
            });
        }

        private Guid GetCompanyId()
        {
            var idClaim = User.FindFirst("id");
            if (idClaim == null) return Guid.Empty;
            return Guid.Parse(idClaim.Value);
        }
    }
}
