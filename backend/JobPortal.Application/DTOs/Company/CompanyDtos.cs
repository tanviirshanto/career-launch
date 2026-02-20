using System;
using System.Collections.Generic;

namespace JobPortal.Application.DTOs.Company
{
    public class UpdateCompanyDto
    {
        public string? Name { get; set; }
        public string? Industry { get; set; }
        public string? Description { get; set; }
        public string? Location { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? Phone { get; set; }
        public Dictionary<string, string>? SocialLinks { get; set; } // Map to jsonb
        public string? WebsiteUrl { get; set; }
        public string? LogoUrl { get; set; }
        public string? EmployeeCount { get; set; }
        public string? FoundedYear { get; set; }
        public string? HrEmail { get; set; }
        public string? InfoEmail { get; set; }
    }

    public class CompanyDashboardStatsDto
    {
        public int TotalJobs { get; set; }
        public int ActiveJobs { get; set; }
        public int TotalApplicants { get; set; }
        public int TotalApplications { get; set; }
        public int PendingReviews { get; set; }
        public int ShortLists { get; set; }
    }
}
