using System;
using System.Collections.Generic;
using JobPortal.Domain.Common;

namespace JobPortal.Domain.Entities
{
    public class User : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "USER";
        public string? Title { get; set; }
        public string? Bio { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? ZipCode { get; set; }
        public string? Location { get; set; }
        public string? Phone { get; set; }
        public string? PortfolioUrl { get; set; }
        public string? LinkedinUrl { get; set; }
        public string? GithubUrl { get; set; }
        public string? ResumeUrl { get; set; }
        public string? ResumeOriginalName { get; set; }
        public string? ResumeSize { get; set; }
        public DateTime? ResumeUploadDate { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public string? ExperienceLevel { get; set; }
        
        // JSON columns will be handled as strings or distinct types in EF Core configuration
        // For simplicity in Domain, we can use string for now or specific classes if we map them
        // Using string for JSON content to start, or object if using Npgsql Json functionality
        // Let's use string for JSON storage in entity property, but exposing mapped objects is better.
        // Npgsql supports mapping to POCOs from JSONB.
        
        public List<string> Skills { get; set; } = new();
        public List<Experience> Experience { get; set; } = new();
        public List<Education> Education { get; set; } = new();

        // Navigation properties
        public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
    }

    public class Experience
    {
        public string Title { get; set; }
        public string CompanyName { get; set; }
        public string EmploymentType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }
    }

    public class Education
    {
        public string Level { get; set; }
        public string Institution { get; set; }
        public string Year { get; set; }
    }
}
