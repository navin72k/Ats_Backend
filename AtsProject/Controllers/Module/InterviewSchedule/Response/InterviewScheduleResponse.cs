using System.Text.Json.Serialization;

namespace AtsProject.Controllers.Module.InterviewSchedule.Response
{
    public class InterviewScheduleResponse
    {
        [JsonPropertyName("Interview Id")]
        public int? Id { get; set; }
        [JsonPropertyName("Candiate Id")]
        public string? CandidateId { get; set; }
        [JsonPropertyName("Job Code")]
        public string? JobCode { get; set; }
        [JsonPropertyName("Interviewer Id")]
        public int? Interviewerid { get; set; }
        [JsonPropertyName("Interview Round")]
        public int? InterviewRound { get; set; }
        [JsonPropertyName("Schedule Date")]
        public DateTime? ScheduledDate { get; set; }
        [JsonPropertyName("Schedule StartTime")]
        public TimeOnly? ScheduleFromTime { get; set; }
        [JsonPropertyName("Schedule EndTime")]
        public TimeOnly? ScheduleToTime { get; set; }
        [JsonPropertyName("Created Date")]
        public DateTime? CreatedDate { get; set; }
        [JsonPropertyName("Created By")]
        public string? CreatedBy { get; set; }
        [JsonPropertyName("Modified Date")]
        public DateTime? ModifiedDate { get; set; }
        [JsonPropertyName("Modified By")]
        public string? ModifiedBy { get; set; }
        [JsonPropertyName("Scheduled Status")]
        public int? ScheduledStatus { get; set; }
        [JsonPropertyName("Interviewer Comments")]
        public string? InterCommnet { get; set; }
        [JsonPropertyName("Interview Status")]
        public string? InterviewStatus { get; set; }
        [JsonPropertyName("Enable Response")]
        public Boolean? EnableResponse { get; set; }
    }
}
