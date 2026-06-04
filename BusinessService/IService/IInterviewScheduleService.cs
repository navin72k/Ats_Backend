using System;
using System.Collections.Generic;
using System.Text;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
namespace BusinessService.IService
{
    public interface IInterviewScheduleService
    {
        Task<IEnumerable<InterviewScheduleDto>> GetInterviewScheduleAsync();
        Task<InterviewScheduleDto> GetInterviewScheduleByIdAsync(string id);
        Task<ResponseMessage> AddInterviewScheduleAsync(InterviewScheduleDto interviewScheduleDto);
        Task<ResponseMessage> UpdateInterviewScheduleAsync(InterviewScheduleDto interviewScheduleDto);
        Task<ResponseMessage> DeleteInterviewScheduleAsync(string id);
    }
}
