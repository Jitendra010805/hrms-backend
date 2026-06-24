using HRMS.Core.Postgres.Data;
using HRMS.Core.Postgres.Interfaces;
using HRMS.Core.Postgres.Repositories;
using HRMS.Core.Telemetry;
using LeaveFeature.Application.Repository;
using LeaveFeature.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace LeaveFeature.Infrastructure
{
    public class LeaveBalanceEntityConfigurator : IPostgresEntityConfigurator
    {
        public void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LeaveBalance>(entity =>
            {
                entity.ToTable("LeaveBalance");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasMaxLength(128);
                entity.Property(e => e.DocumentType).IsRequired().HasMaxLength(128);
                entity.Property(e => e.UserId).HasMaxLength(128);
                entity.HasIndex(e => e.DocumentType);
                entity.HasIndex(e => e.UserId);
            });
        }
    }

    public class LeaveBalanceRepository : PostgresDbRepository<LeaveBalance>, ILeaveBalanceRepository
    {
        public LeaveBalanceRepository(
            PostgresDbContext context,
            ILogger<LeaveBalanceRepository> logger,
            ITelemetryService telemetryService,
            IHttpContextAccessor httpContextAccessor)
            : base(context, logger, telemetryService, httpContextAccessor)
        { }

        public override string TableName { get; } = nameof(LeaveBalance);

        public override string GenerateId(LeaveBalance entity) => Guid.NewGuid().ToString();

        public async Task<IEnumerable<LeaveBalance>> GetBalancesForUserAsync(string userId)
        {
            var (results, _) = await GetItemsWithCountAsync<DateTime?>(
                x => x.DocumentType == nameof(LeaveBalance) && x.UserId == userId,
                new HRMS.Core.Postgres.Common.Request(),
                null);

            var balances = results.ToList();

            // First-time convenience: if no balances exist yet for this user, seed default
            // allotments so the UI/demo has something to show (in production this would be
            // done by an HR-driven leave-policy assignment process instead).
            if (balances.Count == 0)
            {
                balances = await SeedDefaultBalancesAsync(userId);
            }

            return balances;
        }

        private async Task<List<LeaveBalance>> SeedDefaultBalancesAsync(string userId)
        {
            var defaults = new[]
            {
                new LeaveBalance { UserId = userId, LeaveType = LeaveType.Casual, Total = 12, Available = 12 },
                new LeaveBalance { UserId = userId, LeaveType = LeaveType.Sick, Total = 10, Available = 10 },
                new LeaveBalance { UserId = userId, LeaveType = LeaveType.Personal, Total = 6, Available = 6 },
                new LeaveBalance { UserId = userId, LeaveType = LeaveType.Maternity, Total = 180, Available = 180 },
                new LeaveBalance { UserId = userId, LeaveType = LeaveType.Paternity, Total = 15, Available = 15 },
                new LeaveBalance { UserId = userId, LeaveType = LeaveType.LeaveWithoutPay, Total = 0, Available = 999 },
                new LeaveBalance { UserId = userId, LeaveType = LeaveType.CompOff, Total = 2, Available = 2 },
            };

            var seeded = new List<LeaveBalance>();
            foreach (var balance in defaults)
            {
                seeded.Add(await AddItemAsync(balance));
            }

            return seeded;
        }
    }
}
