using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessModelLayer.NonEntity
{
    public class CandidateJobApplication
    {
        public string? CandidateId { get; set; }
        public string? CandidateName { get; set; }
        public string? JobTitle { get; set; }
        public string? JobDescription { get; set; }
        public string? JobCode { get; set; }
        public string? Department { get; set; }
        public string? Section { get; set; }
        public string? Designation { get; set; }
        public string? CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public string? CriticalSkills { get; set; }
        public string? SoftSkills { get; set; }
        public string? OptionalSkills { get; set; }
        public string? ApplicationStatus { get; set; }
        public decimal? ResumeScore { get; set; }
        public decimal? FinalInterviewScore { get; set; }
        public string? CandidateEmail { get; set; }
        public string? CandidatePhone { get; set; }
    }
}
