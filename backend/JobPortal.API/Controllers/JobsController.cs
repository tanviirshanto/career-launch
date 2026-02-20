using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using JobPortal.Application.DTOs.Job;
using JobPortal.Application.Interfaces;
using JobPortal.Domain.Entities;
using System.Linq;

namespace JobPortal.API.Controllers
{
    [Route("api/jobs")]
    [ApiController]
    public class JobsController : ControllerBase
    {
        private readonly IJobService _jobService;

        public JobsController(IJobService jobService)
        {
            _jobService = jobService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetJobs(
            [FromQuery] int page = 1,
            [FromQuery] int limit = 10,
            [FromQuery] string? search = null,
            [FromQuery] string? type = null,
            [FromQuery] string? experienceLevel = null,
            [FromQuery] string? skills = null,
            [FromQuery] int? minSalary = null,
            [FromQuery] int? maxSalary = null,
            [FromQuery] string? sort = null)
        {
            var (jobs, totalCount) = await _jobService.GetJobsAsync(page, limit, search, type, experienceLevel, skills, minSalary, maxSalary, sort);
            
            return Ok(new
            {
                success = true,
                count = totalCount,
                totalPages = (int)Math.Ceiling((double)totalCount / limit),
                currentPage = page,
                data = jobs.Select(MapToResponse).ToList()
            });
        }

        [HttpPost]
        [Authorize(Roles = "COMPANY")]
        public async Task<IActionResult> CreateJob([FromBody] CreateJobDto dto)
        {
            var companyId = GetUserId();
            if (companyId == Guid.Empty) return Unauthorized();

            var job = await _jobService.CreateJobAsync(companyId, dto);
            return CreatedAtAction(nameof(GetJobBySlug), new { slug = job.Slug }, new { success = true, data = MapToResponse(job) });
        }

        [HttpGet("my-jobs")]
        [Authorize(Roles = "COMPANY")]
        public async Task<IActionResult> GetMyJobs()
        {
            var companyId = GetUserId();
            var jobs = await _jobService.GetMyJobsAsync(companyId);
            return Ok(new { success = true, count = jobs.Count(), data = jobs.Select(MapToResponse) });
        }

        [HttpGet("recommendations")]
        [Authorize(Roles = "USER")]
        public async Task<IActionResult> GetRecommendedJobs()
        {
            var userId = GetUserId();
            var jobs = await _jobService.GetRecommendedJobsAsync(userId);
            return Ok(new { success = true, data = jobs.Select(MapToResponse) });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "COMPANY")]
        public async Task<IActionResult> UpdateJob(Guid id, [FromBody] UpdateJobDto dto)
        {
            var companyId = GetUserId();
            var job = await _jobService.UpdateJobAsync(id, companyId, dto);
            if (job == null) return NotFound(new { success = false, message = "Job not found or unauthorized" });
            return Ok(new { success = true, data = MapToResponse(job) });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "COMPANY")]
        public async Task<IActionResult> DeleteJob(Guid id)
        {
            var companyId = GetUserId();
            var deleted = await _jobService.DeleteJobAsync(id, companyId);
            if (!deleted) return NotFound(new { success = false, message = "Job not found or unauthorized" });
            return Ok(new { success = true, message = "Job removed" });
        }

        [HttpGet("{id}/similar")]
        [HttpGet("{id}/related")]
        [AllowAnonymous]
        public async Task<IActionResult> GetSimilarJobs(Guid id)
        {
            var jobs = await _jobService.GetSimilarJobsAsync(id);
            return Ok(new { success = true, count = jobs.Count(), data = jobs.Select(MapToResponse) });
        }

        [HttpGet("{slug}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetJobBySlug(string slug)
        {
            var job = await _jobService.GetJobBySlugAsync(slug);
            if (job == null) return NotFound(new { success = false, message = "Job not found" });
            return Ok(new { success = true, data = MapToResponse(job) });
        }

        private JobResponseDto MapToResponse(Job job)
        {
            return new JobResponseDto
            {
                Id = job.Id,
                Title = job.Title,
                Slug = job.Slug,
                Type = job.Type,
                WorkMode = job.WorkMode,
                Location = job.Location,
                SalaryMin = job.SalaryMin,
                SalaryMax = job.SalaryMax,
                SalaryPeriod = job.SalaryPeriod,
                Description = job.Description,
                Status = job.Status,
                Skills = job.Skills,
                ExperienceLevel = job.ExperienceLevel,
                Applicants = job.Applications?.Count ?? 0,
                CreatedAt = job.CreatedAt,
                Company = job.Company == null ? null : new CompanyBriefDto
                {
                    Id = job.Company.Id,
                    Name = job.Company.Name,
                    LogoUrl = job.Company.LogoUrl,
                    Location = job.Company.Location,
                    Slug = job.Company.Slug
                }
            };
        }

        private Guid GetUserId()
        {
            var idClaim = User.FindFirst("id");
            if (idClaim == null) return Guid.Empty;
            return Guid.Parse(idClaim.Value);
        }
    }
}
