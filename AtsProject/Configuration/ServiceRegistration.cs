using ApplicationGate.AdoConnection;
using ApplicationGate.Configuration;
using ApplicationGate.DbContext;
using ApplicationGate.DtoMapping;
using AutoMapper;
using BaseApplication.Candidate;
using BaseApplication.Dashboard;
using BaseApplication.FileStorage;
using BaseApplication.InterviewConfiguration;
using BaseApplication.InterviewSchedule;
using BaseApplication.ItemList;
using BaseApplication.JobApplication;
using BaseApplication.JobPosting;
using BaseApplication.JobDescription;
using BaseApplication.ProfileData;
using BaseApplication.ResumeParser;
using AtsProject.Services.DocumentConversion;
using BusinessModelLayer.EntityDto;
using BusinessService.IService;
using BusinessService.Service;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AtsProject.Configuration
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddProjectServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Register DbContexts from ApplicationGate project
            services.AddApplicationGateDbContexts(configuration);

            // AutoMapper - register profiles from ApplicationGate and this project
            //services.AddAutoMapper(typeof(ApplicationGate.DtoMapping.UserProfile).Assembly,
            //                       typeof(ProjectMappingProfile).Assembly);
            services.AddProjectAutoMapper();
            //Ado DI
            services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
            services.AddScoped<ISpExecutor, SpExecutor>();
            // Business services
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IUserProfileCacheService, UserProfileCacheService>();
            services.AddScoped<ILoggerService, LoggerService>();
            services.AddScoped<IitemListService, ItemListService>();
            services.AddScoped<ICandidateService, CandidateService>();
            services.AddScoped<IInterviewScheduleService, InterviewScheduleService>();
            services.AddScoped<IJobApplicationService, JobApplicationService>();
            services.AddScoped<IDashboardAccessQueryService, DashboardAccessQueryService>();
            services.AddScoped<IDashboardAnalyticsQueryService, DashboardAnalyticsQueryService>();
            services.AddScoped<IDashboardSummaryQueryService, DashboardSummaryQueryService>();
            services.AddScoped<DashboardSummary>();
            services.AddScoped<DashboardDateRangeResolver>();
            services.AddScoped<DashboardAnalyticsService>();
            // Application helpers
            services.AddScoped<ItemListBase>();
            services.AddScoped<GetLogedUserProfile>();
            services.AddScoped<IPasswordHasher<UserCredentials>, PasswordHasher<UserCredentials>>();
            services.AddScoped<IFileService, FileService>();
            services.AddScoped<IResumeDocumentConverter, SyncfusionResumeDocumentConverter>();
            services.AddScoped<IResumeService, ResumeService>();
            services.AddScoped<IJobPostingService, JobPostingService>();
            services.AddHttpClient<IJobDescriptionService, JobDescriptionService>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(60);
            });
            services.AddScoped<JobDescriptionBase>();
            services.AddHttpClient<IResumeParserService, ResumeParserService>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(120);
            });
            services.AddScoped<ResumeParserBase>();
            services.AddScoped<JobApplicationBase>();
            services.AddScoped<CandidateBase>();
            services.AddScoped<JobPostingBase>();
            services.AddScoped<InterviewScheduleBase>();
            services.AddScoped<IInterviewConfigurationService, InterviewConfigurationService>();
            services.AddScoped<InterviewConfigurationBase>();

            return services;
        }
    }
}
