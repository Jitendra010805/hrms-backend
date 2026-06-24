using HRMS.Core.Postgres.Repositories;
using LeaveFeature.Application.DTO;
using LeaveFeature.Domain;

namespace LeaveFeature.Application.Repository
{
    public interface ILeaveRequestRepository : IPostgresRepository<LeaveRequest>
    {
        Task<(IEnumerable<LeaveRequest> result, int count)> GetAllLeaveRequestsWithCountAsync(GetAllLeaveRequestsRequest request);

        Task<LeaveRequest?> GetLeaveRequestAsync(GetAllLeaveRequestsRequest request);

        Task<LeaveRequest?> GetLeaveRequestWithTrackingAsync(string id);

        Task UpdateLeaveRequestAsync(LeaveRequest leaveRequest);
    }

    public interface ILeaveBalanceRepository : IPostgresRepository<LeaveBalance>
    {
        Task<IEnumerable<LeaveBalance>> GetBalancesForUserAsync(string userId);
    }
}
