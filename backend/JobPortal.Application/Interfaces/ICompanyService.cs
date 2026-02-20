using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using JobPortal.Application.DTOs.Company;
using JobPortal.Domain.Entities;

namespace JobPortal.Application.Interfaces
{
    public interface ICompanyService
    {
        Task<Company?> GetCompanyProfileAsync(Guid companyId);
        Task<Company?> UpdateCompanyProfileAsync(Guid companyId, UpdateCompanyDto dto);
        Task<Company?> UploadLogoAsync(Guid companyId, IFormFile file);
        Task<Company?> GetCompanyBySlugAsync(string slug);
        Task<CompanyDashboardStatsDto> GetDashboardStatsAsync(Guid companyId);
        
        Task<(IEnumerable<Job> Jobs, int TotalCount)> GetCompanyJobsAsync(Guid companyId, int page, int limit, string? search, string? status, string? sort);
        Task<(IEnumerable<JobApplication> Applications, int TotalCount)> GetCompanyApplicantsAsync(Guid companyId, int page, int limit, string? status, string? date, string? search, string? sort);
    }
}
