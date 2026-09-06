namespace AtsProject.Controllers.Module.InterviewSchedule.Request
{
    public class InterviewSchedulePostRequest
    {
        public string? CandidateId { get; set; }
        public string? JobCode { get; set; }
        public int? Interviewerid { get; set; }
        public int? InterviewRound { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public TimeOnly? ScheduleFromTime { get; set; }
        public TimeOnly? ScheduleToTime { get; set; }
        //public DateTime? CreatedDate { get; set; }
        //public string? CreatedBy { get; set; }
        //public int? ScheduledStatus { get; set; }
    }
    public class InterviewSchedulePutRequest
    {
        public int? Id { get; set; }
        public string? CandidateId { get; set; }
        public string? JobCode { get; set; }
        public int? Interviewerid { get; set; }
        public int? InterviewRound { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public TimeOnly? ScheduleFromTime { get; set; }
        public TimeOnly? ScheduleToTime { get; set; }
        //public DateTime? ModifiedDate { get; set; }
        //public string? ModifiedBy { get; set; }
        //public int? ScheduledStatus { get; set; }
    }

    public class InterviewerResponseRequest
    {
        public string? CandidateId { get; set; }
        public string? JobCode { get; set; }
        public string? InterviewerComments { get; set; }
        public string? InterviewStatus { get; set; }
    }
}