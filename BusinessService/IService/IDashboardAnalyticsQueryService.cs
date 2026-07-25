using BusinessModelLayer.NonEntity;

namespace BusinessService.IService
{
    public interface IDashboardAnalyticsQueryService
    {
        Task<DashboardAnalyticsKpis> GetKpisAsync(
            string companyId,
            IReadOnlyCollection<int>? permittedJobIds,
            DashboardAnalyticsRange range,
            DateTime utcNow,
            CancellationToken cancellationToken = default);
    }
}
