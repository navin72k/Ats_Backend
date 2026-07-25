using BusinessModelLayer.NonEntity;
using BusinessService.IService;

namespace BaseApplication.Dashboard
{
    public class DashboardAnalyticsService
    {
        private readonly DashboardDateRangeResolver _dateRangeResolver;
        private readonly IDashboardAccessQueryService _dashboardAccessQueryService;
        private readonly IDashboardAnalyticsQueryService _dashboardAnalyticsQueryService;

        public DashboardAnalyticsService(
            DashboardDateRangeResolver dateRangeResolver,
            IDashboardAccessQueryService dashboardAccessQueryService,
            IDashboardAnalyticsQueryService dashboardAnalyticsQueryService)
        {
            _dateRangeResolver = dateRangeResolver;
            _dashboardAccessQueryService = dashboardAccessQueryService;
            _dashboardAnalyticsQueryService = dashboardAnalyticsQueryService;
        }

        public async Task<DashboardAnalyticsResponse> GetDashboardAnalyticsAsync(
            string companyId,
            int role,
            int userId,
            string? fromDate,
            string? toDate,
            string? timeZone,
            CancellationToken cancellationToken = default)
        {
            var utcNow = DateTime.UtcNow;
            var range = _dateRangeResolver.Resolve(fromDate, toDate, timeZone, utcNow);

            IReadOnlyCollection<int>? permittedJobIds = null;
            if (role == 3)
            {
                permittedJobIds = await _dashboardAccessQueryService.GetInterviewerJobIdsAsync(
                    userId,
                    companyId,
                    cancellationToken);
            }

            var kpis = await _dashboardAnalyticsQueryService.GetKpisAsync(
                companyId,
                permittedJobIds,
                range,
                utcNow,
                cancellationToken);

            var charts = await _dashboardAnalyticsQueryService.GetChartsAsync(
                companyId,
                permittedJobIds,
                utcNow,
                range.TimeZone,
                cancellationToken);

            var upcomingInterviews =
                await _dashboardAnalyticsQueryService.GetUpcomingInterviewsAsync(
                    companyId,
                    permittedJobIds,
                    role == 3 ? userId : null,
                    utcNow,
                    range.TimeZone,
                    cancellationToken);

            return new DashboardAnalyticsResponse
            {
                GeneratedAt = utcNow,
                Range = range,
                Kpis = kpis,
                HiringFunnel = charts.HiringFunnel,
                CandidateStatusDistribution = charts.CandidateStatusDistribution,
                JobsByDepartment = charts.JobsByDepartment,
                UpcomingInterviews = upcomingInterviews
            };
        }
    }
}
