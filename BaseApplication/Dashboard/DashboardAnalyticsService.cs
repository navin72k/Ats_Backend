using BusinessModelLayer.NonEntity;
using BusinessService.IService;

namespace BaseApplication.Dashboard
{
    public class DashboardAnalyticsService
    {
        private readonly DashboardDateRangeResolver _dateRangeResolver;
        private readonly IDashboardAccessQueryService _dashboardAccessQueryService;

        public DashboardAnalyticsService(
            DashboardDateRangeResolver dateRangeResolver,
            IDashboardAccessQueryService dashboardAccessQueryService)
        {
            _dateRangeResolver = dateRangeResolver;
            _dashboardAccessQueryService = dashboardAccessQueryService;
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

            if (role == 3)
            {
                // Resolve and tenant-filter the permitted jobs now. KPI and chart queries
                // added in later chunks will use this same access boundary.
                _ = await _dashboardAccessQueryService.GetInterviewerJobIdsAsync(
                    userId,
                    companyId,
                    cancellationToken);
            }

            return new DashboardAnalyticsResponse
            {
                GeneratedAt = utcNow,
                Range = range
            };
        }
    }
}
