using ApplicationGate.AdoConnection;
using ApplicationGate.Configuration;
using ApplicationGate.DbContext;
using ApplicationGate.Entities;
using AutoMapper;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
using BusinessService.IService;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
namespace BusinessService.Service
{
    public class InterviewScheduleService: IInterviewScheduleService
    {
        public readonly IMapper _mapper;
        public readonly InterviewScheduleDbContext _interviewScheduleDbContext;
        private readonly ISpExecutor _spExecutor;

        public InterviewScheduleService( IMapper mapper, InterviewScheduleDbContext interviewScheduleDbContext, ISpExecutor spExecutor)
        {
            _mapper = mapper;
            _interviewScheduleDbContext = interviewScheduleDbContext;
            _spExecutor = spExecutor;
        }
        public async Task<IEnumerable<InterviewScheduleDto>> GetAllInterviewScheduleAsync()
        {
            var scheduledData=await _interviewScheduleDbContext.interviewSchedules.ToListAsync();
            var mappedDate = _mapper.Map<List<InterviewSchedule>, List<InterviewScheduleDto>>(scheduledData);
            return mappedDate;
        }
        public async Task<InterviewScheduleDto> GetInterviewScheduleByIdAsync(int? id)
        {
            var scheduledData = await _interviewScheduleDbContext.interviewSchedules.FirstOrDefaultAsync(x => x.Id == id);
            var mappedDate = _mapper.Map<InterviewSchedule, InterviewScheduleDto>(scheduledData);
            return mappedDate;
        }
        public async Task<IEnumerable<InterviewScheduleDto>> GetInterviewSchedulePendingAsync()
        {
            var scheduledData = await _interviewScheduleDbContext.interviewSchedules.Where(x => x.ScheduledStatus == 0).ToListAsync();
            var mappedDate = _mapper.Map<List<InterviewSchedule>, List<InterviewScheduleDto>>(scheduledData);
            return mappedDate;
        }
        public async Task<IEnumerable<InterviewScheduleDto>> GetInterviewScheduledAsync()
        {
            var scheduledData = await _interviewScheduleDbContext.interviewSchedules.Where(x => x.ScheduledStatus == 1 || x.ScheduledStatus == 2).ToListAsync();
            var mappedDate = _mapper.Map<List<InterviewSchedule>, List<InterviewScheduleDto>>(scheduledData);
            return mappedDate;
        }
        public async Task<ResponseMessage> AddInterviewScheduleAsync(InterviewScheduleDto interviewScheduleDto)
        {
            try
            {
                if (interviewScheduleDto == null) return new ResponseMessage { Message = "Please fill data", IsSuccess = false };
                var mappedData = _mapper.Map<InterviewScheduleDto, InterviewSchedule>(interviewScheduleDto);
                _interviewScheduleDbContext.interviewSchedules.Add(mappedData);
                await _interviewScheduleDbContext.SaveChangesAsync();
                return new ResponseMessage { Message = "Data Saved Successfully", IsSuccess = true };
            }
            catch (Exception ex)
            {
                return new ResponseMessage { Message = ex.Message, IsSuccess = false };
            }
        }
        public async Task<ResponseMessage> UpdateInterviewScheduleAsync(InterviewScheduleDto interviewScheduleDto)
        {
            try
            {
                if (interviewScheduleDto == null) return new ResponseMessage { Message = "Please fill data", IsSuccess = false };
                var existingData = await _interviewScheduleDbContext.interviewSchedules.FirstOrDefaultAsync(x => x.Id == interviewScheduleDto.Id);
                if (existingData == null) return new ResponseMessage { Message = "Data not found", IsSuccess = false };
                interviewScheduleDto.CreatedBy = existingData.CreatedBy;
                interviewScheduleDto.CreatedDate = existingData.CreatedDate;
                if(existingData.ScheduledStatus==1 || existingData.ScheduledStatus==2)
                {
                    interviewScheduleDto.ScheduledStatus = 2;
                }
                else
                {
                    interviewScheduleDto.ScheduledStatus = 1;
                }
                _mapper.Map(interviewScheduleDto, existingData);
                _interviewScheduleDbContext.interviewSchedules.Update(existingData);
                await _interviewScheduleDbContext.SaveChangesAsync();
                return new ResponseMessage { Message = "Data Updated Successfully", IsSuccess = true };
            }
            catch (Exception ex)
            {
                return new ResponseMessage { Message = ex.Message, IsSuccess = false };
            }

        }
        public async Task<ResponseMessage> DeleteInterviewScheduleAsync(int? id)
        {
            var existingData = await _interviewScheduleDbContext.interviewSchedules.FirstOrDefaultAsync(x => x.Id == id);
            if (existingData == null) return new ResponseMessage { Message = "Data not found", IsSuccess = false };
            _interviewScheduleDbContext.interviewSchedules.Remove(existingData);
            await _interviewScheduleDbContext.SaveChangesAsync();
            return new ResponseMessage { Message = "Data Deleted Successfully", IsSuccess = true };
        }

        public async Task<ResponseMessage> SubmitInterviewerResponseAsync(string? candidateId, string? JobCOde, string? InterviewerComments, string? InterviewStatus)
        {
            try
            {
                var cmd = new SpCommand
                {
                    CommandType = System.Data.CommandType.StoredProcedure,
                    CommandText = Constant.usp_SubmitInterviewReview
                };
                cmd.AddParameter("@JobCode", JobCOde);
                cmd.AddParameter("@CandidateId", candidateId);
                cmd.AddParameter("@InterviewerComment", InterviewerComments);
                cmd.AddParameter("@InterviewStatus", InterviewStatus);
                cmd.AddParameter("@ResponseMessage", null, ParamDirection.Output, DbType.String, 500);
                cmd.AddParameter("@IsSucceed", null, ParamDirection.Output, DbType.Boolean);
                await _spExecutor.ExecuteNonQueryAsync(cmd);

                return new ResponseMessage
                {
                    IsSuccess = cmd.GetOutputValue<bool>("@IsSucceed"),
                    Message = cmd.GetOutputValue<string>("@ResponseMessage") ?? string.Empty
                };
            }
            catch (Exception ex)
            {
                return new ResponseMessage { Message = ex.Message, IsSuccess = false };
            }
        }

    }
}
