using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessModelLayer.EntityDto
{
    public class CandidateRegistrationDto
    {
        public int? CandidateId {  get; set; }
        public string? FullName {  get; set; }
        public string? Email {  get; set; }
        public string? PhoneNo {  get; set; }
        public string? Password {  get; set; }
        public bool? IsActive {  get; set; }
        public int? CRole {  get; set; }
    }
}
