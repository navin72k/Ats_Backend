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

        public async Task<IEnumerable<InterviewScheduleDto>> GetInterviewScheduleBase()
        {
            var scheduleData = await _interviewScheduleService.GetInterviewScheduleAsync();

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

        #endregion
    }
}