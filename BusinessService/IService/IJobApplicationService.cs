using System;
using System.Collections.Generic;
using System.Text;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
namespace BusinessService.IService
{
    public interface IJobApplicationService
    {
        Task<IEnumerable<JobApplicationDto>> GetJobApplicationAsync();
        Task<JobApplicationDto> GetJobApplicationByIdAsync(int? id);
        Task<ResponseMessage> AddJobApplicationAsync(JobApplicationDto jobApplicationDto);
        Task<ResponseMessage> UpdateJobApplicationAsync(JobApplicationDto jobApplicationDto);
        Task<ResponseMessage> DeleteJobApplicationAsync(int id);
        Task<IEnumerable<JobApplicationDto>> GetJobApplicationByStatus(int jobid, string status);
        Task<IEnumerable<JobApplicationDto>> GetJobApplicationByJobId(int?  jobId);
        Task<IEnumerable<JobApplicationDto>> GetJobApplicationByCandidate(string candidateId);
        Task<ResponseMessage> ChangeApplicationStatus(int? id, string status);
    }
}
