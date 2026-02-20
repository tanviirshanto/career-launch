using System;
using System.Collections.Generic;
using JobPortal.Domain.Common;

namespace JobPortal.Domain.Entities
{
    public class Job : BaseEntity
    {
        public Guid CompanyId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // Full-time, etc.
        public string WorkMode { get; set; } = string.Empty; // Remote, etc.
        public string Location { get; set; } = string.Empty;
        public int? SalaryMin { get; set; }
        public int? SalaryMax { get; set; }
        public string? SalaryPeriod { get; set; }
        public string Description { get; set; } = string.Empty;
        public string? Category { get; set; }
        public string? ExperienceLevel { get; set; }
        public string? Requirements { get; set; }
        public string? Benefits { get; set; }
        public DateTime? Deadline { get; set; }
        public int Vacancies { get; set; } = 1;
        public string Status { get; set; } = "Active";
        
        public List<string> Skills { get; set; } = new();

        public Company Company { get; set; }
        public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
    }
}
