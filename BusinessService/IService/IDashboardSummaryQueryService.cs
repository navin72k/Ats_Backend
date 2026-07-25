using BusinessModelLayer.NonEntity;

namespace BusinessService.IService
{
    public interface IDashboardSummaryQueryService
    {
        Task<GetDashboardSummaryDbo> GetDashboardSummaryAsync(
            string companyId,
            DateTime currentServerTime,
            CancellationToken cancellationToken = default);
    }
}
