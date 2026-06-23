using AutoMapper;
using BusinessService.IService;
using BusinessService.Service;
using BaseApplication.ItemList;
using ApplicationGate.Configuration;
using ApplicationGate.DtoMapping;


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
                typeof(CandidateProfile).Assembly
            );
            return services;
        }
    }
}
