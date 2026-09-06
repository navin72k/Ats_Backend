using System;
using System.Collections.Generic;
using System.Text;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
namespace BusinessService.IService
{
    public interface IInterviewScheduleService
    {
        Task<IEnumerable<InterviewScheduleDto>> GetAllInterviewScheduleAsync();
        Task<InterviewScheduleDto> GetInterviewScheduleByIdAsync(int? id);
        Task<IEnumerable<InterviewScheduleDto>> GetInterviewSchedulePendingAsync();
        Task<IEnumerable<InterviewScheduleDto>> GetInterviewScheduledAsync();
        Task<ResponseMessage> AddInterviewScheduleAsync(InterviewScheduleDto interviewScheduleDto);
        Task<ResponseMessage> UpdateInterviewScheduleAsync(InterviewScheduleDto interviewScheduleDto);
        Task<ResponseMessage> DeleteInterviewScheduleAsync(int? id);
        Task<ResponseMessage> SubmitInterviewerResponseAsync(string? candidateId, string? JobCOde, string? InterviewerComments, string? InterviewStatus);
    }

}
