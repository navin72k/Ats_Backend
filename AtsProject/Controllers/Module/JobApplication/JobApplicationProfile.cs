using AtsProject.Controllers.Module.JobApplication.Request;
using AtsProject.Controllers.Module.JobApplication.Response;
using AutoMapper;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.NonEntity;

namespace AtsProject.Controllers.Module.JobApplication
{
    public class JobApplicationProfile :Profile
    {
        public JobApplicationProfile()
        {
            CreateMap<JobApplicationDto, JobApplicationResponse>()
                .ForMember(m=>m.JobApplicationId,opt=>opt.MapFrom(s=>s.JobApplicationId))
                .ForMember(m => m.JobId, opt => opt.MapFrom(s => s.JobId))
                .ForMember(m => m.JobCode, opt => opt.MapFrom(s => s.JobCode))
                .ForMember(m => m.CandidateId, opt => opt.MapFrom(s => s.CandidateId))
                .ForMember(m => m.ResumeScore, opt => opt.MapFrom(s => s.ResumeScore))
                .ForMember(m => m.FinalInterviewScore, opt => opt.MapFrom(s => s.FinalInterviewScore))
                .ForMember(m => m.Status, opt => opt.MapFrom(s => s.Status))
                .ForMember(m => m.AppliedDate, opt => opt.MapFrom(s => s.AppliedDate));
            CreateMap<JobApplicationPutRequest, JobApplicationDto>()
                .ForMember(m => m.JobApplicationId, opt => opt.MapFrom(s => s.JobApplicationId))
                .ForMember(m => m.JobId, opt => opt.MapFrom(s => s.JobId))
                .ForMember(m => m.JobCode, opt => opt.MapFrom(s => s.JobCode))
                .ForMember(m => m.CandidateId, opt => opt.MapFrom(s => s.CandidateId))
                .ForMember(m => m.ResumeScore, opt => opt.MapFrom(s => s.ResumeScore))
                .ForMember(m => m.FinalInterviewScore, opt => opt.MapFrom(s => s.FinalInterviewScore))
                .ForMember(m => m.Status, opt => opt.MapFrom(s => s.Status));
            CreateMap<JobDetailsForPipeline, JobDetailsForPipelineResponse>()
                .ForMember(m => m.JobApplicationId, opt => opt.MapFrom(s => s.JobApplicationId))
                .ForMember(m => m.JobId, opt => opt.MapFrom(s => s.JobId))
                .ForMember(m => m.JobCode, opt => opt.MapFrom(s => s.JobCode))
                .ForMember(m => m.CandidateId, opt => opt.MapFrom(s => s.CandidateId))
                .ForMember(m => m.CandidateName, opt => opt.MapFrom(s => s.CandidateName))
                .ForMember(m => m.ResumeScore, opt => opt.MapFrom(s => s.ResumeScore))
                .ForMember(m => m.FinalInterviewScore, opt => opt.MapFrom(s => s.FinalInterviewScore))
                .ForMember(m => m.EmailId, opt => opt.MapFrom(s => s.EmailId))
                .ForMember(m => m.Status, opt => opt.MapFrom(s => s.Status))
                .ForMember(m => m.AppliedDate, opt => opt.MapFrom(s => s.AppliedDate));
        }
    }
}
