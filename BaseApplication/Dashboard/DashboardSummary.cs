using BusinessModelLayer.NonEntity;
using BusinessService.IService;

namespace BaseApplication.Dashboard
{
    public class DashboardSummary
    {
        private readonly IDashboardSummaryQueryService _dashboardSummaryQueryService;

        public DashboardSummary(IDashboardSummaryQueryService dashboardSummaryQueryService)
        {
            _dashboardSummaryQueryService = dashboardSummaryQueryService;
        }

        public Task<GetDashboardSummaryDbo> GetDashboardSummaryAsync(
            string companyId,
            CancellationToken cancellationToken = default)
        {
            return _dashboardSummaryQueryService.GetDashboardSummaryAsync(
                companyId,
                DateTime.Now,
                cancellationToken);
        }
    }
}
