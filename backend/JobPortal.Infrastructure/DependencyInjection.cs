using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using JobPortal.Infrastructure.Persistence;
using JobPortal.Application.Interfaces;
using JobPortal.Infrastructure.Services;
using Npgsql;

namespace JobPortal.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
            dataSourceBuilder.EnableDynamicJson();
            var dataSource = dataSourceBuilder.Build();

            services.AddSingleton(dataSource);

            services.AddDbContext<JobPortalDbContext>((sp, options) =>
                options.UseNpgsql(
                    sp.GetRequiredService<NpgsqlDataSource>(),
                    b => b.MigrationsAssembly(typeof(JobPortalDbContext).Assembly.FullName)));

            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ICompanyService, CompanyService>();
            services.AddScoped<IJobService, JobService>();
            services.AddScoped<IApplicationService, ApplicationService>();

            return services;
        }
    }
}
