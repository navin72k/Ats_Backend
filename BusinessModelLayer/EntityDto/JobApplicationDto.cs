using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessModelLayer.EntityDto
{
    public class JobApplicationDto
    {
        public int? JobApplicationId { get; set; }
        public string? JobCode { get; set; }
        public string? JobTitle { get; set; }
        public string? JobDescription { get; set; }
        public string? JobLocation { get; set; }
        public string? JobType { get; set; }
        public int? NoOfOpenings { get; set; }
        public double? Experience {  get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime? ModifiedDate {  get; set; }
        public string? ModifiedBy { get; set; }
        public int? JobStatus { get; set; }

    }
}
