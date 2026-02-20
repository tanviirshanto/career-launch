using System;
using System.Threading.Tasks;
using FluentAssertions;
using JobPortal.Application.DTOs.Auth;
using JobPortal.Domain.Entities;
using JobPortal.Infrastructure.Persistence;
using JobPortal.Infrastructure.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;

namespace JobPortal.Tests.Unit
{
    public class AuthServiceTests
    {
        private JobPortalDbContext CreateContext()
        {
            var services = new ServiceCollection();
            services.AddDbContext<JobPortalDbContext>(options =>
                options.UseInMemoryDatabase(Guid.NewGuid().ToString()));

            var serviceProvider = services.BuildServiceProvider();
            return serviceProvider.GetRequiredService<JobPortalDbContext>();
        }

        private Mock<IConfiguration> CreateMockConfig()
        {
            var mock = new Mock<IConfiguration>();
            mock.Setup(c => c["JwtSettings:Secret"]).Returns("SuperSecretKey1234567890!!");
            mock.Setup(c => c["JwtSettings:Issuer"]).Returns("TestIssuer");
            mock.Setup(c => c["JwtSettings:Audience"]).Returns("TestAudience");
            mock.Setup(c => c["JwtSettings:ExpiryDays"]).Returns("1");
            return mock;
        }

        [Fact]
        public async Task RegisterAsync_ShouldCreateUserAndReturnToken()
        {
            // Arrange
            using var context = CreateContext();
            var mockConfig = CreateMockConfig();
            var service = new AuthService(context, mockConfig.Object);
            var dto = new RegisterDto
            {
                Name = "Test User",
                Email = "test@user.com",
                Password = "password123",
                Role = "USER"
            };

            // Act
            var (data, token) = await service.RegisterAsync(dto);

            // Assert
            data.Should().NotBeNull();
            data.Email.Should().Be(dto.Email);
            token.Should().NotBeNullOrEmpty();
            context.Users.Count().Should().Be(1);
        }

        [Fact]
        public async Task LoginAsync_ShouldReturnToken_WhenCredentialsValid()
        {
            // Arrange
            using var context = CreateContext();
            var passwordHash = BCrypt.Net.BCrypt.HashPassword("password123");
            var user = new User { Id = Guid.NewGuid(), Email = "login@test.com", Password = passwordHash, Role = "USER", Name = "Login User" };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            var mockConfig = CreateMockConfig();
            var service = new AuthService(context, mockConfig.Object);
            var dto = new LoginDto { Email = "login@test.com", Password = "password123", Role = "USER" };

            // Act
            var (data, token) = await service.LoginAsync(dto);

            // Assert
            data.Should().NotBeNull();
            token.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task LoginAsync_ShouldThrow_WhenPasswordInvalid()
        {
            // Arrange
            using var context = CreateContext();
            var passwordHash = BCrypt.Net.BCrypt.HashPassword("password123");
            var user = new User { Id = Guid.NewGuid(), Email = "fail@test.com", Password = passwordHash, Role = "USER", Name = "Fail User" };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            var mockConfig = CreateMockConfig();
            var service = new AuthService(context, mockConfig.Object);
            var dto = new LoginDto { Email = "fail@test.com", Password = "wrongpassword", Role = "USER" };

            // Act
            Func<Task> act = async () => await service.LoginAsync(dto);

            // Assert
            await act.Should().ThrowAsync<Exception>().WithMessage("Invalid credentials");
        }
    }
}
