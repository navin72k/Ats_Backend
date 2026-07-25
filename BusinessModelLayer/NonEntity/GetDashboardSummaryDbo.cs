using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessModelLayer.NonEntity
{
    public class GetDashboardSummaryDbo
    {
        public CandidateSummary candidateSummary { get; set; } = new();
        public JobSummary jobSummary { get; set; } = new();
        public InterviewSummary interviewSummary { get; set; } = new();
    }
    public class CandidateSummary
    {
        public int? Joined { get; set; } = 0;
        public int? Inprogress { get; set; } = 0;
        public int? Rejected { get; set; } = 0;
        public int? PendingCandidate { get; set; } = 0;
    }
    public class JobSummary
    {
        public int? ClosedJob { get; set; } = 0;
        public int? OpenedJob { get; set; } = 0;
        public int? PendingJob { get; set; } = 0;
    }
    public class InterviewSummary
    {
        public int? Completed { get; set; } = 0;
        public int? Upcoming { get; set; } = 0;
        public int? NotAttended { get; set; } = 0;
    }
}
