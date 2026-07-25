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
        private const int CompletedInterviewStatus = 1;
        private const int CancelledInterviewStatus = 2;
        private const int NotAttendedInterviewStatus = 3;
        private const int UpcomingInterviewLimit = 6;

        private readonly CandidateDbContext _candidateDbContext;
        private readonly DepartmentDbContext _departmentDbContext;
        private readonly InterviewScheduleDbContext _interviewScheduleDbContext;
        private readonly JobApplicationDbContext _jobApplicationDbContext;
        private readonly JobPostingDbContext _jobPostingDbContext;
        private readonly ListItemDbContext _listItemDbContext;
        private readonly UserDbContext _userDbContext;

        public DashboardAnalyticsQueryService(
            CandidateDbContext candidateDbContext,
            DepartmentDbContext departmentDbContext,
            InterviewScheduleDbContext interviewScheduleDbContext,
            JobApplicationDbContext jobApplicationDbContext,
            JobPostingDbContext jobPostingDbContext,
            ListItemDbContext listItemDbContext,
            UserDbContext userDbContext)
        {
            _candidateDbContext = candidateDbContext;
            _departmentDbContext = departmentDbContext;
            _interviewScheduleDbContext = interviewScheduleDbContext;
            _jobApplicationDbContext = jobApplicationDbContext;
            _jobPostingDbContext = jobPostingDbContext;
            _listItemDbContext = listItemDbContext;
            _userDbContext = userDbContext;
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

        public async Task<DashboardAnalyticsCharts> GetChartsAsync(
            string companyId,
            IReadOnlyCollection<int>? permittedJobIds,
            DateTime utcNow,
            string timeZoneId,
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

            if (accessibleJobIds.Count == 0)
            {
                return new DashboardAnalyticsCharts();
            }

            var statusCounts = await _jobApplicationDbContext.jobApplications
                .AsNoTracking()
                .Where(application =>
                    application.JobId.HasValue &&
                    accessibleJobIds.Contains(application.JobId.Value) &&
                    application.Status != null &&
                    application.JobApplicationId.HasValue)
                .GroupBy(application => application.Status!)
                .Select(group => new
                {
                    Status = group.Key,
                    Count = group.Select(application => application.JobApplicationId)
                        .Distinct()
                        .Count()
                })
                .ToListAsync(cancellationToken);

            var statusLabels = await _listItemDbContext.itemLists
                .AsNoTracking()
                .Where(item => item.ListType == "HrProcess" && item.Item != null)
                .Select(item => new
                {
                    Code = item.Item!,
                    Label = item.ItemDescription ?? item.Item!
                })
                .ToListAsync(cancellationToken);

            var labelByCode = statusLabels
                .GroupBy(item => item.Code)
                .ToDictionary(group => group.Key, group => group.First().Label);
            var countByCode = statusCounts.ToDictionary(item => item.Status, item => item.Count);

            var hiringFunnel = new List<DashboardFunnelItem>();
            if (statusCounts.Count > 0)
            {
                for (var statusCode = 0; statusCode <= 12; statusCode++)
                {
                    var code = statusCode.ToString();
                    hiringFunnel.Add(new DashboardFunnelItem
                    {
                        Stage = labelByCode.GetValueOrDefault(code, code),
                        Count = countByCode.GetValueOrDefault(code)
                    });
                }
            }

            var candidateStatusDistribution = statusCounts
                .Where(item => item.Count > 0)
                .OrderBy(item => ParseStatusOrder(item.Status))
                .ThenBy(item => item.Status)
                .Select(item => new DashboardStatusItem
                {
                    Status = labelByCode.GetValueOrDefault(item.Status, item.Status),
                    Count = item.Count
                })
                .ToList();

            var timeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
            var localToday = DateOnly.FromDateTime(
                TimeZoneInfo.ConvertTimeFromUtc(
                    DateTime.SpecifyKind(utcNow, DateTimeKind.Utc),
                    timeZone));
            var localTodayStart = localToday.ToDateTime(TimeOnly.MinValue);

            var activeJobDepartmentCounts = await accessibleJobs
                .Where(job =>
                    job.STATUS == "A" &&
                    job.EndDate.HasValue &&
                    job.EndDate.Value >= localTodayStart)
                .GroupBy(job => job.Dept_id)
                .Select(group => new
                {
                    DepartmentCode = group.Key,
                    Count = group.Where(job => job.Id.HasValue)
                        .Select(job => job.Id)
                        .Distinct()
                        .Count()
                })
                .ToListAsync(cancellationToken);

            var departments = await _departmentDbContext.DepartmentSet
                .AsNoTracking()
                .Where(department => department.DEPT_ID != null)
                .Select(department => new
                {
                    Code = department.DEPT_ID!,
                    Id = department.id,
                    Name = department.DEPT_NAME
                })
                .ToListAsync(cancellationToken);

            var departmentByCode = departments
                .GroupBy(department => department.Code)
                .ToDictionary(group => group.Key, group => group.First());

            var jobsByDepartment = activeJobDepartmentCounts
                .Select(item =>
                {
                    var hasDepartment = departmentByCode.TryGetValue(
                        item.DepartmentCode ?? string.Empty,
                        out var department);

                    return new DashboardDepartmentItem
                    {
                        DepartmentId = hasDepartment ? department!.Id : null,
                        DepartmentName = hasDepartment
                            ? department!.Name ?? "Unknown"
                            : "Unknown",
                        OpenJobs = item.Count
                    };
                })
                .GroupBy(item => new { item.DepartmentId, item.DepartmentName })
                .Select(group => new DashboardDepartmentItem
                {
                    DepartmentId = group.Key.DepartmentId,
                    DepartmentName = group.Key.DepartmentName,
                    OpenJobs = group.Sum(item => item.OpenJobs ?? 0)
                })
                .OrderByDescending(item => item.OpenJobs)
                .ThenBy(item => item.DepartmentName)
                .ToList();

            return new DashboardAnalyticsCharts
            {
                HiringFunnel = hiringFunnel,
                CandidateStatusDistribution = candidateStatusDistribution,
                JobsByDepartment = jobsByDepartment
            };
        }

        private static int ParseStatusOrder(string status)
        {
            return int.TryParse(status, out var order) ? order : int.MaxValue;
        }

        public async Task<List<DashboardUpcomingInterview>> GetUpcomingInterviewsAsync(
            string companyId,
            IReadOnlyCollection<int>? permittedJobIds,
            int? interviewerId,
            DateTime utcNow,
            string timeZoneId,
            CancellationToken cancellationToken = default)
        {
            var accessibleJobs = _jobPostingDbContext.jobPostings
                .AsNoTracking()
                .Where(job => job.Coid == companyId && job.JOB_CODE != null);

            if (permittedJobIds is not null)
            {
                var permittedIds = permittedJobIds.ToArray();
                accessibleJobs = accessibleJobs.Where(job =>
                    job.Id.HasValue && permittedIds.Contains(job.Id.Value));
            }

            var jobs = await accessibleJobs
                .Select(job => new
                {
                    job.Id,
                    JobCode = job.JOB_CODE!,
                    JobTitle = job.JOB_Title
                })
                .ToListAsync(cancellationToken);

            if (jobs.Count == 0)
            {
                return new List<DashboardUpcomingInterview>();
            }

            var accessibleJobCodes = jobs
                .Select(job => job.JobCode)
                .Distinct()
                .ToArray();
            var timeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
            var localNow = TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.SpecifyKind(utcNow, DateTimeKind.Utc),
                timeZone);
            var localToday = localNow.Date;
            var localTime = TimeOnly.FromDateTime(localNow);

            var interviewsQuery = _interviewScheduleDbContext.interviewSchedules
                .AsNoTracking()
                .Where(interview =>
                    interview.JobCode != null &&
                    accessibleJobCodes.Contains(interview.JobCode) &&
                    interview.ScheduledStatus != CompletedInterviewStatus &&
                    interview.ScheduledStatus != CancelledInterviewStatus &&
                    interview.ScheduledStatus != NotAttendedInterviewStatus &&
                    interview.ScheduledDate.HasValue &&
                    interview.ScheduleFromTime.HasValue &&
                    (interview.ScheduledDate.Value.Date > localToday ||
                     (interview.ScheduledDate.Value.Date == localToday &&
                      interview.ScheduleFromTime.Value >= localTime)));

            if (interviewerId.HasValue)
            {
                interviewsQuery = interviewsQuery.Where(interview =>
                    interview.Interviewerid == interviewerId.Value);
            }

            var interviews = await interviewsQuery
                .OrderBy(interview => interview.ScheduledDate)
                .ThenBy(interview => interview.ScheduleFromTime)
                .Take(UpcomingInterviewLimit)
                .Select(interview => new
                {
                    interview.Id,
                    interview.CandidateId,
                    interview.JobCode,
                    interview.Interviewerid,
                    ScheduledDate = interview.ScheduledDate!.Value,
                    ScheduleFromTime = interview.ScheduleFromTime!.Value
                })
                .ToListAsync(cancellationToken);

            if (interviews.Count == 0)
            {
                return new List<DashboardUpcomingInterview>();
            }

            var candidateIds = interviews
                .Where(interview => interview.CandidateId != null)
                .Select(interview => interview.CandidateId!)
                .Distinct()
                .ToArray();
            var interviewerIds = interviews
                .Where(interview => interview.Interviewerid.HasValue)
                .Select(interview => interview.Interviewerid!.Value)
                .Distinct()
                .ToArray();

            var candidates = await _candidateDbContext.candidates
                .AsNoTracking()
                .Where(candidate =>
                    candidate.CID != null &&
                    candidateIds.Contains(candidate.CID))
                .Select(candidate => new
                {
                    CandidateId = candidate.CID!,
                    candidate.FirstName,
                    candidate.MiddleName,
                    candidate.LastName
                })
                .ToListAsync(cancellationToken);

            var interviewers = interviewerIds.Length == 0
                ? []
                : await _userDbContext.Users
                    .AsNoTracking()
                    .Where(user => user.Id.HasValue && interviewerIds.Contains(user.Id.Value))
                    .Select(user => new
                    {
                        Id = user.Id!.Value,
                        user.FirstName,
                        user.LastName
                    })
                    .ToListAsync(cancellationToken);

            var applications = await _jobApplicationDbContext.jobApplications
                .AsNoTracking()
                .Where(application =>
                    application.CandidateId != null &&
                    candidateIds.Contains(application.CandidateId) &&
                    application.JobCode != null &&
                    accessibleJobCodes.Contains(application.JobCode))
                .Select(application => new
                {
                    application.JobApplicationId,
                    application.CandidateId,
                    application.JobCode,
                    application.CreatedDate
                })
                .ToListAsync(cancellationToken);

            var jobByCode = jobs
                .GroupBy(job => job.JobCode)
                .ToDictionary(group => group.Key, group => group.First());
            var candidateById = candidates.ToDictionary(
                candidate => candidate.CandidateId,
                candidate => BuildDisplayName(
                    candidate.FirstName,
                    candidate.MiddleName,
                    candidate.LastName));
            var interviewerById = interviewers.ToDictionary(
                interviewer => interviewer.Id,
                interviewer => BuildDisplayName(
                    interviewer.FirstName,
                    null,
                    interviewer.LastName));
            var latestApplicationByCandidateAndJob = applications
                .Where(application =>
                    application.CandidateId != null &&
                    application.JobCode != null)
                .GroupBy(application => new
                {
                    CandidateId = application.CandidateId!,
                    JobCode = application.JobCode!
                })
                .ToDictionary(
                    group => (group.Key.CandidateId, group.Key.JobCode),
                    group => group
                        .OrderByDescending(application => application.CreatedDate)
                        .ThenByDescending(application => application.JobApplicationId)
                        .First()
                        .JobApplicationId);

            var result = new List<DashboardUpcomingInterview>(interviews.Count);
            foreach (var interview in interviews)
            {
                var localScheduledAt = DateTime.SpecifyKind(
                    interview.ScheduledDate.Date.Add(interview.ScheduleFromTime.ToTimeSpan()),
                    DateTimeKind.Unspecified);

                if (timeZone.IsInvalidTime(localScheduledAt))
                {
                    continue;
                }

                var scheduledAtUtc = TimeZoneInfo.ConvertTimeToUtc(localScheduledAt, timeZone);
                jobByCode.TryGetValue(interview.JobCode!, out var job);
                candidateById.TryGetValue(interview.CandidateId ?? string.Empty, out var candidateName);

                string? interviewerName = null;
                if (interview.Interviewerid.HasValue)
                {
                    interviewerById.TryGetValue(interview.Interviewerid.Value, out interviewerName);
                }

                int? applicationId = null;
                if (interview.CandidateId is not null && interview.JobCode is not null)
                {
                    latestApplicationByCandidateAndJob.TryGetValue(
                        (interview.CandidateId, interview.JobCode),
                        out applicationId);
                }

                result.Add(new DashboardUpcomingInterview
                {
                    InterviewId = interview.Id,
                    ApplicationId = applicationId,
                    CandidateId = interview.CandidateId,
                    CandidateName = candidateName,
                    JobId = job?.Id,
                    JobTitle = job?.JobTitle,
                    InterviewerId = interview.Interviewerid,
                    InterviewerName = interviewerName,
                    ScheduledAt = new DateTimeOffset(scheduledAtUtc)
                });
            }

            return result;
        }

        private static string? BuildDisplayName(params string?[] nameParts)
        {
            var displayName = string.Join(
                " ",
                nameParts.Where(part => !string.IsNullOrWhiteSpace(part))
                    .Select(part => part!.Trim()));

            return string.IsNullOrWhiteSpace(displayName) ? null : displayName;
        }
    }
}
