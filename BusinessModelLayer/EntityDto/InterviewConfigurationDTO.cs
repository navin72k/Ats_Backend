using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessModelLayer.EntityDto
{
    public class InterviewConfigurationDTO
    {
        public int? InterviwId { get; set; }
        public string? Job_Code { get; set; }
        public int? Job_id { get; set; }
        public int? InterviewrId { get; set; }
        public int? NoOfRounds { get; set; }
        public DateTime? CREATEDATE { get; set; }
        public string? CREATEDBY { get; set; }
        public DateTime? MODIFIEDDATE { get; set; }
        public string? MODIFYBY { get; set; }
    }
}
