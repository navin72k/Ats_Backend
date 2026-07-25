namespace BusinessService.IService
{
    public interface IDashboardAccessQueryService
    {
        Task<IReadOnlyCollection<int>> GetInterviewerJobIdsAsync(
            int interviewerId,
            string companyId,
            CancellationToken cancellationToken = default);
    }
}
