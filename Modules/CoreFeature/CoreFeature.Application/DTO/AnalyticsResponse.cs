using System.Collections.Generic;

namespace CoreFeature.Application.DTO
{
    public class DeptCount
    {
        public string? Department { get; set; }
        public int Count { get; set; }
    }

    public class MonthlySpend
    {
        public string? Month { get; set; }
        public double Amount { get; set; }
    }

    public class OkrStatusCount
    {
        public string? Status { get; set; }
        public int Count { get; set; }
    }

    public class PipelineCount
    {
        public string? Stage { get; set; }
        public int Count { get; set; }
    }

    public class GetAnalyticsMetricsResponse
    {
        public int TotalEmployees { get; set; }
        public List<DeptCount> DepartmentCounts { get; set; } = new();
        public List<MonthlySpend> PayrollMonthlySpend { get; set; } = new();
        public double AverageAttendanceRate { get; set; }
        public double OkrCompletionRate { get; set; }
        public List<OkrStatusCount> OkrStatusCounts { get; set; } = new();
        public List<PipelineCount> PipelineCounts { get; set; } = new();
        public List<ContributionItem> EngagementLeaderboard { get; set; } = new();
    }
}
