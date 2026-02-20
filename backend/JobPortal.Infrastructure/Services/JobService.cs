using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using JobPortal.Application.DTOs.Job;
using JobPortal.Application.Interfaces;
using JobPortal.Domain.Entities;
using JobPortal.Infrastructure.Persistence;

namespace JobPortal.Infrastructure.Services
{
    public class JobService : IJobService
    {
        private readonly JobPortalDbContext _context;

        public JobService(JobPortalDbContext context)
        {
            _context = context;
        }

        public async Task<Job?> CreateJobAsync(Guid companyId, CreateJobDto dto)
        {
            var slug = GenerateSlug(dto.Title);
            var slugExists = await _context.Jobs.AnyAsync(j => j.Slug == slug);
            var counter = 1;
            var finalSlug = slug;
            while (await _context.Jobs.AnyAsync(j => j.Slug == finalSlug))
            {
                finalSlug = $"{slug}-{counter++}";
            }

            var job = new Job
            {
                CompanyId = companyId,
                Title = dto.Title,
                Slug = finalSlug,
                Type = dto.Type,
                WorkMode = dto.WorkMode,
                Location = dto.Location,
                SalaryMin = dto.SalaryMin,
                SalaryMax = dto.SalaryMax,
                SalaryPeriod = dto.SalaryPeriod,
                Description = dto.Description,
                Requirements = dto.Requirements,
                Benefits = dto.Benefits,
                Skills = dto.Skills ?? new List<string>(),
                Deadline = dto.Deadline,
                Vacancies = dto.Vacancies ?? 1,
                Category = dto.Category,
                ExperienceLevel = dto.ExperienceLevel,
                Status = "Active",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Jobs.Add(job);
            await _context.SaveChangesAsync();
            return job;
        }

        public async Task<Job?> UpdateJobAsync(Guid id, Guid companyId, UpdateJobDto dto)
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job == null || job.CompanyId != companyId) return null;

            if (dto.Title != null) job.Title = dto.Title;
            if (dto.Type != null) job.Type = dto.Type;
            if (dto.WorkMode != null) job.WorkMode = dto.WorkMode;
            if (dto.Location != null) job.Location = dto.Location;
            if (dto.SalaryMin != null) job.SalaryMin = dto.SalaryMin;
            if (dto.SalaryMax != null) job.SalaryMax = dto.SalaryMax;
            if (dto.SalaryPeriod != null) job.SalaryPeriod = dto.SalaryPeriod;
            if (dto.Description != null) job.Description = dto.Description;
            if (dto.Requirements != null) job.Requirements = dto.Requirements;
            if (dto.Benefits != null) job.Benefits = dto.Benefits;
            if (dto.Skills != null) job.Skills = dto.Skills;
            if (dto.Deadline != null) job.Deadline = dto.Deadline;
            if (dto.Vacancies != null) job.Vacancies = dto.Vacancies.Value;
            if (dto.Category != null) job.Category = dto.Category;
            if (dto.ExperienceLevel != null) job.ExperienceLevel = dto.ExperienceLevel;
            if (dto.Status != null) job.Status = dto.Status;

            job.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return job;
        }

        public async Task<bool> DeleteJobAsync(Guid id, Guid companyId)
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job == null || job.CompanyId != companyId) return false;

            _context.Jobs.Remove(job);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<(IEnumerable<Job> Jobs, int TotalCount)> GetJobsAsync(int page, int limit, string? search, string? type, string? experienceLevel, string? skills, int? minSalary, int? maxSalary, string? sort)
        {
            var query = _context.Jobs.Include(j => j.Company).Include(j => j.Applications).AsQueryable();
            query = query.Where(j => j.Status == "Active");

            if (!string.IsNullOrEmpty(search))
            {
                // PostgreSql jsonb array search fix
                // Casting the JSONB column to string (via object) usually translates to `::text` in Npgsql EF Core
                var searchPattern = $"%{search}%";
                query = query.Where(j => EF.Functions.ILike(j.Title, searchPattern) || 
                                         EF.Functions.ILike((string)(object)j.Skills, searchPattern));
            }

            if (!string.IsNullOrEmpty(type))
            {
                var types = type.Split(',').Select(t => t.Trim().ToLower()).ToList();
                // Map to Enum if needed, but for parity we assume direct string match or simple mapping
                query = query.Where(j => types.Contains(j.Type.ToLower()));
            }

            if (!string.IsNullOrEmpty(experienceLevel))
            {
                var levels = experienceLevel.Split(',').Select(l => l.Trim().ToLower()).ToList();
                query = query.Where(j => levels.Contains(j.ExperienceLevel.ToLower()));
            }

            if (!string.IsNullOrEmpty(skills))
            {
                var skillList = skills.Split(',').Select(s => s.Trim().ToLower()).ToList();
                query = query.Where(j => j.Skills.Any(s => skillList.Contains(s.ToLower())));
            }

            if (minSalary.HasValue) query = query.Where(j => j.SalaryMin >= minSalary.Value);
            if (maxSalary.HasValue) query = query.Where(j => j.SalaryMax <= maxSalary.Value);

            // Sorting
            if (sort == "salary_high") query = query.OrderByDescending(j => j.SalaryMax);
            else if (sort == "salary_low") query = query.OrderBy(j => j.SalaryMin);
            else query = query.OrderByDescending(j => j.CreatedAt);

            var totalCount = await query.CountAsync();
            var jobs = await query.Skip((page - 1) * limit).Take(limit).ToListAsync();

            return (jobs, totalCount);
        }

        public async Task<Job?> GetJobBySlugAsync(string slug)
        {
            return await _context.Jobs
                .Include(j => j.Company)
                .Include(j => j.Applications)
                .FirstOrDefaultAsync(j => j.Slug == slug);
        }

        public async Task<IEnumerable<Job>> GetRecommendedJobsAsync(Guid userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return Enumerable.Empty<Job>();

            var skills = user.Skills ?? new List<string>();
            var experienceLevel = user.ExperienceLevel;

            if (!skills.Any() && string.IsNullOrEmpty(experienceLevel))
                return Enumerable.Empty<Job>();

            var jobs = await _context.Jobs
                .Where(j => j.Status == "Active")
                .Include(j => j.Company)
                .ToListAsync();

            var scoredJobs = jobs.Select(job =>
            {
                int score = 0;
                if (skills.Any())
                {
                    int matchCount = skills.Count(s => job.Skills.Any(js => js.ToLower().Contains(s.ToLower()) || s.ToLower().Contains(js.ToLower())));
                    score += matchCount * 2;
                }
                if (!string.IsNullOrEmpty(experienceLevel) && job.ExperienceLevel == experienceLevel)
                {
                    score += 5;
                }
                return new { Job = job, Score = score };
            });

            return scoredJobs.Where(x => x.Score > 0).OrderByDescending(x => x.Score).Select(x => x.Job).Take(10);
        }

        public async Task<IEnumerable<Job>> GetSimilarJobsAsync(Guid jobId)
        {
            var job = await _context.Jobs.FindAsync(jobId);
            if (job == null) return Enumerable.Empty<Job>();

            var query = _context.Jobs.Where(j => j.Status == "Active" && j.Id != jobId);
            
            // Simple logic: same category OR shared skills
            var category = job.Category;
            var skills = job.Skills;

            query = query.Where(j => j.Category == category || j.Skills.Any(s => skills.Contains(s)));

            return await query.Include(j => j.Company).OrderByDescending(j => j.CreatedAt).Take(5).ToListAsync();
        }

        public async Task<IEnumerable<Job>> GetMyJobsAsync(Guid companyId)
        {
            return await _context.Jobs
                .Where(j => j.CompanyId == companyId)
                .Include(j => j.Applications)
                .OrderByDescending(j => j.CreatedAt)
                .ToListAsync();
        }

        private string GenerateSlug(string title)
        {
            return title.ToLower().Replace(" ", "-").Replace(".", "").Replace(",", "").Replace("&", "and").Trim('-');
        }
    }
}
