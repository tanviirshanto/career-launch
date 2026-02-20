using System;
using JobPortal.Domain.Common;

namespace JobPortal.Domain.Entities
{
    public class JobApplication : BaseEntity
    {
        public Guid JobId { get; set; }
        public Guid UserId { get; set; }
        public string Status { get; set; } = "New";
        public string? CoverLetter { get; set; }
        public string? ResumeUrl { get; set; }
 
        public Job Job { get; set; }
        public User User { get; set; }
    }
}
