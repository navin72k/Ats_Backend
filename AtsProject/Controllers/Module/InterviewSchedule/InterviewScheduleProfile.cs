using AtsProject.Controllers.Module.InterviewSchedule.Request;
using AtsProject.Controllers.Module.InterviewSchedule.Response;
using AutoMapper;
using BusinessModelLayer.EntityDto;

namespace AtsProject.Controllers.Module.InterviewSchedule
{
    public class InterviewScheduleProfile:Profile
    {
        public InterviewScheduleProfile()
        {
            CreateMap<InterviewScheduleDto, InterviewScheduleResponse>();
            CreateMap<InterviewSchedulePostRequest, InterviewScheduleDto>();
            CreateMap<InterviewSchedulePutRequest, InterviewScheduleDto>();
        }
    }
}
