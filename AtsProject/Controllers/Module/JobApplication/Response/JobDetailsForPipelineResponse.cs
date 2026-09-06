using System.Text.Json.Serialization;

namespace AtsProject.Controllers.Module.JobApplication.Response
{
    public class JobDetailsForPipelineResponse
    {
        [JsonPropertyName("Job Application Id")]
        public int? JobApplicationId { get; set; }
        [JsonPropertyName("Job Id")]
        public int? JobId { get; set; }
        [JsonPropertyName("Job Code")]
        public string? JobCode { get; set; }
        [JsonPropertyName("Candidate Id")]
        public string? CandidateId { get; set; }
        [JsonPropertyName("name")]
        public string? CandidateName { get; set; }
        [JsonPropertyName("Resume Score")]
        public decimal? ResumeScore { get; set; }
        [JsonPropertyName("Final InterView Score")]
        public decimal? FinalInterviewScore { get; set; }
        [JsonPropertyName("email")]
        public string? EmailId { get; set; }
        [JsonPropertyName("Status")]
        public string? Status { get; set; }
        [JsonPropertyName("Applied Date")]
        public DateTime? AppliedDate { get; set; }
       
    }
}
