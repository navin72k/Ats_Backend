namespace AtsProject.Controllers.Module.Dashboard.Response
{
    public class GetDashboardSummaryResponse
    {
        public CandidateSummary candidateSummary { get; set; }
        public JobSummary jobSummary { get; set; }
        public InterviewSummary interviewSummary {  get; set; }
    }
    public class CandidateSummary
    {
        public int? Joined { get; set; }
        public int? Inprogress { get; set; }
        public int? Rejected { get; set; }
        public int? PendingCandidate {  get; set; }
    }
    public class JobSummary
    {
        public int? ClosedJob { get; set; }
        public int? OpenedJob { get; set; }
        public int? PendingJob { get; set; }
    }
    public class InterviewSummary
    {
        public int? Completed { get; set; }
        public int? Upcoming { get; set; }
    }

}
