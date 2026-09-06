using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
using BusinessService.IService;

namespace BaseApplication.InterviewSchedule
{
    public class InterviewScheduleBase
    {
        private readonly IInterviewScheduleService _interviewScheduleService;

        public InterviewScheduleBase(IInterviewScheduleService interviewScheduleService)
        {
            _interviewScheduleService = interviewScheduleService;
        }

        #region Get

        public async Task<IEnumerable<InterviewScheduleDto>> GetAllInterviewScheduleBase()
        {
            var scheduleData = await _interviewScheduleService.GetAllInterviewScheduleAsync();

            if (scheduleData == null || !scheduleData.Any())
                return Enumerable.Empty<InterviewScheduleDto>();

            return scheduleData;
        }

        public async Task<InterviewScheduleDto> GetInterviewScheduleByIdBase(int? id)
        {
            if (id==0)
                return new InterviewScheduleDto();

            return await _interviewScheduleService.GetInterviewScheduleByIdAsync(id);
        }

        public async Task<IEnumerable<InterviewScheduleDto>> GetInterviewSchedulePendingBase()
        {
            var scheduleData = await _interviewScheduleService.GetInterviewSchedulePendingAsync();
            if (scheduleData == null || !scheduleData.Any())
                return Enumerable.Empty<InterviewScheduleDto>();
            return scheduleData;
        }
        public async Task<IEnumerable<InterviewScheduleDto>> GetInterviewScheduledBase()
        {
            var scheduleData = await _interviewScheduleService.GetInterviewScheduledAsync();
            if (scheduleData == null || !scheduleData.Any())
                return Enumerable.Empty<InterviewScheduleDto>();
            return scheduleData;
        }
        #endregion

        #region Add

        public async Task<ResponseMessage> AddInterviewScheduleBase(InterviewScheduleDto interviewScheduleDto)
        {
            if (interviewScheduleDto == null)
            {
                return new ResponseMessage
                {
                    IsSuccess = false,
                    Message = "Interview schedule data is required."
                };
            }

            return await _interviewScheduleService.AddInterviewScheduleAsync(interviewScheduleDto);
        }

        #endregion

        #region Update

        public async Task<ResponseMessage> UpdateInterviewScheduleBase(InterviewScheduleDto interviewScheduleDto)
        {
            if (interviewScheduleDto == null)
            {
                return new ResponseMessage
                {
                    IsSuccess = false,
                    Message = "Interview schedule data is required."
                };
            }

            return await _interviewScheduleService.UpdateInterviewScheduleAsync(interviewScheduleDto);
        }

        #endregion

        #region Delete

        public async Task<ResponseMessage> DeleteInterviewScheduleBase(int? id)
        {
            if (id==0)
            {
                return new ResponseMessage
                {
                    IsSuccess = false,
                    Message = "Interview Schedule Id is required."
                };
            }

            return await _interviewScheduleService.DeleteInterviewScheduleAsync(id);
        }

        public async Task<ResponseMessage> SubmitInterviewerResponseBase(string? CandidateId, string? JobCode, string? InterviewerComments, string? InterviewStatus)
        {
            if (CandidateId == null || JobCode == null || InterviewerComments == null || InterviewStatus == null)
            {
                return new ResponseMessage
                {
                    IsSuccess = false,
                    Message = "Interviewer response data is required."
                };
            }
            return await _interviewScheduleService.SubmitInterviewerResponseAsync(CandidateId, JobCode, InterviewerComments, InterviewStatus);
        }

        #endregion
    }
}