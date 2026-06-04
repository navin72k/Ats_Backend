using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessModelLayer.EntityDto
{
    public class CandidateDto
    {
        public string CandidateId {  get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public int? JobId { get; set; }
        public string ResumeName { get; set; }
        public string ResumePath { get; set; }
        public string PanNo { get; set; }
        public bool? IsDisabled {  get; set; }
        public int? CandidateStatus { get; set; }

    }
}
