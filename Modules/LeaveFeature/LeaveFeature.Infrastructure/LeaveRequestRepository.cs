using HRMS.Core.Postgres.Helper;
using HRMS.Core.Postgres.Data;
using HRMS.Core.Postgres.Interfaces;
using HRMS.Core.Postgres.Repositories;
using HRMS.Core.Telemetry;
using LeaveFeature.Application.DTO;
using LeaveFeature.Application.Repository;
using LeaveFeature.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace LeaveFeature.Infrastructure
{
    // Tells EF Core how to map LeaveRequest onto a Postgres table (column types, indexes, etc.)
    public class LeaveRequestEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LeaveRequest>(entity =>
            {
                entity.ToTable("LeaveRequest");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.UserId).HasMaxLength(128);
                entity.HasIndex(e => e.DocumentType);
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.Status);
                entity.OwnsOne(e => e.UserContext);
                // ApprovalFlow is a List<LeaveApprovalStep> - stored as an owned JSON-style collection
                entity.OwnsMany(e => e.ApprovalFlow, a =>
                {
                    a.ToJson();
                });
            });
        }
    }

    public class LeaveRequestRepository : PostgresDbRepository<LeaveRequest>, ILeaveRequestRepository
    {
        public LeaveRequestRepository(
            PostgresDbContext context,
            ILogger<LeaveRequestRepository> logger,
            ITelemetryService telemetryService,
            IHttpContextAccessor httpContextAccessor)
            : base(context, logger, telemetryService, httpContextAccessor)
        { }

        public override string TableName { get; } = nameof(LeaveRequest);

        public override string GenerateId(LeaveRequest entity) => Guid.NewGuid().ToString();

        public Expression<Func<LeaveRequest, bool>> GetAllLeaveRequestsQuery(GetAllLeaveRequestsRequest request)
        {
            Expression<Func<LeaveRequest, bool>> filter = x => x.DocumentType == nameof(LeaveRequest);

            if (request.RequestParam == null)
                return filter;

            var leaveRequest = request.RequestParam;

            if (!string.IsNullOrEmpty(leaveRequest.LeaveRequestId))
                filter = filter.And(x => x.Id == leaveRequest.LeaveRequestId);

            if (!string.IsNullOrEmpty(leaveRequest.UserId))
                filter = filter.And(x => x.UserId == leaveRequest.UserId);

            if (leaveRequest.Status.HasValue)
                filter = filter.And(x => x.Status == leaveRequest.Status.Value);

            return filter;
        }

        public async Task<(IEnumerable<LeaveRequest> result, int count)> GetAllLeaveRequestsWithCountAsync(GetAllLeaveRequestsRequest request)
        {
            var orderBy = request.OrderByCriteria != null ? OrderBy(request) : x => x.ModifiedOn!;
            return await GetItemsWithCountAsync(GetAllLeaveRequestsQuery(request), request, orderBy);
        }

        public async Task<LeaveRequest?> GetLeaveRequestAsync(GetAllLeaveRequestsRequest request)
        {
            return await GetItemAsync(GetAllLeaveRequestsQuery(request));
        }

        public async Task<LeaveRequest?> GetLeaveRequestWithTrackingAsync(string id)
        {
            return await _context.Set<LeaveRequest>()
                .FirstOrDefaultAsync(x => x.DocumentType == nameof(LeaveRequest) && x.Id == id);
        }

        public async Task UpdateLeaveRequestAsync(LeaveRequest leaveRequest)
        {
            var entry = _context.Entry(leaveRequest);
            if (entry.State == EntityState.Detached)
            {
                _context.Set<LeaveRequest>().Update(leaveRequest);
            }
            await _context.SaveChangesAsync();
        }
    }
}
