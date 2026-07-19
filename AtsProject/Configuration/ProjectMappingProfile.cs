using ApplicationGate.Configuration;
using ApplicationGate.DtoMapping;
using AtsProject.Controllers.Authentication;
using AtsProject.Controllers.Module.Candidate;
using AtsProject.Controllers.Module.JobPosting;
using AtsProject.Controllers.Module.ResumeBank;
using AutoMapper;
using BaseApplication.ItemList;
using BusinessService.IService;
using BusinessService.Service;


namespace AtsProject.Configuration
{
    public static class ProjectMappingProfile 
    {
        public static IServiceCollection AddProjectAutoMapper(this IServiceCollection services)
        {
            services.AddAutoMapper(
                typeof(UserProfile).Assembly,               // ApplicationGate profiles
                typeof(ProjectMappingProfile).Assembly,     // AtsProject profiles
                typeof(ItemListProfile).Assembly,            // 
                typeof(Item_ListProfile).Assembly,           //BaseApplication profiles
                typeof(CandidateProfile).Assembly,      //ApplicationGate profiles
                typeof(JobApplicationProfile).Assembly,
                typeof(InterviewScheduleProfile).Assembly,
                typeof(CandidateMapProfile).Assembly,
                typeof(AuthMapperProfile).Assembly,
                typeof(JobPostingProfile).Assembly,
                typeof(ResumeMapperProfile).Assembly,
                typeof(JobPostingMapProfile).Assembly,
                typeof(JobApplicationProfile).Assembly,
                typeof(InterviewConfigurationProfile).Assembly
            );
            return services;
        }
    }
}
