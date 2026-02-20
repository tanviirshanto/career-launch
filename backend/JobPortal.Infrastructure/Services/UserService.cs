using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using JobPortal.Application.DTOs.User;
using JobPortal.Application.Interfaces;
using JobPortal.Domain.Entities;
using JobPortal.Infrastructure.Persistence;

namespace JobPortal.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly JobPortalDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public UserService(JobPortalDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<User?> GetUserProfileAsync(Guid userId)
        {
            return await _context.Users.FindAsync(userId);
        }

        public async Task<User?> UpdateUserProfileAsync(Guid userId, UpdateUserDto dto)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return null;

            if (dto.Name != null) user.Name = dto.Name;
            if (dto.Title != null) user.Title = dto.Title;
            if (dto.Bio != null) user.Bio = dto.Bio;
            if (dto.City != null) user.City = dto.City;
            if (dto.State != null) user.State = dto.State;
            if (dto.Country != null) user.Country = dto.Country;
            if (dto.ZipCode != null) user.ZipCode = dto.ZipCode;
            
            if (dto.City != null && dto.Country != null)
                user.Location = $"{dto.City}, {dto.Country}";
            else if (dto.Location != null)
                user.Location = dto.Location;

            if (dto.Phone != null) user.Phone = dto.Phone;
            if (dto.PortfolioUrl != null) user.PortfolioUrl = dto.PortfolioUrl;
            if (dto.LinkedinUrl != null) user.LinkedinUrl = dto.LinkedinUrl;
            if (dto.GithubUrl != null) user.GithubUrl = dto.GithubUrl;
            if (dto.ExperienceLevel != null) user.ExperienceLevel = dto.ExperienceLevel;

            if (dto.Skills != null) user.Skills = dto.Skills;

            // Map Experience DTO to Entity
            if (dto.Experience != null)
            {
                user.Experience = dto.Experience.Select(e => new Experience
                {
                    Title = e.Title,
                    CompanyName = e.CompanyName,
                    EmploymentType = e.EmploymentType,
                    StartDate = e.StartDate,
                    EndDate = e.EndDate,
                    Location = e.Location,
                    Description = e.Description
                }).ToList();
            }

            // Map Education DTO to Entity
            if (dto.Education != null)
            {
                user.Education = dto.Education.Select(e => new Education
                {
                    Level = e.Level,
                    Institution = e.Institution,
                    Year = e.Year
                }).ToList();
            }

            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User?> UploadResumeAsync(Guid userId, IFormFile file)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return null;

            string ids = userId.ToString(); // or standard path
            string uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "resumes");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            // Generate unique filename to avoid collisions
            string uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            // Delete old file if exists logic could be added here similar to Node backend

            user.ResumeUrl = $"/uploads/resumes/{uniqueFileName}";
            user.ResumeOriginalName = file.FileName;
            user.ResumeSize = (file.Length / 1024.0 / 1024.0).ToString("F2") + " MB";
            user.ResumeUploadDate = DateTime.UtcNow;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User?> UploadProfilePictureAsync(Guid userId, IFormFile file)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return null;

            string uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "profiles");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            string uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            user.ProfilePictureUrl = $"/uploads/profiles/{uniqueFileName}";
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User?> GetUserByIdAsync(Guid userId)
        {
            return await _context.Users.FindAsync(userId);
        }
    }
}
