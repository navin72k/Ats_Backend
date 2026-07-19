namespace AtsProject.Controllers.Module.JobPosting.Request
{
    public class JobPostingPost
    {
        //public int Id { get; set; }
        public string JOB_CODE { get; set; }
        public string JOB_Title { get; set; }
        public string JOB_Description { get; set; }
        public string Dept_id { get; set; }
        public string Sec_id { get; set; }
        public string Des_Id { get; set; }
        public string Coid { get; set; }
        public int? No_Vacancy { get; set; }
        public string Crit_Skills { get; set; }
        public string Sof_Skills { get; set; }
        public string Opt_Skills { get; set; }
        public string Loc_id { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string STATUS { get; set; }
        public double? CTCFROM { get; set; }
        public double? CTCTO { get; set; }
        public float? EXP_YEAR { get; set; }
        public string APPROVEDBY { get; set; }
        public bool ISACTIVE { get; set; }
        public int? INTERVIEW_ROUNDS { get; set; }
        public List<string?> INTERVIEWERID { get; set; }
    }
    public class JobPostingPut
    {
        public int Id { get; set; }
        public string JOB_CODE { get; set; }
        public string JOB_Title { get; set; }
        public string JOB_Description { get; set; }
        public string Dept_id { get; set; }
        public string Sec_id { get; set; }
        public string Des_Id { get; set; }
        public string Coid { get; set; }
        public int? No_Vacancy { get; set; }
        public string Crit_Skills { get; set; }
        public string Sof_Skills { get; set; }
        public string Opt_Skills { get; set; }
        public string Loc_id { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string STATUS { get; set; }
        public double? CTCFROM { get; set; }
        public double? CTCTO { get; set; }
        public float? EXP_YEAR { get; set; }
        public string APPROVEDBY { get; set; }
        public bool ISACTIVE { get; set; }
        public int? INTERVIEW_ROUNDS { get; set; }
        public List<string?> INTERVIEWERID { get; set; }
    }
}
