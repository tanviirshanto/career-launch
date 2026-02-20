using System;
using System.Collections.Generic;
using JobPortal.Domain.Common;

namespace JobPortal.Domain.Entities
{
    public class Company : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "COMPANY";
        public string? Industry { get; set; }
        public string? Description { get; set; }
        public string? Location { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? Phone { get; set; }
        
        public SocialLinks SocialLinks { get; set; } = new();
        
        public string? WebsiteUrl { get; set; }
        public string? HrEmail { get; set; }
        public string? InfoEmail { get; set; }
        public string? LogoUrl { get; set; }
        public string? EmployeeCount { get; set; }
        public int? FoundedYear { get; set; }

        public ICollection<Job> Jobs { get; set; } = new List<Job>();
    }

    public class SocialLinks
    {
        public string? Linkedin { get; set; }
        public string? Facebook { get; set; }
        public string? Twitter { get; set; }
        public string? Instagram { get; set; }
    }
}
