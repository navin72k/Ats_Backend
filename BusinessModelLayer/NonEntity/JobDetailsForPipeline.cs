using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessModelLayer.NonEntity
{
    public class JobDetailsForPipeline
    {
        public int? JobApplicationId { get; set; }
        public int? JobId { get; set; }
        public string? JobCode { get; set; }
        public string? CandidateId { get; set; }
        public string? CandidateName { get; set; }
        public decimal? ResumeScore { get; set; }
        public decimal? FinalInterviewScore { get; set; }
        public string? EmailId { get; set; }
        public string? Status { get; set; }
        public DateTime? AppliedDate { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
