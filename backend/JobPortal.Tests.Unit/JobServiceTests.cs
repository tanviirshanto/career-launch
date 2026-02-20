using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using JobPortal.Application.DTOs.Job;
using JobPortal.Domain.Entities;
using JobPortal.Infrastructure.Persistence;
using JobPortal.Infrastructure.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace JobPortal.Tests.Unit
{
    public class JobServiceTests
    {
        private JobPortalDbContext CreateContext()
        {
            var services = new ServiceCollection();
            services.AddDbContext<JobPortalDbContext>(options =>
                options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
            
            var serviceProvider = services.BuildServiceProvider();
            return serviceProvider.GetRequiredService<JobPortalDbContext>();
        }

        [Fact]
        public async Task CreateJobAsync_ShouldCreateJobWithSlug()
        {
            // Arrange
            using var context = CreateContext();
            var service = new JobService(context);
            var companyId = Guid.NewGuid();
            var dto = new CreateJobDto
            {
                Title = "Software Engineer",
                Type = "Full Time",
                Location = "New York",
                Description = "Awesome job description that is long enough",
                Skills = new List<string> { "C#", ".NET" }
            };

            // Act
            var result = await service.CreateJobAsync(companyId, dto);

            // Assert
            result.Should().NotBeNull();
            result.Title.Should().Be(dto.Title);
            result.Slug.Should().Be("software-engineer");
            result.CompanyId.Should().Be(companyId);
            context.Jobs.Count().Should().Be(1);
        }

        [Fact]
        public async Task GetJobsAsync_ShouldFilterBySearch()
        {
            // Arrange
            using var context = CreateContext();
            var company = new Company { Id = Guid.NewGuid(), Name = "Test Co", Email = "test@test.com", Password = "hash", Role = "COMPANY", Slug = "test-co" };
            context.Companies.Add(company);
            context.Jobs.AddRange(new List<Job>
            {
                new Job { Id = Guid.NewGuid(), CompanyId = company.Id, Title = "C# Developer", Slug = "csharp-dev", Status = "Active", Skills = new List<string>{"C#"}, CreatedAt = DateTime.UtcNow, ExperienceLevel = "Junior", Type = "Full Time" },
                new Job { Id = Guid.NewGuid(), CompanyId = company.Id, Title = "Java Developer", Slug = "java-dev", Status = "Active", Skills = new List<string>{"Java"}, CreatedAt = DateTime.UtcNow, ExperienceLevel = "Senior", Type = "Full Time" }
            });
            await context.SaveChangesAsync();
            var service = new JobService(context);

            // Act
            var (jobs, total) = await service.GetJobsAsync(1, 10, search: "java", null, null, null, null, null, null);

            // Assert
            total.Should().Be(1);
            jobs.First().Title.Should().Be("Java Developer");
        }

        [Fact]
        public async Task GetJobsAsync_ShouldFilterBySkills()
        {
            // Arrange
            using var context = CreateContext();
            var company = new Company { Id = Guid.NewGuid(), Name = "Test Co", Email = "test@test.com", Password = "hash", Role = "COMPANY", Slug = "test-co" };
            context.Companies.Add(company);
            context.Jobs.AddRange(new List<Job>
            {
                new Job { Id = Guid.NewGuid(), CompanyId = company.Id, Title = "Fullstack", Slug = "fs", Status = "Active", Skills = new List<string>{"React", "Node"}, CreatedAt = DateTime.UtcNow, ExperienceLevel = "Mid", Type = "Full Time" },
                new Job { Id = Guid.NewGuid(), CompanyId = company.Id, Title = "Backend", Slug = "be", Status = "Active", Skills = new List<string>{"C#", "SQL"}, CreatedAt = DateTime.UtcNow, ExperienceLevel = "Mid", Type = "Full Time" }
            });
            await context.SaveChangesAsync();
            var service = new JobService(context);

            // Act
            var (jobs, total) = await service.GetJobsAsync(1, 10, null, null, null, skills: "SQL", null, null, null);

            // Assert
            total.Should().Be(1);
            jobs.First().Title.Should().Be("Backend");
        }
    }
}
