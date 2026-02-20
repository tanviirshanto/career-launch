using System;
using System.Collections.Generic;

namespace JobPortal.Application.DTOs.Job
{
    public class CreateJobDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Type { get; set; }
        public string? WorkMode { get; set; }
        public string? Location { get; set; }
        public int? SalaryMin { get; set; }
        public int? SalaryMax { get; set; }
        public string? SalaryPeriod { get; set; }
        public string? Description { get; set; }
        public string? Requirements { get; set; }
        public string? Benefits { get; set; }
        public List<string>? Skills { get; set; }
        public DateTime? Deadline { get; set; }
        public int? Vacancies { get; set; }
        public string? Category { get; set; }
        public string? ExperienceLevel { get; set; }
    }

    public class UpdateJobDto : CreateJobDto
    {
        public string? Status { get; set; }
    }

    public class JobResponseDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Type { get; set; }
        public string? WorkMode { get; set; }
        public string? Location { get; set; }
        public int? SalaryMin { get; set; }
        public int? SalaryMax { get; set; }
        public string? SalaryPeriod { get; set; }
        public string? Description { get; set; }
        public string? Status { get; set; }
        public List<string>? Skills { get; set; }
        public string? ExperienceLevel { get; set; }
        public int Applicants { get; set; }
        public DateTime CreatedAt { get; set; }
        public CompanyBriefDto? Company { get; set; }
    }

    public class CompanyBriefDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? LogoUrl { get; set; }
        public string? Location { get; set; }
        public string? Slug { get; set; }
    }
}
