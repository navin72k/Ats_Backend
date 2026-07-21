using System;
using System.Collections.Generic;
using System.Text;
using BusinessModelLayer.Response;
using BusinessModelLayer.EntityDto;
namespace BusinessService.IService
{
    public interface IJobPostingService
    {
        Task<IEnumerable<JobPostingDto>> GetJobPostings();
        Task<JobPostingDto> GetJobPostingById(int jobId);
        Task<ResponseMessage> PostJob(JobPostingDto jobPostingDto, string userid);
        Task<ResponseMessage> UpdateJob(JobPostingDto jobPostingDto,string userid);
        Task<ResponseMessage> DeleteJob(int  jobId);
        Task<IEnumerable<JobPostingDto>> GetActiveJobPostings();
    }
}
