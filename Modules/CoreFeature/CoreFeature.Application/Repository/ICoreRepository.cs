using HRMS.Core.Postgres.Repositories;
using CoreFeature.Domain;
using CoreFeature.Application.DTO;

namespace CoreFeature.Application.Repository
{
    public interface IOnboardingRepository : IPostgresRepository<OnboardingEmployee>
    {
        Task<OnboardingEmployee?> GetOnboardingByUserIdAsync(string userId);
        Task<OnboardingEmployee?> GetOnboardingByUserIdWithTrackingAsync(string userId);
        Task UpdateOnboardingAsync(OnboardingEmployee onboarding);
    }

    public interface IEmployeeRepository : IPostgresRepository<Employee>
    {
        Task<(IEnumerable<Employee> result, int count)> GetTeamMembersWithCountAsync(GetTeamMembersRequest request);
    }

    public interface IAttendanceRepository : IPostgresRepository<AttendanceRecord>
    {
        Task<AttendanceRecord?> GetActiveRecordForUserAsync(string userId, DateTime date);
        Task<(IEnumerable<AttendanceRecord> result, int count)> GetAttendanceRecordsWithCountAsync(GetAttendanceRequest request);
    }

    public interface IPayslipRepository : IPostgresRepository<Payslip>
    {
        Task<(IEnumerable<Payslip> result, int count)> GetPayslipsWithCountAsync(GetPayslipsRequest request);
    }

    public interface IUserDocumentRepository : IPostgresRepository<UserDocument>
    {
        Task<(IEnumerable<UserDocument> result, int count)> GetUserDocumentsWithCountAsync(GetUserDocumentsRequest request);
    }

    public interface IExpenseClaimRepository : IPostgresRepository<ExpenseClaim>
    {
        Task<(IEnumerable<ExpenseClaim> result, int count)> GetExpenseClaimsWithCountAsync(GetExpensesRequest request);
    }

    public interface IOKRGoalRepository : IPostgresRepository<OKRGoal>
    {
        Task<(IEnumerable<OKRGoal> result, int count)> GetOKRGoalsWithCountAsync(GetOKRGoalsRequest request);
    }

    public interface IPerformanceReviewRepository : IPostgresRepository<PerformanceReview>
    {
        Task<(IEnumerable<PerformanceReview> result, int count)> GetPerformanceReviewsWithCountAsync(GetPerformanceReviewsRequest request);
    }

    public interface IEmployeeContributionRepository : IPostgresRepository<EmployeeContribution>
    {
        Task<(IEnumerable<EmployeeContribution> result, int count)> GetContributionsWithCountAsync(GetContributionsRequest request);
    }

    public interface ITrainingModuleRepository : IPostgresRepository<TrainingModule>
    {
        Task<(IEnumerable<TrainingModule> result, int count)> GetTrainingModulesWithCountAsync(GetTrainingModulesRequest request);
    }

    public interface IJobPostingRepository : IPostgresRepository<JobPosting>
    {
        Task<(IEnumerable<JobPosting> result, int count)> GetJobPostingsWithCountAsync(GetJobPostingsRequest request);
    }

    public interface IJobCandidateRepository : IPostgresRepository<JobCandidate>
    {
        Task<(IEnumerable<JobCandidate> result, int count)> GetJobCandidatesWithCountAsync(GetJobCandidatesRequest request);
    }

    public interface ISocialRecognitionRepository : IPostgresRepository<SocialRecognition>
    {
        Task<(IEnumerable<SocialRecognition> result, int count)> GetSocialRecognitionsWithCountAsync(GetSocialRecognitionsRequest request);
    }

    public interface IAnnouncementRepository : IPostgresRepository<Announcement>
    {
        Task<(IEnumerable<Announcement> result, int count)> GetAnnouncementsWithCountAsync(GetAnnouncementsRequest request);
    }

    public interface IValueContributionRepository : IPostgresRepository<ValueContribution>
    {
        Task<(IEnumerable<ValueContribution> result, int count)> GetValueContributionsWithCountAsync(GetValueContributionsRequest request);
    }
}
