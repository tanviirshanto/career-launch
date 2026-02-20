using Microsoft.Extensions.DependencyInjection;

namespace JobPortal.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Register application services, validators, automapper here
            return services;
        }
    }
}
