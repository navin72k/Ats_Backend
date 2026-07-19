using System;
using System.Collections.Generic;
using System.Text;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
namespace BusinessService.IService
{
    public interface IInterviewConfigurationService
    {
        Task<IEnumerable<InterviewConfigurationDTO>> GetAllInterviewers();
        Task<IEnumerable<InterviewConfigurationDTO>> GetInterviewersByjobid(int? jobid);
        Task<InterviewConfigurationDTO> GetInterviewerById(int? interviewId);
        Task<ResponseMessage> AddInterviewConfiguration(InterviewConfigurationDTO interviewConfigurationDTO);
        Task<ResponseMessage> UpdateInterviewConfiguration(InterviewConfigurationDTO interviewConfigurationDTO);
        Task<ResponseMessage> DeleteInterviewConfiguration(int? interviewId);
    }
}
