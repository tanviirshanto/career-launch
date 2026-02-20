using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using JobPortal.Application.DTOs.Auth;
using JobPortal.Application.Interfaces;
using JobPortal.Domain.Entities;
using JobPortal.Infrastructure.Persistence;

namespace JobPortal.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly JobPortalDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(JobPortalDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<(AuthResponseDto Data, string Token)> RegisterAsync(RegisterDto dto)
        {
            if (dto.Role == "USER")
            {
                if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                    throw new Exception("User already exists");

                var user = new User
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                    Role = "USER",
                    Title = dto.Title
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                var token = GenerateToken(user.Id, "USER");
                var response = new AuthResponseDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Role = user.Role
                };

                return (response, token);
            }
            else if (dto.Role == "COMPANY")
            {
                if (await _context.Companies.AnyAsync(c => c.Email == dto.Email))
                    throw new Exception("Company already exists");

                // Generate unique slug
                string slug = GenerateSlug(dto.Name);
                if (await _context.Companies.AnyAsync(c => c.Slug == slug))
                {
                    int counter = 1;
                    while (await _context.Companies.AnyAsync(c => c.Slug == $"{slug}-{counter}"))
                    {
                        counter++;
                    }
                    slug = $"{slug}-{counter}";
                }

                var company = new Company
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                    Role = "COMPANY",
                    Slug = slug,
                    Industry = dto.Industry
                };

                _context.Companies.Add(company);
                await _context.SaveChangesAsync();

                var token = GenerateToken(company.Id, "COMPANY");
                var response = new AuthResponseDto
                {
                    Id = company.Id,
                    Name = company.Name,
                    Email = company.Email,
                    Role = company.Role,
                    Slug = company.Slug
                };

                return (response, token);
            }
            else
            {
                throw new Exception("Invalid role");
            }
        }

        public async Task<(AuthResponseDto Data, string Token)> LoginAsync(LoginDto dto)
        {
            if (dto.Role == "USER")
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
                if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
                    throw new Exception("Invalid credentials");

                var token = GenerateToken(user.Id, "USER");
                var response = new AuthResponseDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Role = user.Role
                };
                return (response, token);
            }
            else if (dto.Role == "COMPANY")
            {
                var company = await _context.Companies.FirstOrDefaultAsync(c => c.Email == dto.Email);
                if (company == null || !BCrypt.Net.BCrypt.Verify(dto.Password, company.Password))
                    throw new Exception("Invalid credentials");

                var token = GenerateToken(company.Id, "COMPANY");
                var response = new AuthResponseDto
                {
                    Id = company.Id,
                    Name = company.Name,
                    Email = company.Email,
                    Role = company.Role
                };
                return (response, token);
            }
            else
            {
                throw new Exception("Invalid role");
            }
        }

        public async Task<object?> GetMeAsync(Guid userId, string role)
        {
            if (role == "USER")
            {
                return await _context.Users.FindAsync(userId);
            }
            else if (role == "COMPANY")
            {
                return await _context.Companies.FindAsync(userId);
            }
            return null;
        }

        private string GenerateToken(Guid id, string role)
        {
            var claims = new[]
            {
                new Claim("id", id.ToString()),
                new Claim(ClaimTypes.Role, role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtSettings:Secret"] ?? "SuperSecretKey1234567890!!"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expiryDays = double.Parse(_configuration["JwtSettings:ExpiryDays"] ?? "1");

            var token = new JwtSecurityToken(
                issuer: _configuration["JwtSettings:Issuer"],
                audience: _configuration["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.Now.AddDays(expiryDays),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private string GenerateSlug(string name)
        {
            return name.ToLower()
                .Replace(" ", "-")
                .Replace(".", "")
                .Replace(",", "")
                .Replace("&", "and")
                .Trim('-');
        }
    }
}
