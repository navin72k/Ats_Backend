using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.NonEntity;
using BusinessService.IService;
namespace BaseApplication.Dashboard
{
    public class DashboardSummary
    {
        private readonly IInterviewScheduleService _interviewScheduleService;
        private readonly IJobApplicationService _jobApplicationService;
        private readonly ICandidateService _candidateService;
        private readonly IJobPostingService _jobPostingService;
        public DashboardSummary(IInterviewScheduleService interviewScheduleService, IJobApplicationService jobApplicationService, 
            ICandidateService candidateService, IJobPostingService jobPostingService)
        {
            _interviewScheduleService = interviewScheduleService;
            _jobApplicationService = jobApplicationService;
            _candidateService = candidateService;
            _jobPostingService = jobPostingService;
        }

        public async Task<GetDashboardSummaryDbo> GetDashboardSummaryAsync()
        {
            var interviewData = await _interviewScheduleService.GetInterviewScheduleAsync();
            var jobApplication = await _jobApplicationService.GetJobApplicationAsync();
            var candidateData = await _candidateService.GetAllCandidateAsync();
            var jobData = await _jobPostingService.GetJobPostings();
            var candidateSummary = new CandidateSummary
            {
                Joined = candidateData.Count(x => x.CANDIDATE_STATUS == "12"),
                Inprogress = candidateData.Count(x => x.CANDIDATE_STATUS !="12"||x.CANDIDATE_STATUS!="3"||x.CANDIDATE_STATUS!="0"),
                Rejected = candidateData.Count(x => x.CANDIDATE_STATUS == "3"),
                PendingCandidate = candidateData.Count(x => x.CANDIDATE_STATUS == "0")
            };
            var jobSummary = new JobSummary
            {
                ClosedJob=jobData.Count(x=> (x.EndDate ?? DateTime.MinValue).Date < DateTime.Today && x.STATUS == "A"),
                OpenedJob = jobData.Count(x => (x.EndDate ?? DateTime.MinValue).Date >= DateTime.Today && x.STATUS == "A"),
                PendingJob = jobData.Count(x => x.STATUS == "U")
            };
            var interviewSummary = new InterviewSummary
            {
                Completed = interviewData.Count(x => x.ScheduledStatus == 1),
                Upcoming = interviewData.Count(x => x.ScheduledDate >= DateTime.Today && (x.ScheduledStatus != 1 && x.ScheduledStatus != 3) && x.ScheduleToTime >= TimeOnly.FromDateTime(DateTime.Now)),
                NotAttended = interviewData.Count(x => x.ScheduledStatus == 3)
            };
            return new GetDashboardSummaryDbo
            {
                interviewSummary= interviewSummary,
                jobSummary = jobSummary,
                candidateSummary = candidateSummary
            };
        }
    }
}
