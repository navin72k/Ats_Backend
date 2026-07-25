namespace AtsProject.Controllers.Module.Dashboard.Request
{
    public class GetDashboardAnalyticsRequest
    {
        public string? FromDate { get; set; }
        public string? ToDate { get; set; }
        public string? CompanyId { get; set; }
        public string? TimeZone { get; set; }
    }
}
