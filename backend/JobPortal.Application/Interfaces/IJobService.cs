using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using JobPortal.Application.DTOs.Job;
using JobPortal.Domain.Entities;

namespace JobPortal.Application.Interfaces
{
    public interface IJobService
    {
        Task<Job?> CreateJobAsync(Guid companyId, CreateJobDto dto);
        Task<Job?> UpdateJobAsync(Guid id, Guid companyId, UpdateJobDto dto);
        Task<bool> DeleteJobAsync(Guid id, Guid companyId);
        Task<(IEnumerable<Job> Jobs, int TotalCount)> GetJobsAsync(int page, int limit, string? search, string? type, string? experienceLevel, string? skills, int? minSalary, int? maxSalary, string? sort);
        Task<Job?> GetJobBySlugAsync(string slug);
        Task<IEnumerable<Job>> GetRecommendedJobsAsync(Guid userId);
        Task<IEnumerable<Job>> GetSimilarJobsAsync(Guid jobId);
        Task<IEnumerable<Job>> GetMyJobsAsync(Guid companyId);
    }
}
