using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessModelLayer.Response
{
    public class JobApplicationProcessSummary
    {
        public int? Stagged {  get; set; }
        public int? Inprogress {  get; set; }
        public int? Shortlist {  get; set; }
        public int? Reject {  get; set; }
        public int? InterviewProcess{  get; set; }
        public int? HrProcess { get; set; }
        public int? OfferLetterRelease { get; set; }
        public int? WaitingForApproval { get; set; }
        public int? Approved {  get; set; }
        public int? OfferLetterSend {  get; set; }
        public int? OfferLetterAccepted { get; set; }
        public int? OfferRejecetd { get; set; }
        public int? Joined {  get; set; }
    }
}
