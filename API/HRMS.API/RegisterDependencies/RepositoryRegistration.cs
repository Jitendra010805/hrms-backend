using LeaveFeature.Infrastructure;
using TodoFeature.Infrastructure;
using CoreFeature.Infrastructure;

namespace HRMS.API.RegisterDependencies
{
    public static class RepositoryRegistration
    {
        public static IServiceCollection AddModulesDependencyInjection(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddTodoDependency(configuration);
            services.AddLeaveDependency(configuration);
            services.AddCoreDependency(configuration);
            return services;
        }
    }
}
