using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessModelLayer.EntityDto
{
    public class ResumeUploadDto
    {
        public int? Id { get; set; }
        public string? ResumeName {  get; set; }
        public string? StoragePath {  get; set; }
        public string? R_Status {  get; set; }
        public string? OriginalFileNAME {  get; set; }
    }
}
