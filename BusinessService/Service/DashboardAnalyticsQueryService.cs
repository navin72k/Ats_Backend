using ApplicationGate.DbContext;
using BusinessModelLayer.NonEntity;
using BusinessService.IService;
using Microsoft.EntityFrameworkCore;

namespace BusinessService.Service
{
    public class DashboardAnalyticsQueryService : IDashboardAnalyticsQueryService
    {
        private const string OfferReleasedStatus = "6";
        private const string JoinedStatus = "12";

        private readonly CandidateDbContext _candidateDbContext;
        private readonly InterviewScheduleDbContext _interviewScheduleDbContext;
        private readonly JobApplicationDbContext _jobApplicationDbContext;
        private readonly JobPostingDbContext _jobPostingDbContext;

        public DashboardAnalyticsQueryService(
            CandidateDbContext candidateDbContext,
            InterviewScheduleDbContext interviewScheduleDbContext,
            JobApplicationDbContext jobApplicationDbContext,
            JobPostingDbContext jobPostingDbContext)
        {
            _candidateDbContext = candidateDbContext;
            _interviewScheduleDbContext = interviewScheduleDbContext;
            _jobApplicationDbContext = jobApplicationDbContext;
            _jobPostingDbContext = jobPostingDbContext;
        }

        public async Task<DashboardAnalyticsKpis> GetKpisAsync(
            string companyId,
            IReadOnlyCollection<int>? permittedJobIds,
            DashboardAnalyticsRange range,
            DateTime utcNow,
            CancellationToken cancellationToken = default)
        {
            var accessibleJobs = _jobPostingDbContext.jobPostings
                .AsNoTracking()
                .Where(job => job.Coid == companyId);

            if (permittedJobIds is not null)
            {
                var permittedIds = permittedJobIds.ToArray();
                accessibleJobs = accessibleJobs.Where(job =>
                    job.Id.HasValue && permittedIds.Contains(job.Id.Value));
            }

            var accessibleJobIds = await accessibleJobs
                .Where(job => job.Id.HasValue)
                .Select(job => job.Id!.Value)
                .Distinct()
                .ToListAsync(cancellationToken);

            var accessibleJobCodes = await accessibleJobs
                .Where(job => job.JOB_CODE != null)
                .Select(job => job.JOB_CODE!)
                .Distinct()
                .ToListAsync(cancellationToken);

            if (accessibleJobIds.Count == 0)
            {
                return new DashboardAnalyticsKpis();
            }

            var timeZone = TimeZoneInfo.FindSystemTimeZoneById(range.TimeZone);
            var localToday = DateOnly.FromDateTime(
                TimeZoneInfo.ConvertTimeFromUtc(
                    DateTime.SpecifyKind(utcNow, DateTimeKind.Utc),
                    timeZone));
            var localTodayStart = localToday.ToDateTime(TimeOnly.MinValue);
            var localRangeStart = range.FromDate.ToDateTime(TimeOnly.MinValue);
            var localRangeEndExclusive = range.ToDate.AddDays(1).ToDateTime(TimeOnly.MinValue);
            var utcRangeStart = TimeZoneInfo.ConvertTimeToUtc(localRangeStart, timeZone);
            var utcRangeEndExclusive = TimeZoneInfo.ConvertTimeToUtc(localRangeEndExclusive, timeZone);

            var totalCandidates = await _candidateDbContext.candidates
                .AsNoTracking()
                .Where(candidate =>
                    candidate.JOB_ID.HasValue &&
                    accessibleJobIds.Contains(candidate.JOB_ID.Value) &&
                    candidate.CID != null)
                .Select(candidate => candidate.CID)
                .Distinct()
                .CountAsync(cancellationToken);

            var activeJobs = await accessibleJobs
                .CountAsync(job =>
                    job.STATUS == "A" &&
                    job.EndDate.HasValue &&
                    job.EndDate.Value >= localTodayStart,
                    cancellationToken);

            var applicationsQuery = _jobApplicationDbContext.jobApplications
                .AsNoTracking()
                .Where(application =>
                    application.JobId.HasValue &&
                    accessibleJobIds.Contains(application.JobId.Value));

            var applications = await applicationsQuery
                .CountAsync(application =>
                    (application.AppliedDate ?? application.CreatedDate) >= utcRangeStart &&
                    (application.AppliedDate ?? application.CreatedDate) < utcRangeEndExclusive,
                    cancellationToken);

            // Temporary approximation until status-history persistence is introduced:
            // use current status plus UpdatedDate as the stage-entry timestamp.
            var offersReleased = await applicationsQuery
                .CountAsync(application =>
                    application.Status == OfferReleasedStatus &&
                    application.UpdatedDate >= utcRangeStart &&
                    application.UpdatedDate < utcRangeEndExclusive,
                    cancellationToken);

            var joined = await applicationsQuery
                .CountAsync(application =>
                    application.Status == JoinedStatus &&
                    application.UpdatedDate >= utcRangeStart &&
                    application.UpdatedDate < utcRangeEndExclusive,
                    cancellationToken);

            var scheduledInterviews = accessibleJobCodes.Count == 0
                ? 0
                : await _interviewScheduleDbContext.interviewSchedules
                    .AsNoTracking()
                    .CountAsync(interview =>
                        interview.JobCode != null &&
                        accessibleJobCodes.Contains(interview.JobCode) &&
                        interview.ScheduledDate >= localRangeStart &&
                        interview.ScheduledDate < localRangeEndExclusive,
                        cancellationToken);

            return new DashboardAnalyticsKpis
            {
                TotalCandidates = totalCandidates,
                ActiveJobs = activeJobs,
                Applications = applications,
                ScheduledInterviews = scheduledInterviews,
                OffersReleased = offersReleased,
                Joined = joined
            };
        }
    }
}
