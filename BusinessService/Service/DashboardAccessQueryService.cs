using ApplicationGate.DbContext;
using BusinessService.IService;
using Microsoft.EntityFrameworkCore;

namespace BusinessService.Service
{
    public class DashboardAccessQueryService : IDashboardAccessQueryService
    {
        private readonly InterviewConfigurationDbContext _interviewConfigurationDbContext;
        private readonly JobPostingDbContext _jobPostingDbContext;

        public DashboardAccessQueryService(
            InterviewConfigurationDbContext interviewConfigurationDbContext,
            JobPostingDbContext jobPostingDbContext)
        {
            _interviewConfigurationDbContext = interviewConfigurationDbContext;
            _jobPostingDbContext = jobPostingDbContext;
        }

        public async Task<IReadOnlyCollection<int>> GetInterviewerJobIdsAsync(
            int interviewerId,
            string companyId,
            CancellationToken cancellationToken = default)
        {
            var configuredJobIds = await _interviewConfigurationDbContext.interviewConfigurations
                .AsNoTracking()
                .Where(configuration =>
                    configuration.InterviewrId == interviewerId &&
                    configuration.Job_id.HasValue)
                .Select(configuration => configuration.Job_id!.Value)
                .Distinct()
                .ToListAsync(cancellationToken);

            if (configuredJobIds.Count == 0)
            {
                return Array.Empty<int>();
            }

            return await _jobPostingDbContext.jobPostings
                .AsNoTracking()
                .Where(job =>
                    job.Coid == companyId &&
                    job.Id.HasValue &&
                    configuredJobIds.Contains(job.Id.Value))
                .Select(job => job.Id!.Value)
                .Distinct()
                .ToListAsync(cancellationToken);
        }
    }
}
