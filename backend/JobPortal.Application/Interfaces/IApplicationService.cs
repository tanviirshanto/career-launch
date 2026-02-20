using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using JobPortal.Application.DTOs.Application;
using JobPortal.Domain.Entities;

namespace JobPortal.Application.Interfaces
{
    public interface IApplicationService
    {
        Task<JobApplication?> ApplyForJobAsync(Guid userId, Guid jobId, CreateApplicationDto dto);
        Task<IEnumerable<JobApplication>> GetMyApplicationsAsync(Guid userId, string? status, string? date, string? sort);
        Task<IEnumerable<JobApplication>> GetJobApplicantsAsync(Guid jobId, Guid companyId);
        Task<JobApplication?> UpdateApplicationStatusAsync(Guid id, Guid companyId, string status);
        Task<bool> WithdrawApplicationAsync(Guid id, Guid userId);
        Task<IEnumerable<JobApplication>> GetCompanyApplicationsAsync(Guid companyId);
    }
}
