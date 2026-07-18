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
        public JobPostingBase(IJobPostingService jobPostingService)
        {
            _jobPostingService=jobPostingService;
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
