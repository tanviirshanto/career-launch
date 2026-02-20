using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using JobPortal.Application.DTOs.User;
using JobPortal.Domain.Entities;

namespace JobPortal.Application.Interfaces
{
    public interface IUserService
    {
        Task<User?> GetUserProfileAsync(Guid userId);
        Task<User?> UpdateUserProfileAsync(Guid userId, UpdateUserDto dto);
        Task<User?> UploadResumeAsync(Guid userId, IFormFile file);
        Task<User?> UploadProfilePictureAsync(Guid userId, IFormFile file);
        Task<User?> GetUserByIdAsync(Guid userId);
    }
}
