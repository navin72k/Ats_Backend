using System;
using System.Collections.Generic;
using System.Text;
using BusinessService.IService;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
namespace BaseApplication.InterviewConfiguration
{
    public class InterviewConfigurationBase
    {
        private readonly IInterviewConfigurationService _interviewConfiguration;
        public InterviewConfigurationBase(IInterviewConfigurationService interviewConfiguration)
        {
            _interviewConfiguration = interviewConfiguration;
        }

        /// <summary>
        /// Get all interview configurations
        /// </summary>
        public async Task<IEnumerable<InterviewConfigurationDTO>> GetAllInterviewersBase()
        {
            return await _interviewConfiguration.GetAllInterviewers();
        }

        /// <summary>
        /// Get interview configurations by Job Id
        /// </summary>
        public async Task<IEnumerable<InterviewConfigurationDTO>> GetInterviewersByJobIdBase(int? jobId)
        {
            return await _interviewConfiguration.GetInterviewersByjobid(jobId);
        }

        /// <summary>
        /// Get interview configuration by Interview Id
        /// </summary>
        public async Task<InterviewConfigurationDTO> GetInterviewerByIdBase(int? interviewId)
        {
            return await _interviewConfiguration.GetInterviewerById(interviewId);
        }

        /// <summary>
        /// Add Interview Configuration
        /// </summary>
        public async Task<ResponseMessage> AddInterviewConfigurationBase(InterviewConfigurationDTO interviewConfigurationDTO)
        {
            interviewConfigurationDTO.CREATEDATE = DateTime.Now;
            return await _interviewConfiguration.AddInterviewConfiguration(interviewConfigurationDTO);
        }

        /// <summary>
        /// Update Interview Configuration
        /// </summary>
        public async Task<ResponseMessage> UpdateInterviewConfigurationBase(InterviewConfigurationDTO interviewConfigurationDTO)
        {
            var existsdata = await _interviewConfiguration.GetInterviewerById(interviewConfigurationDTO.InterviwId);
            if (existsdata == null)
            {
                return new ResponseMessage
                {
                    IsSuccess = false,
                    Message = "Interview Configuration Data Not Found For Update"
                };
            }
            interviewConfigurationDTO.CREATEDATE=existsdata.CREATEDATE;
            interviewConfigurationDTO.CREATEDBY=existsdata.CREATEDBY;
            interviewConfigurationDTO.MODIFIEDDATE=DateTime.Now;
            return await _interviewConfiguration.UpdateInterviewConfiguration(interviewConfigurationDTO);
        }

        /// <summary>
        /// Delete Interview Configuration
        /// </summary>
        public async Task<ResponseMessage> DeleteInterviewConfigurationBase(int? interviewId)
        {
            return await _interviewConfiguration.DeleteInterviewConfiguration(interviewId);
        }
    }
}
