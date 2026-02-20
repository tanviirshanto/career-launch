using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JobPortal.Application.DTOs.Application;
using JobPortal.Application.Interfaces;
using JobPortal.Domain.Entities;
using JobPortal.Infrastructure.Persistence;

namespace JobPortal.Infrastructure.Services
{
    public class ApplicationService : IApplicationService
    {
        private readonly JobPortalDbContext _context;

        public ApplicationService(JobPortalDbContext context)
        {
            _context = context;
        }

        public async Task<JobApplication?> ApplyForJobAsync(Guid userId, Guid jobId, CreateApplicationDto dto)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null ) return null;
            
            if (string.IsNullOrEmpty(user.ResumeUrl))
                throw new Exception("Please upload a resume to your profile first");

            var job = await _context.Jobs.FindAsync(jobId);
            if (job == null) return null;

            var existing = await _context.Applications.FirstOrDefaultAsync(a => a.JobId == jobId && a.UserId == userId);
            if (existing != null)
                throw new Exception("You have already applied for this job");

            var app = new JobApplication
            {
                JobId = jobId,
                UserId = userId,
                CoverLetter = dto.CoverLetter,
                ResumeUrl = user.ResumeUrl,
                Status = "New",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Applications.Add(app);
            await _context.SaveChangesAsync();
            return app;
        }

        public async Task<IEnumerable<JobApplication>> GetMyApplicationsAsync(Guid userId, string? status, string? date, string? sort)
        {
            var query = _context.Applications
                .Where(a => a.UserId == userId)
                .Include(a => a.Job).ThenInclude(j => j.Company)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                var statuses = status.Split(',').Select(s => s.Trim()).ToList();
                query = query.Where(a => statuses.Contains(a.Status));
            }

            if (!string.IsNullOrEmpty(date))
            {
                var now = DateTime.UtcNow;
                DateTime? pastDate = null;
                if (date.Contains("last 7 days")) pastDate = now.AddDays(-7);
                else if (date.Contains("last 30 days")) pastDate = now.AddDays(-30);
                else if (date.Contains("3 months")) pastDate = now.AddMonths(-3);

                if (pastDate.HasValue)
                    query = query.Where(a => a.CreatedAt >= pastDate.Value);
            }

            if (sort == "Oldest First") query = query.OrderBy(a => a.CreatedAt);
            else query = query.OrderByDescending(a => a.CreatedAt);

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<JobApplication>> GetJobApplicantsAsync(Guid jobId, Guid companyId)
        {
            var job = await _context.Jobs.FindAsync(jobId);
            if (job == null || job.CompanyId != companyId) return Enumerable.Empty<JobApplication>();

            return await _context.Applications
                .Where(a => a.JobId == jobId)
                .Include(a => a.User)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<JobApplication?> UpdateApplicationStatusAsync(Guid id, Guid companyId, string status)
        {
            var app = await _context.Applications.Include(a => a.Job).FirstOrDefaultAsync(a => a.Id == id);
            if (app == null || app.Job.CompanyId != companyId) return null;

            var allowed = new[] { "New", "Shortlisted", "Interviewed", "Rejected", "Hired" };
            if (!allowed.Contains(status)) throw new Exception("Invalid status");

            app.Status = status;
            app.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return app;
        }

        public async Task<bool> WithdrawApplicationAsync(Guid id, Guid userId)
        {
            var app = await _context.Applications.FindAsync(id);
            if (app == null || app.UserId != userId) return false;

            _context.Applications.Remove(app);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<JobApplication>> GetCompanyApplicationsAsync(Guid companyId)
        {
            var jobIds = await _context.Jobs.Where(j => j.CompanyId == companyId).Select(j => j.Id).ToListAsync();
            return await _context.Applications
                .Where(a => jobIds.Contains(a.JobId))
                .Include(a => a.User)
                .Include(a => a.Job)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }
    }
}
