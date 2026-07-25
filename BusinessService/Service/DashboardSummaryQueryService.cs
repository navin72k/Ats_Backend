using ApplicationGate.DbContext;
using BusinessModelLayer.NonEntity;
using BusinessService.IService;
using Microsoft.EntityFrameworkCore;

namespace BusinessService.Service
{
    public class DashboardSummaryQueryService : IDashboardSummaryQueryService
    {
        private readonly CandidateDbContext _candidateDbContext;
        private readonly InterviewScheduleDbContext _interviewScheduleDbContext;
        private readonly JobPostingDbContext _jobPostingDbContext;

        public DashboardSummaryQueryService(
            CandidateDbContext candidateDbContext,
            InterviewScheduleDbContext interviewScheduleDbContext,
            JobPostingDbContext jobPostingDbContext)
        {
            _candidateDbContext = candidateDbContext;
            _interviewScheduleDbContext = interviewScheduleDbContext;
            _jobPostingDbContext = jobPostingDbContext;
        }

        public async Task<GetDashboardSummaryDbo> GetDashboardSummaryAsync(
            string companyId,
            DateTime currentServerTime,
            CancellationToken cancellationToken = default)
        {
            var tenantJobs = _jobPostingDbContext.jobPostings
                .AsNoTracking()
                .Where(job => job.Coid == companyId);

            var tenantJobIds = await tenantJobs
                .Where(job => job.Id.HasValue)
                .Select(job => job.Id!.Value)
                .ToListAsync(cancellationToken);

            var tenantJobCodes = await tenantJobs
                .Where(job => job.JOB_CODE != null)
                .Select(job => job.JOB_CODE!)
                .ToListAsync(cancellationToken);

            var candidateCounts = await _candidateDbContext.candidates
                .AsNoTracking()
                .Where(candidate =>
                    candidate.JOB_ID.HasValue &&
                    tenantJobIds.Contains(candidate.JOB_ID.Value))
                .GroupBy(_ => 1)
                .Select(group => new CandidateSummary
                {
                    Joined = group.Count(candidate => candidate.CANDIDATE_STATUS == "12"),
                    Inprogress = group.Count(candidate => candidate.CANDIDATE_STATUS == "1"),
                    Rejected = group.Count(candidate => candidate.CANDIDATE_STATUS == "3"),
                    PendingCandidate = group.Count(candidate => candidate.CANDIDATE_STATUS == "0")
                })
                .SingleOrDefaultAsync(cancellationToken)
                ?? new CandidateSummary();

            var today = currentServerTime.Date;
            var currentTime = TimeOnly.FromDateTime(currentServerTime);

            var interviewCounts = await _interviewScheduleDbContext.interviewSchedules
                .AsNoTracking()
                .Where(interview =>
                    interview.JobCode != null &&
                    tenantJobCodes.Contains(interview.JobCode))
                .GroupBy(_ => 1)
                .Select(group => new InterviewSummary
                {
                    Completed = group.Count(interview => interview.ScheduledStatus == 1),
                    Upcoming = group.Count(interview =>
                        interview.ScheduledStatus != 1 &&
                        interview.ScheduledStatus != 3 &&
                        interview.ScheduledDate.HasValue &&
                        (interview.ScheduledDate.Value.Date > today ||
                         (interview.ScheduledDate.Value.Date == today &&
                          interview.ScheduleToTime.HasValue &&
                          interview.ScheduleToTime.Value >= currentTime))),
                    NotAttended = group.Count(interview => interview.ScheduledStatus == 3)
                })
                .SingleOrDefaultAsync(cancellationToken)
                ?? new InterviewSummary();

            var jobCounts = await tenantJobs
                .GroupBy(_ => 1)
                .Select(group => new JobSummary
                {
                    ClosedJob = group.Count(job =>
                        job.STATUS == "A" &&
                        (!job.EndDate.HasValue || job.EndDate.Value.Date < today)),
                    OpenedJob = group.Count(job =>
                        job.STATUS == "A" &&
                        job.EndDate.HasValue &&
                        job.EndDate.Value.Date >= today),
                    PendingJob = group.Count(job => job.STATUS == "U")
                })
                .SingleOrDefaultAsync(cancellationToken)
                ?? new JobSummary();

            return new GetDashboardSummaryDbo
            {
                candidateSummary = candidateCounts,
                jobSummary = jobCounts,
                interviewSummary = interviewCounts
            };
        }
    }
}
