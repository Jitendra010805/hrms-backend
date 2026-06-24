using HRMS.Core.Postgres.Interfaces;
using CoreFeature.Application.Repository;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CoreFeature.Infrastructure
{
    public static class ConfigureServiceExtension
    {
        public static IServiceCollection AddCoreDependency(this IServiceCollection services, IConfiguration configuration)
        {
            services.TryAddEnumerable(ServiceDescriptor.Scoped<IPostgresEntityConfigurator, EmployeeEntityConfigurator>());
            services.TryAddEnumerable(ServiceDescriptor.Scoped<IPostgresEntityConfigurator, OnboardingEmployeeEntityConfigurator>());
            services.TryAddEnumerable(ServiceDescriptor.Scoped<IPostgresEntityConfigurator, AttendanceRecordEntityConfigurator>());
            services.TryAddEnumerable(ServiceDescriptor.Scoped<IPostgresEntityConfigurator, PayslipEntityConfigurator>());
            services.TryAddEnumerable(ServiceDescriptor.Scoped<IPostgresEntityConfigurator, UserDocumentEntityConfigurator>());
            services.TryAddEnumerable(ServiceDescriptor.Scoped<IPostgresEntityConfigurator, ExpenseClaimEntityConfigurator>());
            services.TryAddEnumerable(ServiceDescriptor.Scoped<IPostgresEntityConfigurator, OKRGoalEntityConfigurator>());
            services.TryAddEnumerable(ServiceDescriptor.Scoped<IPostgresEntityConfigurator, PerformanceReviewEntityConfigurator>());
            services.TryAddEnumerable(ServiceDescriptor.Scoped<IPostgresEntityConfigurator, EmployeeContributionEntityConfigurator>());
            services.TryAddEnumerable(ServiceDescriptor.Scoped<IPostgresEntityConfigurator, TrainingModuleEntityConfigurator>());
            services.TryAddEnumerable(ServiceDescriptor.Scoped<IPostgresEntityConfigurator, JobPostingEntityConfigurator>());
            services.TryAddEnumerable(ServiceDescriptor.Scoped<IPostgresEntityConfigurator, JobCandidateEntityConfigurator>());
            services.TryAddEnumerable(ServiceDescriptor.Scoped<IPostgresEntityConfigurator, SocialRecognitionEntityConfigurator>());
            services.TryAddEnumerable(ServiceDescriptor.Scoped<IPostgresEntityConfigurator, AnnouncementEntityConfigurator>());
            services.TryAddEnumerable(ServiceDescriptor.Scoped<IPostgresEntityConfigurator, ValueContributionEntityConfigurator>());

            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IOnboardingRepository, OnboardingRepository>();
            services.AddScoped<IAttendanceRepository, AttendanceRepository>();
            services.AddScoped<IPayslipRepository, PayslipRepository>();
            services.AddScoped<IUserDocumentRepository, UserDocumentRepository>();
            services.AddScoped<IExpenseClaimRepository, ExpenseClaimRepository>();
            services.AddScoped<IOKRGoalRepository, OKRGoalRepository>();
            services.AddScoped<IPerformanceReviewRepository, PerformanceReviewRepository>();
            services.AddScoped<IEmployeeContributionRepository, EmployeeContributionRepository>();
            services.AddScoped<ITrainingModuleRepository, TrainingModuleRepository>();
            services.AddScoped<IJobPostingRepository, JobPostingRepository>();
            services.AddScoped<IJobCandidateRepository, JobCandidateRepository>();
            services.AddScoped<ISocialRecognitionRepository, SocialRecognitionRepository>();
            services.AddScoped<IAnnouncementRepository, AnnouncementRepository>();
            services.AddScoped<IValueContributionRepository, ValueContributionRepository>();

            return services;
        }
    }
}
