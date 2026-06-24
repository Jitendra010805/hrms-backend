using HRMS.Core.Postgres.Helper;
using HRMS.Core.Postgres.Data;
using HRMS.Core.Postgres.Interfaces;
using HRMS.Core.Postgres.Repositories;
using HRMS.Core.Telemetry;
using CoreFeature.Application.DTO;
using CoreFeature.Application.Repository;
using CoreFeature.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace CoreFeature.Infrastructure
{
    public class EmployeeEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.ToTable("Employee");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.FullName).HasMaxLength(256);
                entity.Property(e => e.Designation).HasMaxLength(256);
                entity.Property(e => e.Department).HasMaxLength(256);
                entity.Property(e => e.EmploymentStatus).HasMaxLength(64);
                entity.Property(e => e.Email).HasMaxLength(256);
                entity.HasIndex(e => e.DocumentType);
                entity.HasIndex(e => e.ManagerUserId);
            });
        }
    }

    public class OnboardingEmployeeEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OnboardingEmployee>(entity =>
            {
                entity.ToTable("OnboardingEmployee");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.UserId).HasMaxLength(128);
                entity.HasIndex(e => e.DocumentType);
                entity.HasIndex(e => e.UserId);

                entity.OwnsMany(e => e.Tasks, t => { t.ToJson(); });
                entity.OwnsMany(e => e.WelcomeMessages, w => { w.ToJson(); });
                entity.OwnsOne(e => e.RelocationInfo, r => 
                { 
                    r.ToJson();
                    r.OwnsMany(rs => rs.Tickets);
                });
                entity.OwnsMany(e => e.TeamIntroductions, ti => { ti.ToJson(); });
            });
        }
    }

    public class EmployeeRepository : PostgresDbRepository<Employee>, IEmployeeRepository
    {
        public EmployeeRepository(
            PostgresDbContext context,
            ILogger<EmployeeRepository> logger,
            ITelemetryService telemetryService,
            IHttpContextAccessor httpContextAccessor)
            : base(context, logger, telemetryService, httpContextAccessor)
        { }

        public override string TableName { get; } = nameof(Employee);
        public override string GenerateId(Employee entity) => Guid.NewGuid().ToString();

        public async Task<(IEnumerable<Employee> result, int count)> GetTeamMembersWithCountAsync(GetTeamMembersRequest request)
        {
            Expression<Func<Employee, bool>> filter = x => x.DocumentType == nameof(Employee);

            if (request.RequestParam != null && !string.IsNullOrEmpty(request.RequestParam.ManagerUserId))
            {
                filter = filter.And(x => x.ManagerUserId == request.RequestParam.ManagerUserId);
            }

            var orderBy = request.OrderByCriteria != null ? OrderBy(request) : x => x.ModifiedOn!;
            return await GetItemsWithCountAsync(filter, request, orderBy);
        }
    }

    public class OnboardingRepository : PostgresDbRepository<OnboardingEmployee>, IOnboardingRepository
    {
        public OnboardingRepository(
            PostgresDbContext context,
            ILogger<OnboardingRepository> logger,
            ITelemetryService telemetryService,
            IHttpContextAccessor httpContextAccessor)
            : base(context, logger, telemetryService, httpContextAccessor)
        { }

        public override string TableName { get; } = nameof(OnboardingEmployee);
        public override string GenerateId(OnboardingEmployee entity) => Guid.NewGuid().ToString();

        public async Task<OnboardingEmployee?> GetOnboardingByUserIdAsync(string userId)
        {
            return await GetItemAsync(x => x.DocumentType == nameof(OnboardingEmployee) && x.UserId == userId);
        }

        public async Task<OnboardingEmployee?> GetOnboardingByUserIdWithTrackingAsync(string userId)
        {
            return await _context.Set<OnboardingEmployee>()
                .FirstOrDefaultAsync(x => x.DocumentType == nameof(OnboardingEmployee) && x.UserId == userId);
        }

        public async Task UpdateOnboardingAsync(OnboardingEmployee onboarding)
        {
            var entry = _context.Entry(onboarding);
            if (entry.State == EntityState.Detached)
            {
                _context.Set<OnboardingEmployee>().Update(onboarding);
            }
            await _context.SaveChangesAsync();
        }
    }

    public class AttendanceRecordEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AttendanceRecord>(entity =>
            {
                entity.ToTable("AttendanceRecord");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.UserId).HasMaxLength(128);
                entity.HasIndex(e => e.DocumentType);
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.Date);
                entity.HasIndex(e => e.Status);
            });
        }
    }

    public class AttendanceRepository : PostgresDbRepository<AttendanceRecord>, IAttendanceRepository
    {
        public AttendanceRepository(
            PostgresDbContext context,
            ILogger<AttendanceRepository> logger,
            ITelemetryService telemetryService,
            IHttpContextAccessor httpContextAccessor)
            : base(context, logger, telemetryService, httpContextAccessor)
        { }

        public override string TableName { get; } = nameof(AttendanceRecord);
        public override string GenerateId(AttendanceRecord entity) => Guid.NewGuid().ToString();

        public async Task<AttendanceRecord?> GetActiveRecordForUserAsync(string userId, DateTime date)
        {
            var dateOnly = date.Date;
            return await GetItemAsync(x => x.DocumentType == nameof(AttendanceRecord) && x.UserId == userId && x.Date == dateOnly);
        }

        public async Task<(IEnumerable<AttendanceRecord> result, int count)> GetAttendanceRecordsWithCountAsync(GetAttendanceRequest request)
        {
            Expression<Func<AttendanceRecord, bool>> filter = x => x.DocumentType == nameof(AttendanceRecord);

            if (request.RequestParam != null)
            {
                var param = request.RequestParam;
                if (!string.IsNullOrEmpty(param.UserId))
                {
                    filter = filter.And(x => x.UserId == param.UserId);
                }
                if (param.StartDate.HasValue)
                {
                    filter = filter.And(x => x.Date >= param.StartDate.Value.Date);
                }
                if (param.EndDate.HasValue)
                {
                    filter = filter.And(x => x.Date <= param.EndDate.Value.Date);
                }
                if (param.FetchExceptionsOnly.HasValue && param.FetchExceptionsOnly.Value)
                {
                    filter = filter.And(x => x.HasException == true);
                }
            }

            var orderBy = request.OrderByCriteria != null ? OrderBy(request) : x => x.Date;
            return await GetItemsWithCountAsync(filter, request, orderBy);
        }
    }

    public class PayslipEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Payslip>(entity =>
            {
                entity.ToTable("Payslip");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.UserId).HasMaxLength(128);
                entity.HasIndex(e => e.DocumentType);
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.PayPeriodStart);
            });
        }
    }

    public class UserDocumentEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserDocument>(entity =>
            {
                entity.ToTable("UserDocument");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.UserId).HasMaxLength(128);
                entity.HasIndex(e => e.DocumentType);
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.Category);
                entity.HasIndex(e => e.Status);
            });
        }
    }

    public class PayslipRepository : PostgresDbRepository<Payslip>, IPayslipRepository
    {
        public PayslipRepository(
            PostgresDbContext context,
            ILogger<PayslipRepository> logger,
            ITelemetryService telemetryService,
            IHttpContextAccessor httpContextAccessor)
            : base(context, logger, telemetryService, httpContextAccessor)
        { }

        public override string TableName { get; } = nameof(Payslip);
        public override string GenerateId(Payslip entity) => Guid.NewGuid().ToString();

        public async Task<(IEnumerable<Payslip> result, int count)> GetPayslipsWithCountAsync(GetPayslipsRequest request)
        {
            Expression<Func<Payslip, bool>> filter = x => x.DocumentType == nameof(Payslip);

            if (request.RequestParam != null && !string.IsNullOrEmpty(request.RequestParam.UserId))
            {
                filter = filter.And(x => x.UserId == request.RequestParam.UserId);
            }

            var orderBy = request.OrderByCriteria != null ? OrderBy(request) : x => x.PayDate;
            return await GetItemsWithCountAsync(filter, request, orderBy);
        }
    }

    public class UserDocumentRepository : PostgresDbRepository<UserDocument>, IUserDocumentRepository
    {
        public UserDocumentRepository(
            PostgresDbContext context,
            ILogger<UserDocumentRepository> logger,
            ITelemetryService telemetryService,
            IHttpContextAccessor httpContextAccessor)
            : base(context, logger, telemetryService, httpContextAccessor)
        { }

        public override string TableName { get; } = nameof(UserDocument);
        public override string GenerateId(UserDocument entity) => Guid.NewGuid().ToString();

        public async Task<(IEnumerable<UserDocument> result, int count)> GetUserDocumentsWithCountAsync(GetUserDocumentsRequest request)
        {
            Expression<Func<UserDocument, bool>> filter = x => x.DocumentType == nameof(UserDocument);

            if (request.RequestParam != null)
            {
                var param = request.RequestParam;
                if (!string.IsNullOrEmpty(param.UserId))
                {
                    filter = filter.And(x => x.UserId == param.UserId);
                }
                if (!string.IsNullOrEmpty(param.Status))
                {
                    filter = filter.And(x => x.Status == param.Status);
                }
                if (!string.IsNullOrEmpty(param.Category))
                {
                    filter = filter.And(x => x.Category == param.Category);
                }
            }

            var orderBy = request.OrderByCriteria != null ? OrderBy(request) : x => x.UploadedAt;
            return await GetItemsWithCountAsync(filter, request, orderBy);
        }
    }

    public class ExpenseClaimEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ExpenseClaim>(entity =>
            {
                entity.ToTable("ExpenseClaim");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.UserId).HasMaxLength(128);
                entity.HasIndex(e => e.DocumentType);
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.Status);
            });
        }
    }

    public class OKRGoalEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OKRGoal>(entity =>
            {
                entity.ToTable("OKRGoal");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.UserId).HasMaxLength(128);
                entity.HasIndex(e => e.DocumentType);
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.Quarter);
            });
        }
    }

    public class PerformanceReviewEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PerformanceReview>(entity =>
            {
                entity.ToTable("PerformanceReview");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.UserId).HasMaxLength(128);
                entity.HasIndex(e => e.DocumentType);
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.ReviewPeriod);
            });
        }
    }

    public class ExpenseClaimRepository : PostgresDbRepository<ExpenseClaim>, IExpenseClaimRepository
    {
        public ExpenseClaimRepository(
            PostgresDbContext context,
            ILogger<ExpenseClaimRepository> logger,
            ITelemetryService telemetryService,
            IHttpContextAccessor httpContextAccessor)
            : base(context, logger, telemetryService, httpContextAccessor)
        { }

        public override string TableName { get; } = nameof(ExpenseClaim);
        public override string GenerateId(ExpenseClaim entity) => Guid.NewGuid().ToString();

        public async Task<(IEnumerable<ExpenseClaim> result, int count)> GetExpenseClaimsWithCountAsync(GetExpensesRequest request)
        {
            Expression<Func<ExpenseClaim, bool>> filter = x => x.DocumentType == nameof(ExpenseClaim);

            if (request.RequestParam != null)
            {
                var param = request.RequestParam;
                if (!string.IsNullOrEmpty(param.UserId))
                {
                    filter = filter.And(x => x.UserId == param.UserId);
                }
                if (!string.IsNullOrEmpty(param.Status))
                {
                    filter = filter.And(x => x.Status == param.Status);
                }
                if (!string.IsNullOrEmpty(param.Category))
                {
                    filter = filter.And(x => x.Category == param.Category);
                }
            }

            var orderBy = request.OrderByCriteria != null ? OrderBy(request) : x => x.ClaimDate;
            return await GetItemsWithCountAsync(filter, request, orderBy);
        }
    }

    public class OKRGoalRepository : PostgresDbRepository<OKRGoal>, IOKRGoalRepository
    {
        public OKRGoalRepository(
            PostgresDbContext context,
            ILogger<OKRGoalRepository> logger,
            ITelemetryService telemetryService,
            IHttpContextAccessor httpContextAccessor)
            : base(context, logger, telemetryService, httpContextAccessor)
        { }

        public override string TableName { get; } = nameof(OKRGoal);
        public override string GenerateId(OKRGoal entity) => Guid.NewGuid().ToString();

        public async Task<(IEnumerable<OKRGoal> result, int count)> GetOKRGoalsWithCountAsync(GetOKRGoalsRequest request)
        {
            Expression<Func<OKRGoal, bool>> filter = x => x.DocumentType == nameof(OKRGoal);

            if (request.RequestParam != null)
            {
                var param = request.RequestParam;
                if (!string.IsNullOrEmpty(param.UserId))
                {
                    filter = filter.And(x => x.UserId == param.UserId);
                }
                if (!string.IsNullOrEmpty(param.Quarter))
                {
                    filter = filter.And(x => x.Quarter == param.Quarter);
                }
            }

            var orderBy = request.OrderByCriteria != null ? OrderBy(request) : x => x.CreatedOn!;
            return await GetItemsWithCountAsync(filter, request, orderBy);
        }
    }

    public class PerformanceReviewRepository : PostgresDbRepository<PerformanceReview>, IPerformanceReviewRepository
    {
        public PerformanceReviewRepository(
            PostgresDbContext context,
            ILogger<PerformanceReviewRepository> logger,
            ITelemetryService telemetryService,
            IHttpContextAccessor httpContextAccessor)
            : base(context, logger, telemetryService, httpContextAccessor)
        { }

        public override string TableName { get; } = nameof(PerformanceReview);
        public override string GenerateId(PerformanceReview entity) => Guid.NewGuid().ToString();

        public async Task<(IEnumerable<PerformanceReview> result, int count)> GetPerformanceReviewsWithCountAsync(GetPerformanceReviewsRequest request)
        {
            Expression<Func<PerformanceReview, bool>> filter = x => x.DocumentType == nameof(PerformanceReview);

            if (request.RequestParam != null)
            {
                var param = request.RequestParam;
                if (!string.IsNullOrEmpty(param.UserId))
                {
                    filter = filter.And(x => x.UserId == param.UserId);
                }
                if (!string.IsNullOrEmpty(param.ReviewPeriod))
                {
                    filter = filter.And(x => x.ReviewPeriod == param.ReviewPeriod);
                }
            }

            var orderBy = request.OrderByCriteria != null ? OrderBy(request) : x => x.SubmittedAt;
            return await GetItemsWithCountAsync(filter, request, orderBy);
        }
    }

    public class EmployeeContributionEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EmployeeContribution>(entity =>
            {
                entity.ToTable("EmployeeContribution");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.UserId).HasMaxLength(128);
                entity.HasIndex(e => e.DocumentType);
                entity.HasIndex(e => e.UserId);
            });
        }
    }

    public class TrainingModuleEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TrainingModule>(entity =>
            {
                entity.ToTable("TrainingModule");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.UserId).HasMaxLength(128);
                entity.HasIndex(e => e.DocumentType);
                entity.HasIndex(e => e.UserId);
            });
        }
    }

    public class JobPostingEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<JobPosting>(entity =>
            {
                entity.ToTable("JobPosting");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.HasIndex(e => e.DocumentType);
            });
        }
    }

    public class JobCandidateEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<JobCandidate>(entity =>
            {
                entity.ToTable("JobCandidate");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.JobPostingId).HasMaxLength(128);
                entity.HasIndex(e => e.DocumentType);
                entity.HasIndex(e => e.JobPostingId);
            });
        }
    }

    public class SocialRecognitionEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SocialRecognition>(entity =>
            {
                entity.ToTable("SocialRecognition");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.SenderId).HasMaxLength(128);
                entity.Property(e => e.ReceiverId).HasMaxLength(128);
                entity.HasIndex(e => e.DocumentType);
                entity.HasIndex(e => e.SenderId);
                entity.HasIndex(e => e.ReceiverId);
            });
        }
    }

    public class EmployeeContributionRepository : PostgresDbRepository<EmployeeContribution>, IEmployeeContributionRepository
    {
        public EmployeeContributionRepository(
            PostgresDbContext context,
            ILogger<EmployeeContributionRepository> logger,
            ITelemetryService telemetryService,
            IHttpContextAccessor httpContextAccessor)
            : base(context, logger, telemetryService, httpContextAccessor)
        { }

        public override string TableName { get; } = nameof(EmployeeContribution);
        public override string GenerateId(EmployeeContribution entity) => Guid.NewGuid().ToString();

        public async Task<(IEnumerable<EmployeeContribution> result, int count)> GetContributionsWithCountAsync(GetContributionsRequest request)
        {
            Expression<Func<EmployeeContribution, bool>> filter = x => x.DocumentType == nameof(EmployeeContribution);

            if (request.RequestParam != null && !string.IsNullOrEmpty(request.RequestParam.UserId))
            {
                filter = filter.And(x => x.UserId == request.RequestParam.UserId);
            }

            var orderBy = request.OrderByCriteria != null ? OrderBy(request) : x => x.Points;
            return await GetItemsWithCountAsync(filter, request, orderBy);
        }
    }

    public class TrainingModuleRepository : PostgresDbRepository<TrainingModule>, ITrainingModuleRepository
    {
        public TrainingModuleRepository(
            PostgresDbContext context,
            ILogger<TrainingModuleRepository> logger,
            ITelemetryService telemetryService,
            IHttpContextAccessor httpContextAccessor)
            : base(context, logger, telemetryService, httpContextAccessor)
        { }

        public override string TableName { get; } = nameof(TrainingModule);
        public override string GenerateId(TrainingModule entity) => Guid.NewGuid().ToString();

        public async Task<(IEnumerable<TrainingModule> result, int count)> GetTrainingModulesWithCountAsync(GetTrainingModulesRequest request)
        {
            Expression<Func<TrainingModule, bool>> filter = x => x.DocumentType == nameof(TrainingModule);

            if (request.RequestParam != null && !string.IsNullOrEmpty(request.RequestParam.UserId))
            {
                filter = filter.And(x => x.UserId == request.RequestParam.UserId);
            }

            var orderBy = request.OrderByCriteria != null ? OrderBy(request) : x => x.CourseName!;
            return await GetItemsWithCountAsync(filter, request, orderBy);
        }
    }

    public class JobPostingRepository : PostgresDbRepository<JobPosting>, IJobPostingRepository
    {
        public JobPostingRepository(
            PostgresDbContext context,
            ILogger<JobPostingRepository> logger,
            ITelemetryService telemetryService,
            IHttpContextAccessor httpContextAccessor)
            : base(context, logger, telemetryService, httpContextAccessor)
        { }

        public override string TableName { get; } = nameof(JobPosting);
        public override string GenerateId(JobPosting entity) => Guid.NewGuid().ToString();

        public async Task<(IEnumerable<JobPosting> result, int count)> GetJobPostingsWithCountAsync(GetJobPostingsRequest request)
        {
            Expression<Func<JobPosting, bool>> filter = x => x.DocumentType == nameof(JobPosting);

            if (request.RequestParam != null)
            {
                var param = request.RequestParam;
                if (!string.IsNullOrEmpty(param.Status))
                {
                    filter = filter.And(x => x.Status == param.Status);
                }
            }

            var orderBy = request.OrderByCriteria != null ? OrderBy(request) : x => x.PostedDate;
            return await GetItemsWithCountAsync(filter, request, orderBy);
        }
    }

    public class JobCandidateRepository : PostgresDbRepository<JobCandidate>, IJobCandidateRepository
    {
        public JobCandidateRepository(
            PostgresDbContext context,
            ILogger<JobCandidateRepository> logger,
            ITelemetryService telemetryService,
            IHttpContextAccessor httpContextAccessor)
            : base(context, logger, telemetryService, httpContextAccessor)
        { }

        public override string TableName { get; } = nameof(JobCandidate);
        public override string GenerateId(JobCandidate entity) => Guid.NewGuid().ToString();

        public async Task<(IEnumerable<JobCandidate> result, int count)> GetJobCandidatesWithCountAsync(GetJobCandidatesRequest request)
        {
            Expression<Func<JobCandidate, bool>> filter = x => x.DocumentType == nameof(JobCandidate);

            if (request.RequestParam != null)
            {
                var param = request.RequestParam;
                if (!string.IsNullOrEmpty(param.JobPostingId))
                {
                    filter = filter.And(x => x.JobPostingId == param.JobPostingId);
                }
                if (!string.IsNullOrEmpty(param.Stage))
                {
                    filter = filter.And(x => x.Stage == param.Stage);
                }
            }

            var orderBy = request.OrderByCriteria != null ? OrderBy(request) : x => x.CandidateName!;
            return await GetItemsWithCountAsync(filter, request, orderBy);
        }
    }

    public class SocialRecognitionRepository : PostgresDbRepository<SocialRecognition>, ISocialRecognitionRepository
    {
        public SocialRecognitionRepository(
            PostgresDbContext context,
            ILogger<SocialRecognitionRepository> logger,
            ITelemetryService telemetryService,
            IHttpContextAccessor httpContextAccessor)
            : base(context, logger, telemetryService, httpContextAccessor)
        { }

        public override string TableName { get; } = nameof(SocialRecognition);
        public override string GenerateId(SocialRecognition entity) => Guid.NewGuid().ToString();

        public async Task<(IEnumerable<SocialRecognition> result, int count)> GetSocialRecognitionsWithCountAsync(GetSocialRecognitionsRequest request)
        {
            Expression<Func<SocialRecognition, bool>> filter = x => x.DocumentType == nameof(SocialRecognition);

            var orderBy = request.OrderByCriteria != null ? OrderBy(request) : x => x.DateSent;
            return await GetItemsWithCountAsync(filter, request, orderBy);
        }
    }

    public class AnnouncementEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Announcement>(entity =>
            {
                entity.ToTable("Announcement");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.Title).HasMaxLength(256);
                entity.Property(e => e.Category).HasMaxLength(128);
                entity.Property(e => e.Priority).HasMaxLength(64);
                entity.Property(e => e.VisibilityScope).HasMaxLength(128);
                entity.HasIndex(e => e.DocumentType);
                entity.HasIndex(e => e.Category);
            });
        }
    }

    public class ValueContributionEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ValueContribution>(entity =>
            {
                entity.ToTable("ValueContribution");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.UserId).HasMaxLength(128);
                entity.Property(e => e.Title).HasMaxLength(256);
                entity.Property(e => e.Category).HasMaxLength(128);
                entity.Property(e => e.Status).HasMaxLength(128);
                entity.HasIndex(e => e.DocumentType);
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.Status);
            });
        }
    }

    public class AnnouncementRepository : PostgresDbRepository<Announcement>, IAnnouncementRepository
    {
        public AnnouncementRepository(
            PostgresDbContext context,
            ILogger<AnnouncementRepository> logger,
            ITelemetryService telemetryService,
            IHttpContextAccessor httpContextAccessor)
            : base(context, logger, telemetryService, httpContextAccessor)
        { }

        public override string TableName { get; } = nameof(Announcement);
        public override string GenerateId(Announcement entity) => Guid.NewGuid().ToString();

        public async Task<(IEnumerable<Announcement> result, int count)> GetAnnouncementsWithCountAsync(GetAnnouncementsRequest request)
        {
            Expression<Func<Announcement, bool>> filter = x => x.DocumentType == nameof(Announcement);

            if (request.RequestParam != null)
            {
                var param = request.RequestParam;
                if (!string.IsNullOrEmpty(param.Category))
                {
                    filter = filter.And(x => x.Category == param.Category);
                }
            }

            var orderBy = request.OrderByCriteria != null ? OrderBy(request) : x => x.CreatedOn!;
            return await GetItemsWithCountAsync(filter, request, orderBy);
        }
    }

    public class ValueContributionRepository : PostgresDbRepository<ValueContribution>, IValueContributionRepository
    {
        public ValueContributionRepository(
            PostgresDbContext context,
            ILogger<ValueContributionRepository> logger,
            ITelemetryService telemetryService,
            IHttpContextAccessor httpContextAccessor)
            : base(context, logger, telemetryService, httpContextAccessor)
        { }

        public override string TableName { get; } = nameof(ValueContribution);
        public override string GenerateId(ValueContribution entity) => Guid.NewGuid().ToString();

        public async Task<(IEnumerable<ValueContribution> result, int count)> GetValueContributionsWithCountAsync(GetValueContributionsRequest request)
        {
            Expression<Func<ValueContribution, bool>> filter = x => x.DocumentType == nameof(ValueContribution);

            if (request.RequestParam != null)
            {
                var param = request.RequestParam;
                if (!string.IsNullOrEmpty(param.UserId))
                {
                    filter = filter.And(x => x.UserId == param.UserId);
                }
                if (!string.IsNullOrEmpty(param.Status))
                {
                    filter = filter.And(x => x.Status == param.Status);
                }
            }

            var orderBy = request.OrderByCriteria != null ? OrderBy(request) : x => x.DateCreated;
            return await GetItemsWithCountAsync(filter, request, orderBy);
        }
    }
}
