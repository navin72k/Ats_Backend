using System;
using System.Collections.Generic;
using System.Text;
using BusinessModelLayer.Response;
using BusinessModelLayer.EntityDto;
namespace BusinessService.IService
{
    public interface IJobPostringService
    {
        Task<IEnumerable<JobPostingDto>> GetJobPostings();
        Task<JobApplicationDto> GetJobPostingById(int jobId);
        Task<ResponseMessage> PostJob(JobPostingDto jobPostingDto);
        Task<ResponseMessage> UpdateJob(JobPostingDto jobPostingDto);
        Task<ResponseMessage> DeleteJob(int  jobId);
    }
}
