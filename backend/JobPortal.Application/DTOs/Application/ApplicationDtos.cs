using System;

namespace JobPortal.Application.DTOs.Application
{
    public class CreateApplicationDto
    {
        public string CoverLetter { get; set; } = string.Empty;
    }

    public class ApplyLegacyDto
    {
        public Guid JobId { get; set; }
        public string CoverLetter { get; set; } = string.Empty;
    }

    public class UpdateApplicationStatusDto
    {
        public string Status { get; set; } = string.Empty;
    }

    public class ApplicationResponseDto
    {
        public Guid Id { get; set; }
        public Guid JobId { get; set; }
        public Guid UserId { get; set; }
        public string Status { get; set; } = string.Empty;
        public string CoverLetter { get; set; } = string.Empty;
        public string? ResumeUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public JobBriefDto? Job { get; set; }
        public UserBriefDto? User { get; set; }
    }

    public class JobBriefDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public CompanyBriefDto? Company { get; set; }
    }

    public class CompanyBriefDto
    {
        public string Name { get; set; } = string.Empty;
        public string? LogoUrl { get; set; }
        public string? Location { get; set; }
    }

    public class UserBriefDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Title { get; set; }
        public string? Location { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public string? ExperienceLevel { get; set; }
    }
}
