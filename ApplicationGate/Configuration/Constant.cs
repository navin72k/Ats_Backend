using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationGate.Configuration
{
    public static partial class Constant
    {
        public const string Usp_ApproveJobPosting  = "[dbo].[Usp_ApproveJobPosting]";
        public const string Usp_GetPendingJobs     = "[dbo].[Usp_GetPendingJobs]";
        public const string Usp_JOB_POSTING_Crud   = "[dbo].[Usp_JOB_POSTING_Crud]";
        public const string Usp_MANAGE_CANDIDATE   = "[dbo].[Usp_MANAGE_CANDIDATE]";
        public const string Usp_CandidatesCrud     = "[dbo].[Usp_CandidatesCrud]";
        public const string Usp_GetCandidates      = "[dbo].[Usp_GetCandidates]";
        public const string Usp_GetResumeUpload    = "[dbo].[Usp_GetResumeUpload]";
        public const string Usp_ResumeUploadCrud   = "[dbo].[Usp_ResumeUploadCrud]";
        public const string Usp_CandidateRegistration = "[dbo].[Usp_CandidateRegistration]";
        public const string Usp_GetCandidateCred   = "[dbo].[Usp_GetCandidateCred]";
        public const string Usp_ListItem           = "[dbo].[Usp_ListItem]";
        public const string Usp_GetApiConfiguration = "[dbo].[Usp_GetApiConfiguration]";
        public const string usp_SubmitInterviewReview= "[dbo].[usp_SubmitInterviewReview]";
    }
}
