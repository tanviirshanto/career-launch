using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using JobPortal.Application.DTOs.Company;
using JobPortal.Application.Interfaces;
using JobPortal.Domain.Entities;
using JobPortal.Infrastructure.Persistence;

namespace JobPortal.Infrastructure.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly JobPortalDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public CompanyService(JobPortalDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<Company?> GetCompanyProfileAsync(Guid companyId)
        {
            return await _context.Companies.FindAsync(companyId);
        }

        public async Task<Company?> UpdateCompanyProfileAsync(Guid companyId, UpdateCompanyDto dto)
        {
            var company = await _context.Companies.FindAsync(companyId);
            if (company == null) return null;

            if (dto.Name != null) company.Name = dto.Name;
            if (dto.Industry != null) company.Industry = dto.Industry;
            if (dto.Description != null) company.Description = dto.Description;
            if (dto.Location != null) company.Location = dto.Location;
            if (dto.City != null) company.City = dto.City;
            if (dto.State != null) company.State = dto.State;
            if (dto.Country != null) company.Country = dto.Country;
            if (dto.Phone != null) company.Phone = dto.Phone;
            if (dto.WebsiteUrl != null) company.WebsiteUrl = dto.WebsiteUrl;
            if (dto.LogoUrl != null) company.LogoUrl = dto.LogoUrl;
            if (dto.EmployeeCount != null) company.EmployeeCount = dto.EmployeeCount;
            
            if (dto.FoundedYear != null) 
            {
                if (int.TryParse(dto.FoundedYear, out int year))
                    company.FoundedYear = year;
            }

            if (dto.HrEmail != null) company.HrEmail = dto.HrEmail;
            if (dto.InfoEmail != null) company.InfoEmail = dto.InfoEmail;
            
            if (dto.SocialLinks != null)
            {
                 if (company.SocialLinks == null) company.SocialLinks = new SocialLinks();
                 
                 // Case-insensitive key lookup or assume standard keys
                 foreach (var kvp in dto.SocialLinks)
                 {
                     var key = kvp.Key.ToLower();
                     var value = kvp.Value;
                     if (key == "linkedin") company.SocialLinks.Linkedin = value;
                     else if (key == "facebook") company.SocialLinks.Facebook = value;
                     else if (key == "twitter") company.SocialLinks.Twitter = value;
                     else if (key == "instagram") company.SocialLinks.Instagram = value;
                 }
            }

            company.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return company;
        }

        public async Task<Company?> UploadLogoAsync(Guid companyId, IFormFile file)
        {
            var company = await _context.Companies.FindAsync(companyId);
            if (company == null) return null;

            string webRootPath = _environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            string uploadsFolder = Path.Combine(webRootPath, "uploads", "logos");
            
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            string uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            company.LogoUrl = $"/uploads/logos/{uniqueFileName}";
            company.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return company;
        }

        public async Task<Company?> GetCompanyBySlugAsync(string slug)
        {
             // Include Jobs and Applications count (via Jobs)
             var company = await _context.Companies
                .Include(c => c.Jobs)
                .FirstOrDefaultAsync(c => c.Slug == slug);
            
             // Filter jobs in memory or via explicit query if needed to show only Active.
             // The original controller filters jobs where status='Active'.
             if (company != null)
             {
                 company.Jobs = company.Jobs.Where(j => j.Status == "Active").ToList();
             }
             return company;
        }

        public async Task<CompanyDashboardStatsDto> GetDashboardStatsAsync(Guid companyId)
        {
            var totalJobs = await _context.Jobs.CountAsync(j => j.CompanyId == companyId);
            var activeJobs = await _context.Jobs.CountAsync(j => j.CompanyId == companyId && j.Status == "Active");

            var jobs = await _context.Jobs
                .Where(j => j.CompanyId == companyId)
                .Include(j => j.Applications)
                .ToListAsync();

            int totalApplications = 0;
            var uniqueApplicantIds = new HashSet<Guid>();
            int pendingReviews = 0;
            int shortLists = 0;

            foreach (var job in jobs)
            {
                totalApplications += job.Applications.Count;
                foreach (var app in job.Applications)
                {
                    uniqueApplicantIds.Add(app.UserId);
                    if (app.Status == "New" || app.Status == "Pending") pendingReviews++;
                    if (app.Status == "Shortlisted") shortLists++;
                }
            }

            return new CompanyDashboardStatsDto
            {
                TotalJobs = totalJobs,
                ActiveJobs = activeJobs,
                TotalApplicants = uniqueApplicantIds.Count,
                TotalApplications = totalApplications,
                PendingReviews = pendingReviews,
                ShortLists = shortLists
            };
        }
        public async Task<(IEnumerable<Job> Jobs, int TotalCount)> GetCompanyJobsAsync(Guid companyId, int page, int limit, string? search, string? status, string? sort)
        {
            var query = _context.Jobs.AsQueryable();
            query = query.Where(j => j.CompanyId == companyId);

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(j => j.Status == status);
            }

            if (!string.IsNullOrEmpty(search))
            {
                // Basic case-insensitive search on Title
                query = query.Where(j => j.Title.ToLower().Contains(search.ToLower()));
            }

            // Sorting
            if (sort == "oldest")
                query = query.OrderBy(j => j.CreatedAt);
            else
                query = query.OrderByDescending(j => j.CreatedAt);

            var totalCount = await query.CountAsync();
            var jobs = await query
                .Skip((page - 1) * limit)
                .Take(limit)
                .Include(j => j.Applications)
                .ToListAsync();

            return (jobs, totalCount);
        }

        public async Task<(IEnumerable<JobApplication> Applications, int TotalCount)> GetCompanyApplicantsAsync(Guid companyId, int page, int limit, string? status, string? date, string? search, string? sort)
        {
            // 1. Get Job Ids for this company
            var jobIds = await _context.Jobs.Where(j => j.CompanyId == companyId).Select(j => j.Id).ToListAsync();
            
            var query = _context.Applications.AsQueryable();
            query = query.Where(a => jobIds.Contains(a.JobId));

            // Status Filter
            if (!string.IsNullOrEmpty(status))
            {
                var statuses = status.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).ToList();
                // Need case-insensitive matching or exact match if Enums are standardized.
                // Assuming standardized DB values for simplicity or exact match.
                // Original logic maps 'new' -> 'New', etc.
                // We'll trust exact match or EF Core isn't easily supporting ToLower on enum column if valid.
                query = query.Where(a => statuses.Contains(a.Status)); 
            }

            // Date Filter
            if (!string.IsNullOrEmpty(date))
            {
                 var now = DateTime.UtcNow;
                 DateTime? pastDate = null;
                 var d = date.ToLower();

                 if (d.Contains("last 7 day")) pastDate = now.AddDays(-7);
                 else if (d.Contains("last 30 day")) pastDate = now.AddDays(-30);
                 else if (d.Contains("3 month")) pastDate = now.AddMonths(-3);

                 if (pastDate.HasValue)
                     query = query.Where(a => a.CreatedAt >= pastDate.Value);
            }

            // Search (Applicant Name)
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Include(a => a.User)
                             .Where(a => a.User.Name.ToLower().Contains(search.ToLower()));
            }

            // Sorting
             if (sort == "oldest")
                query = query.OrderBy(a => a.CreatedAt);
            else
                query = query.OrderByDescending(a => a.CreatedAt);

            var totalCount = await query.CountAsync();
            var apps = await query
                .Include(a => a.User)
                .Include(a => a.Job)
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync();

            return (apps, totalCount);
        }
    }
}
