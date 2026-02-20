using System;
using System.Data.SQLite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using JobPortal.Infrastructure.Persistence;
using JobPortal.Domain.Entities;
using JobPortal.Domain.Common;
using Newtonsoft.Json;

namespace JobPortal.Migrator
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Starting Migration...");

            // SQLite Connection String
            string sqlitePath = @"q:\Angular\job-portal\backend\database.sqlite";
            string sqliteConnectionString = $"Data Source={sqlitePath};Version=3;DateTimeFormat=String;";


            // PostgreSQL Connection String (Same as API)
            string pgConnectionString = "Host=localhost;Database=JobPortalDb;Username=postgres;Password=1234";

            // Setup EF Core Context
            var optionsBuilder = new DbContextOptionsBuilder<JobPortalDbContext>();
            optionsBuilder.UseNpgsql(pgConnectionString);
            
            using var context = new JobPortalDbContext(optionsBuilder.Options);

            // Ensure Database is Clean for Migration
            Console.WriteLine("Cleaning Database...");
            await context.Database.EnsureDeletedAsync();
            await context.Database.MigrateAsync();
            Console.WriteLine("Database Created and Migrated.");

            Console.WriteLine("Connecting to SQLite...");
            using var sqliteConn = new SQLiteConnection(sqliteConnectionString);
            sqliteConn.Open();

            // 1. Migrate Users
            Console.WriteLine("Migrating Users...");
            await MigrateUsers(sqliteConn, context);

            // 2. Migrate Companies
            Console.WriteLine("Migrating Companies...");
            await MigrateCompanies(sqliteConn, context);

            // 3. Migrate Jobs
            Console.WriteLine("Migrating Jobs...");
            await MigrateJobs(sqliteConn, context);

            // 4. Migrate Applications
            Console.WriteLine("Migrating Applications...");
            await MigrateApplications(sqliteConn, context);

            Console.WriteLine("Migration Completed Successfully!");
        }

        static async Task MigrateUsers(SQLiteConnection sqliteConn, JobPortalDbContext context)
        {
            // Explicitly cast datetime and UUID columns to TEXT to avoid driver parsing errors
            string sql = @"SELECT 
                CAST(id AS TEXT) as id, name, email, password, role, title, bio, city, state, country, zipCode, location, phone, 
                portfolioUrl, linkedinUrl, githubUrl, resumeUrl, resumeOriginalName, resumeSize, 
                CAST(resumeUploadDate AS TEXT) as resumeUploadDate, 
                profilePictureUrl, experienceLevel, 
                CAST(createdAt AS TEXT) as createdAt, 
                CAST(updatedAt AS TEXT) as updatedAt, 
                skills, experience, education 
                FROM Users";

            using var cmd = new SQLiteCommand(sql, sqliteConn);
            using var reader = cmd.ExecuteReader();

            var users = new List<User>();
            var seenEmails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            while (reader.Read())
            {
                var email = reader["email"]?.ToString()?.Trim();
                if (string.IsNullOrWhiteSpace(email) || seenEmails.Contains(email))
                {
                    Console.WriteLine($"Skipping duplicate or empty email user: {email}");
                    continue;
                }
                seenEmails.Add(email);

                var user = new User
                {
                    Id = ParseGuid(reader["id"]),
                    Name = reader["name"].ToString(),
                    Email = email,
                    Password = reader["password"].ToString(),
                    Role = reader["role"].ToString(),
                    Title = GetString(reader, "title"),
                    Bio = GetString(reader, "bio"),
                    City = GetString(reader, "city"),
                    State = GetString(reader, "state"),
                    Country = GetString(reader, "country"),
                    ZipCode = GetString(reader, "zipCode"),
                    Location = GetString(reader, "location"),
                    Phone = GetString(reader, "phone"),
                    PortfolioUrl = GetString(reader, "portfolioUrl"),
                    LinkedinUrl = GetString(reader, "linkedinUrl"),
                    GithubUrl = GetString(reader, "githubUrl"),
                    ResumeUrl = GetString(reader, "resumeUrl"),
                    ResumeOriginalName = GetString(reader, "resumeOriginalName"),
                    ResumeSize = GetString(reader, "resumeSize"),
                    ResumeUploadDate = GetDateTime(reader, "resumeUploadDate"),
                    ProfilePictureUrl = GetString(reader, "profilePictureUrl"),
                    ExperienceLevel = GetString(reader, "experienceLevel"),
                    CreatedAt = GetDateTime(reader, "createdAt") ?? DateTime.UtcNow,
                    UpdatedAt = GetDateTime(reader, "updatedAt") ?? DateTime.UtcNow
                };

                string skillsJson = GetString(reader, "skills") ?? "[]";
                string expJson = GetString(reader, "experience") ?? "[]";
                string eduJson = GetString(reader, "education") ?? "[]";

                try { user.Skills = JsonConvert.DeserializeObject<List<string>>(skillsJson) ?? new(); } catch { }
                try { user.Experience = JsonConvert.DeserializeObject<List<Experience>>(expJson) ?? new(); } catch { }
                try { user.Education = JsonConvert.DeserializeObject<List<Education>>(eduJson) ?? new(); } catch { }

                users.Add(user);
            }



            // Insert one by one to isolate failures
            int success = 0;
            int failed = 0;
            foreach (var user in users)
            {
                try
                {
                    context.Users.Add(user);
                    await context.SaveChangesAsync();
                    success++;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to migrate user {user.Email}: {ex.InnerException?.Message ?? ex.Message}");
                    // Detach the failed entity so it doesn't block subsequent saves
                    context.Entry(user).State = EntityState.Detached;
                    failed++;
                }
            }
            Console.WriteLine($"Migrated {success} users. Failed: {failed}");
        }

        static async Task MigrateCompanies(SQLiteConnection sqliteConn, JobPortalDbContext context)
        {
            string sql = @"SELECT 
                CAST(id AS TEXT) as id, name, slug, email, password, role, industry, description, location, city, state, country, phone, 
                socialLinks, websiteUrl, hrEmail, infoEmail, logoUrl, employeeCount, foundedYear, 
                CAST(createdAt AS TEXT) as createdAt, 
                CAST(updatedAt AS TEXT) as updatedAt 
                FROM Companies";

            using var cmd = new SQLiteCommand(sql, sqliteConn);
            using var reader = cmd.ExecuteReader();

            var companies = new List<Company>();
            var seenEmails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var seenSlugs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            while (reader.Read())
            {
                var email = reader["email"]?.ToString()?.Trim();
                var slug = reader["slug"]?.ToString()?.Trim();

                if (string.IsNullOrWhiteSpace(email) || seenEmails.Contains(email))
                {
                    Console.WriteLine($"Skipping duplicate company email: {email}");
                    continue;
                }
                 if (string.IsNullOrWhiteSpace(slug) || seenSlugs.Contains(slug))
                {
                    Console.WriteLine($"Skipping duplicate company slug: {slug}");
                    continue;
                }
                seenEmails.Add(email);
                seenSlugs.Add(slug);

                var company = new Company
                {
                    Id = ParseGuid(reader["id"]),
                    Name = reader["name"].ToString(),
                    Slug = slug,
                    Email = email,
                    Password = reader["password"].ToString(),
                    Role = reader["role"].ToString(),
                    Industry = GetString(reader, "industry"),
                    Description = GetString(reader, "description"),
                    Location = GetString(reader, "location"),
                    City = GetString(reader, "city"),
                    State = GetString(reader, "state"),
                    Country = GetString(reader, "country"),
                    Phone = GetString(reader, "phone"),
                    WebsiteUrl = GetString(reader, "websiteUrl"),
                    HrEmail = GetString(reader, "hrEmail"),
                    InfoEmail = GetString(reader, "infoEmail"),
                    LogoUrl = GetString(reader, "logoUrl"),
                    EmployeeCount = GetString(reader, "employeeCount"),
                    FoundedYear = reader["foundedYear"] != DBNull.Value ? Convert.ToInt32(reader["foundedYear"]) : null,
                    CreatedAt = GetDateTime(reader, "createdAt") ?? DateTime.UtcNow,
                    UpdatedAt = GetDateTime(reader, "updatedAt") ?? DateTime.UtcNow
                };

                string socialJson = GetString(reader, "socialLinks") ?? "{}";
                try { company.SocialLinks = JsonConvert.DeserializeObject<SocialLinks>(socialJson) ?? new(); } catch { }

                companies.Add(company);
            }



            int success = 0;
            int failed = 0;
            foreach (var company in companies)
            {
                try
                {
                    context.Companies.Add(company);
                    await context.SaveChangesAsync();
                    success++;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to migrate company {company.Name}: {ex.InnerException?.Message ?? ex.Message}");
                    context.Entry(company).State = EntityState.Detached;
                    failed++;
                }
            }
            Console.WriteLine($"Migrated {success} companies. Failed: {failed}");
        }

        static async Task MigrateJobs(SQLiteConnection sqliteConn, JobPortalDbContext context)
        {
            string sql = @"SELECT 
                CAST(id AS TEXT) as id, CAST(companyId AS TEXT) as companyId, title, slug, type, workMode, location, salaryMin, salaryMax, salaryPeriod, 
                description, category, experienceLevel, requirements, benefits, 
                CAST(deadline AS TEXT) as deadline, 
                vacancies, status, skills, 
                CAST(createdAt AS TEXT) as createdAt, 
                CAST(updatedAt AS TEXT) as updatedAt 
                FROM Jobs";

            using var cmd = new SQLiteCommand(sql, sqliteConn);
            using var reader = cmd.ExecuteReader();

            var jobs = new List<Job>();
            var seenSlugs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            while (reader.Read())
            {
                var slug = reader["slug"]?.ToString()?.Trim();
                if (string.IsNullOrWhiteSpace(slug) || seenSlugs.Contains(slug))
                {
                     // Job Slugs might not be unique globally? 
                     // In Job.js: slug: { type: DataTypes.STRING, unique: true }
                     // So they must be unique.
                     Console.WriteLine($"Skipping duplicate job slug: {slug}");
                     continue;
                }
                seenSlugs.Add(slug);

                var job = new Job
                {
                    Id = ParseGuid(reader["id"]),
                    CompanyId = ParseGuid(reader["companyId"]),
                    Title = reader["title"].ToString(),
                    Slug = slug,
                    Type = reader["type"].ToString(),
                    WorkMode = reader["workMode"].ToString(),
                    Location = reader["location"].ToString(),
                    SalaryMin = reader["salaryMin"] != DBNull.Value ? Convert.ToInt32(reader["salaryMin"]) : null,
                    SalaryMax = reader["salaryMax"] != DBNull.Value ? Convert.ToInt32(reader["salaryMax"]) : null,
                    SalaryPeriod = GetString(reader, "salaryPeriod"),
                    Description = reader["description"].ToString(),
                    Category = GetString(reader, "category"),
                    ExperienceLevel = GetString(reader, "experienceLevel"),
                    Requirements = GetString(reader, "requirements"),
                    Benefits = GetString(reader, "benefits"),
                    Deadline = GetDateTime(reader, "deadline"),
                    Vacancies = Convert.ToInt32(reader["vacancies"]),
                    Status = GetString(reader, "status") ?? "Active",
                    CreatedAt = GetDateTime(reader, "createdAt") ?? DateTime.UtcNow,
                    UpdatedAt = GetDateTime(reader, "updatedAt") ?? DateTime.UtcNow
                };

                string skillsJson = GetString(reader, "skills") ?? "[]";
                try { job.Skills = JsonConvert.DeserializeObject<List<string>>(skillsJson) ?? new(); } catch { }

                jobs.Add(job);
            }



            int success = 0;
            int failed = 0;
            foreach (var job in jobs)
            {
                try
                {
                    context.Jobs.Add(job);
                    await context.SaveChangesAsync();
                    success++;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to migrate job {job.Title}: {ex.InnerException?.Message ?? ex.Message}");
                    context.Entry(job).State = EntityState.Detached;
                    failed++;
                }
            }
            Console.WriteLine($"Migrated {success} jobs. Failed: {failed}");
        }

        static async Task MigrateApplications(SQLiteConnection sqliteConn, JobPortalDbContext context)
        {
            string sql = @"SELECT 
                CAST(id AS TEXT) as id, CAST(jobId AS TEXT) as jobId, CAST(userId AS TEXT) as userId, status, coverLetter, resumeUrl, 
                CAST(createdAt AS TEXT) as createdAt, 
                CAST(updatedAt AS TEXT) as updatedAt 
                FROM Applications";

            using var cmd = new SQLiteCommand(sql, sqliteConn);
            using var reader = cmd.ExecuteReader();

            var apps = new List<JobPortal.Domain.Entities.JobApplication>();
            while (reader.Read())
            {
                var app = new JobPortal.Domain.Entities.JobApplication
                {
                    Id = ParseGuid(reader["id"]),
                    JobId = ParseGuid(reader["jobId"]),
                    UserId = ParseGuid(reader["userId"]),
                    Status = GetString(reader, "status") ?? "New",
                    CoverLetter = GetString(reader, "coverLetter"),
                    ResumeUrl = GetString(reader, "resumeUrl"),
                    CreatedAt = GetDateTime(reader, "createdAt") ?? DateTime.UtcNow,
                    UpdatedAt = GetDateTime(reader, "updatedAt") ?? DateTime.UtcNow
                };

                apps.Add(app);
            }



            int success = 0;
            int failed = 0;
            foreach (var app in apps)
            {
                try
                {
                    context.Applications.Add(app);
                    await context.SaveChangesAsync();
                    success++;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to migrate application {app.Id}: {ex.InnerException?.Message ?? ex.Message}");
                    context.Entry(app).State = EntityState.Detached;
                    failed++;
                }
            }
            Console.WriteLine($"Migrated {success} applications. Failed: {failed}");
        }


        // Helpers
        static Guid ParseGuid(object value)
        {
            if (value == DBNull.Value || value == null) return Guid.NewGuid();
            if (Guid.TryParse(value.ToString(), out var guid)) return guid;
            
            // Try parsing bytes if stored as blob
            if (value is byte[] bytes && bytes.Length == 16)
                return new Guid(bytes);

            return Guid.NewGuid(); // Fallback
        }

        static string? GetString(SQLiteDataReader reader, string column)
        {
            return reader[column] != DBNull.Value ? reader[column].ToString() : null;
        }

        static DateTime? GetDateTime(SQLiteDataReader reader, string column)
        {
            if (reader[column] == DBNull.Value) return null;
            
            var val = reader[column];
            string str = val.ToString();

            if (string.IsNullOrWhiteSpace(str)) return null;

            if (DateTime.TryParse(str, out var parsed)) return parsed.ToUniversalTime();
            
            return null;
        }

    }
}
