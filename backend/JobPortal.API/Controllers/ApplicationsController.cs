using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using JobPortal.Application.DTOs.Application;
using JobPortal.Application.Interfaces;
using JobPortal.Domain.Entities;

namespace JobPortal.API.Controllers
{
    [Route("api/applications")]
    [ApiController]
    public class ApplicationsController : ControllerBase
    {
        private readonly IApplicationService _appService;

        public ApplicationsController(IApplicationService appService)
        {
            _appService = appService;
        }

        [HttpPost("jobs/{jobId}/apply")]
        [Authorize(Roles = "USER")]
        public async Task<IActionResult> ApplyForJob(Guid jobId, [FromBody] CreateApplicationDto dto)
        {
            var userId = GetUserId();
            try
            {
                var app = await _appService.ApplyForJobAsync(userId, jobId, dto);
                if (app == null) return NotFound(new { success = false, message = "Job not found" });
                return Created("", new { success = true, data = MapToResponse(app) });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPost("apply")]
        [Authorize(Roles = "USER")]
        public async Task<IActionResult> ApplyLegacy([FromBody] ApplyLegacyDto dto)
        {
            var userId = GetUserId();
            try
            {
                var app = await _appService.ApplyForJobAsync(userId, dto.JobId, new CreateApplicationDto { CoverLetter = dto.CoverLetter });
                if (app == null) return NotFound(new { success = false, message = "Job not found" });
                return Created("", new { success = true, data = MapToResponse(app) });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet("my-applications")]
        [Authorize(Roles = "USER")]
        public async Task<IActionResult> GetMyApplications([FromQuery] string? status = null, [FromQuery] string? date = null, [FromQuery] string? sort = null)
        {
            var userId = GetUserId();
            var apps = await _appService.GetMyApplicationsAsync(userId, status, date, sort);
            return Ok(new { success = true, count = apps.Count(), data = apps.Select(MapToResponse).ToList() });
        }

        [HttpGet("company-applications")]
        [Authorize(Roles = "COMPANY")]
        public async Task<IActionResult> GetCompanyApplications()
        {
            var companyId = GetUserId();
            var apps = await _appService.GetCompanyApplicationsAsync(companyId);
            return Ok(new { success = true, count = apps.Count(), data = apps.Select(MapToResponse).ToList() });
        }

        [HttpGet("jobs/{jobId}/applicants")]
        [HttpGet("job/{jobId}")]
        [Authorize(Roles = "COMPANY")]
        public async Task<IActionResult> GetJobApplicants(Guid jobId)
        {
            var companyId = GetUserId();
            var apps = await _appService.GetJobApplicantsAsync(jobId, companyId);
            return Ok(new { success = true, data = apps.Select(MapToResponse).ToList() });
        }

        [HttpPatch("{id}/status")]
        [Authorize(Roles = "COMPANY")]
        public async Task<IActionResult> UpdateApplicationStatus(Guid id, [FromBody] UpdateApplicationStatusDto dto)
        {
            var companyId = GetUserId();
            try
            {
                var app = await _appService.UpdateApplicationStatusAsync(id, companyId, dto.Status);
                if (app == null) return NotFound(new { success = false, message = "Application not found" });
                return Ok(new { success = true, data = MapToResponse(app) });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "USER")]
        public async Task<IActionResult> WithdrawApplication(Guid id)
        {
            var userId = GetUserId();
            var deleted = await _appService.WithdrawApplicationAsync(id, userId);
            if (!deleted) return NotFound(new { success = false, message = "Application not found" });
            return Ok(new { success = true, message = "Application withdrawn successfully" });
        }

        private ApplicationResponseDto MapToResponse(JobApplication app)
        {
            return new ApplicationResponseDto
            {
                Id = app.Id,
                JobId = app.JobId,
                UserId = app.UserId,
                Status = app.Status,
                CoverLetter = app.CoverLetter,
                ResumeUrl = app.ResumeUrl,
                CreatedAt = app.CreatedAt,
                Job = app.Job == null ? null : new JobBriefDto
                {
                    Id = app.Job.Id,
                    Title = app.Job.Title,
                    Slug = app.Job.Slug,
                    Company = app.Job.Company == null ? null : new CompanyBriefDto
                    {
                        Name = app.Job.Company.Name,
                        LogoUrl = app.Job.Company.LogoUrl,
                        Location = app.Job.Company.Location
                    }
                },
                User = app.User == null ? null : new UserBriefDto
                {
                    Id = app.User.Id,
                    Name = app.User.Name,
                    Email = app.User.Email,
                    Title = app.User.Title,
                    Location = app.User.Location,
                    ProfilePictureUrl = app.User.ProfilePictureUrl,
                    ExperienceLevel = app.User.ExperienceLevel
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
