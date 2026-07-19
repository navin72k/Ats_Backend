using ApplicationGate.DbContext;
using ApplicationGate.Entities;
using AutoMapper;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
using BusinessService.IService;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
namespace BusinessService.Service
{
    public class InterviewConfigurationService: IInterviewConfigurationService
    {
        private readonly InterviewConfigurationDbContext _interviewConfigurationDbContext;
        private readonly IMapper _mapper;
        public InterviewConfigurationService(InterviewConfigurationDbContext interviewConfigurationDbContext, IMapper mapper)
        {
            _interviewConfigurationDbContext = interviewConfigurationDbContext;
            _mapper = mapper;
        }
        public async Task<IEnumerable<InterviewConfigurationDTO>> GetAllInterviewers()
        {
            var interviewConfig = await _interviewConfigurationDbContext.interviewConfigurations.ToListAsync();
            var mappedData= _mapper.Map<IEnumerable<InterviewConfigurationDTO>>(interviewConfig);
            return mappedData;
        }
        public async Task<IEnumerable<InterviewConfigurationDTO>> GetInterviewersByjobid(int? jobid)
        {
            var interviewConfig=await _interviewConfigurationDbContext.interviewConfigurations.Where(inc=>inc.Job_id==jobid).ToListAsync();
            var mappedData = _mapper.Map<IEnumerable<InterviewConfigurationDTO>>(interviewConfig);
            return mappedData;
        }
        public async Task<InterviewConfigurationDTO> GetInterviewerById(int? interviewId)
        {
            var interviewConfig = await _interviewConfigurationDbContext.interviewConfigurations.FirstOrDefaultAsync(inc => inc.InterviwId== interviewId);
            var mappedData = _mapper.Map<InterviewConfigurationDTO>(interviewConfig);
            return mappedData;
        }
        public async Task<ResponseMessage> AddInterviewConfiguration(InterviewConfigurationDTO interviewConfigurationDTO)
        {
            try
            {
                if(interviewConfigurationDTO == null)
                {
                    return new ResponseMessage
                    {
                        IsSuccess = false,
                        Message = "Please provide Interview Configuation data"
                    };
                }
                var mappedData = _mapper.Map<InterviewConfiguration>(interviewConfigurationDTO);
                await _interviewConfigurationDbContext.AddAsync(mappedData);
                await _interviewConfigurationDbContext.SaveChangesAsync();
                return new ResponseMessage
                {
                    IsSuccess = true,
                    Message = "Interview Configuration Saved Successfully."
                };
            }
            catch(Exception ex)
            {
                return new ResponseMessage
                {
                    IsSuccess = false,
                    Message = ex.Message,
                };
            }
        }
        public async Task<ResponseMessage> UpdateInterviewConfiguration(InterviewConfigurationDTO interviewConfigurationDTO)
        {
            try
            {
                if(interviewConfigurationDTO == null)
                {
                    return new ResponseMessage
                    {
                        IsSuccess = false,
                        Message = "Interview Configuration Data not Found"
                    };
                }
                var existsdata = await _interviewConfigurationDbContext.interviewConfigurations.FirstOrDefaultAsync(inc => inc.InterviwId == interviewConfigurationDTO.InterviwId);
                if (existsdata==null)
                {
                    return new ResponseMessage
                    {
                        IsSuccess = false,
                        Message = "Interview Config Data Not Found"
                    };
                }
                _mapper.Map(interviewConfigurationDTO, existsdata);
                _interviewConfigurationDbContext.interviewConfigurations.Update(existsdata);
                await _interviewConfigurationDbContext.SaveChangesAsync();
                return new ResponseMessage
                {
                    IsSuccess = true,
                    Message = "Interview Configuration Updated Successfully"
                };
            }
            catch(Exception ex)
            {
                return new ResponseMessage
                {
                    IsSuccess = false,
                    Message = ex.Message,
                };
            }
        }
        public async Task<ResponseMessage> DeleteInterviewConfiguration(int? interviewId)
        {
            try
            {
                if(interviewId == null)
                {
                    return new ResponseMessage
                    {
                        IsSuccess = false,
                        Message = "Please select Interview config id"
                    };
                }
                var existstdata=await _interviewConfigurationDbContext.interviewConfigurations.FirstOrDefaultAsync(inc=>inc.InterviwId==interviewId);
                if (existstdata==null)
                {
                    return new ResponseMessage
                    {
                        IsSuccess = false,
                        Message = "Interview Config Data Not Found"
                    };
                }
                _interviewConfigurationDbContext.interviewConfigurations.Remove(existstdata);
                await _interviewConfigurationDbContext.SaveChangesAsync();
                return new ResponseMessage
                {
                    IsSuccess = true,
                    Message = "Interview Config Deleted Successfully"
                };
            }
            catch(Exception ex)
            {
                return new ResponseMessage
                {
                    IsSuccess = false,
                    Message = ex.Message,
                };
            }
        }
    }
}
