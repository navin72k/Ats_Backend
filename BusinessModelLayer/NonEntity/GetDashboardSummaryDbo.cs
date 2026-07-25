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
        public int Joined { get; set; }
        public int Inprogress { get; set; }
        public int Rejected { get; set; }
        public int PendingCandidate { get; set; }
    }
    public class JobSummary
    {
        public int ClosedJob { get; set; }
        public int OpenedJob { get; set; }
        public int PendingJob { get; set; }
    }
    public class InterviewSummary
    {
        public int Completed { get; set; }
        public int Upcoming { get; set; }
        public int NotAttended { get; set; }
    }
}
