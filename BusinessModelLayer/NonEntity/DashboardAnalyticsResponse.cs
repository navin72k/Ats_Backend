namespace BusinessModelLayer.NonEntity
{
    public class DashboardAnalyticsResponse
    {
        public DateTime GeneratedAt { get; set; }
        public DashboardAnalyticsRange Range { get; set; } = new();
        public DashboardAnalyticsKpis Kpis { get; set; } = new();
        public List<DashboardFunnelItem> HiringFunnel { get; set; } = new();
        public List<DashboardTrendItem> ApplicationTrend { get; set; } = new();
        public List<DashboardStatusItem> CandidateStatusDistribution { get; set; } = new();
        public List<DashboardDepartmentItem> JobsByDepartment { get; set; } = new();
        public List<DashboardUpcomingInterview> UpcomingInterviews { get; set; } = new();
        public DashboardAttentionRequired AttentionRequired { get; set; } = new();
        public List<DashboardRecentActivity> RecentActivities { get; set; } = new();
    }

    public class DashboardAnalyticsRange
    {
        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }
        public string TimeZone { get; set; } = "UTC";
    }

    public class DashboardAnalyticsKpis
    {
        public int? TotalCandidates { get; set; } = 0;
        public int? ActiveJobs { get; set; } = 0;
        public int? Applications { get; set; } = 0;
        public int? ScheduledInterviews { get; set; } = 0;
        public int? OffersReleased { get; set; } = 0;
        public int? Joined { get; set; } = 0;
    }

    public class DashboardAnalyticsCharts
    {
        public List<DashboardFunnelItem> HiringFunnel { get; set; } = new();
        public List<DashboardStatusItem> CandidateStatusDistribution { get; set; } = new();
        public List<DashboardDepartmentItem> JobsByDepartment { get; set; } = new();
    }

    public class DashboardFunnelItem
    {
        public string? Stage { get; set; }
        public int? Count { get; set; } = 0;
    }

    public class DashboardTrendItem
    {
        public DateOnly? Date { get; set; }
        public int? Applications { get; set; } = 0;
        public int? Joined { get; set; } = 0;
        public int? Rejected { get; set; } = 0;
    }

    public class DashboardStatusItem
    {
        public string? Status { get; set; }
        public int? Count { get; set; } = 0;
    }

    public class DashboardDepartmentItem
    {
        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public int? OpenJobs { get; set; } = 0;
    }

    public class DashboardUpcomingInterview
    {
        public int? InterviewId { get; set; }
        public int? ApplicationId { get; set; }
        public string? CandidateId { get; set; }
        public string? CandidateName { get; set; }
        public int? JobId { get; set; }
        public string? JobTitle { get; set; }
        public int? InterviewerId { get; set; }
        public string? InterviewerName { get; set; }
        public DateTimeOffset? ScheduledAt { get; set; }
    }

    public class DashboardAttentionRequired
    {
        public int? PendingFeedback { get; set; } = 0;
        public int? OverdueInterviews { get; set; } = 0;
        public int? StalledApplications { get; set; } = 0;
        public int? JobsWithoutCandidates { get; set; } = 0;
    }

    public class DashboardRecentActivity
    {
        public long? ActivityId { get; set; }
        public string? EntityType { get; set; }
        public long? EntityId { get; set; }
        public string? Message { get; set; }
        public string? PerformedBy { get; set; }
        public DateTimeOffset? OccurredAt { get; set; }
    }
}
