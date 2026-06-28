namespace AtsProject.Controllers.Module.Candidate.Request
{
    public class CandidatePostRequest
    {
       // public string CID { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string PHONE_NO { get; set; }
        public string AADAHR_ID { get; set; }
        public string EMAIL_ID { get; set; }
        public string JOB_CODE { get; set; }
        public int? JOB_ID { get; set; }
        public double? EXP_YEAR { get; set; }
        public string Crit_Skills { get; set; }
        public string Opt_Skills { get; set; }
        public string Soft_Skills { get; set; }
        public double? Curr_CTC { get; set; }
        public double? EXP_CTC { get; set; }
        public int? NoticePeriod { get; set; }
        public string Current_Org { get; set; }
        public string RESUME_NAME { get; set; }
        public string RESUME_PATH { get; set; }
        public string PanNo { get; set; }
        public bool? IsServingNoticePeriod { get; set; }
        public string CANDIDATE_STATUS { get; set; }
        public string REF_id { get; set; }
        public string Ref_name { get; set; }
    }

    public class CandidatePuttRequest
    {
        public string CID { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string PHONE_NO { get; set; }
        public string AADAHR_ID { get; set; }
        public string EMAIL_ID { get; set; }
        public string JOB_CODE { get; set; }
        public int? JOB_ID { get; set; }
        public double? EXP_YEAR { get; set; }
        public string Crit_Skills { get; set; }
        public string Opt_Skills { get; set; }
        public string Soft_Skills { get; set; }
        public double? Curr_CTC { get; set; }
        public double? EXP_CTC { get; set; }
        public int? NoticePeriod { get; set; }
        public string Current_Org { get; set; }
        public string RESUME_NAME { get; set; }
        public string RESUME_PATH { get; set; }
        public string PanNo { get; set; }
        public bool? IsServingNoticePeriod { get; set; }
        public string CANDIDATE_STATUS { get; set; }
        public string REF_id { get; set; }
        public string Ref_name { get; set; }
    }
}
