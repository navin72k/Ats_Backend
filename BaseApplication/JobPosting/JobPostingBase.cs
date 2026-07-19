using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
using BusinessService.IService;
using System;
using System.Collections.Generic;
using System.Text;
namespace BaseApplication.JobPosting
{
    public class JobPostingBase
    {
        private readonly IJobPostingService _jobPostingService;
        private readonly IInterviewConfigurationService _interviewConfigurationService;
        public JobPostingBase(IJobPostingService jobPostingService, IInterviewConfigurationService interviewConfigurationService)
        {
            _jobPostingService = jobPostingService;
            _interviewConfigurationService = interviewConfigurationService;
        }
        public async Task<IEnumerable<JobPostingDto>> GetJobPostingsBase()
        {
            var jobdata = await _jobPostingService.GetJobPostings();
            var mappeddata = jobdata.Select(jp =>
            {
                jp.STATUS = jp.STATUS switch
                {
                    "A" => "Approved",
                    "R" => "Rejected",
                    _ => "Pending"
                };
                return jp;
            });
            return mappeddata;
        }
        public async Task<JobPostingDto> GetJobPostingByIdBase(int jobId)
        {
            var jobposting = await _jobPostingService.GetJobPostingById(jobId);
            if (jobposting == null)
            {
                return new JobPostingDto();
            }
            var interviewConfig = await _interviewConfigurationService.GetInterviewersByjobid(jobId);
            if(interviewConfig != null)
            {
                var interwerids = interviewConfig.OrderBy(inc => inc.NoOfRounds).Select(inc => inc.InterviewrId).ToList();
                jobposting.INTERVIEWERID=string.Join(",", interwerids);
            }
            return jobposting;
        }
        public async Task<ResponseMessage> PostJobBase(JobPostingDto jobPostingDto, string userid)
        {
            var result = await _jobPostingService.PostJob(jobPostingDto, userid);
            return result;
        }
        public async Task<ResponseMessage> UpdateJobBase(JobPostingDto jobPostingDto, string userid)
        {
            var result = await _jobPostingService.UpdateJob(jobPostingDto, userid);
            return result;
        }
        public async Task<ResponseMessage> DeleteJobBase(int jobId)
        {
            var result = await _jobPostingService.DeleteJob(jobId);
            return result;
        }
    }
}
