using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http; // For IFormFile

namespace JobPortal.Application.DTOs.User
{
    public class UpdateUserDto
    {
        public string? Name { get; set; }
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
        public string? ExperienceLevel { get; set; }
        public List<string>? Skills { get; set; }
        // Experience and Education are complex objects, handled via separate endpoints or full update?
        // Original app likely sends full JSON.
        // Let's assume we can update them here if passed.
        public List<UserExperienceDto>? Experience { get; set; }
        public List<UserEducationDto>? Education { get; set; }
    }

    public class UserExperienceDto
    {
        public string Title { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string EmploymentType { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Location { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class UserEducationDto
    {
        public string Level { get; set; } = string.Empty;
        public string Institution { get; set; } = string.Empty;
        public string Year { get; set; } = string.Empty;
    }
}
