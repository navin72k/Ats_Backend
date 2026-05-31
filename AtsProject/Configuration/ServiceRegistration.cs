using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using ApplicationGate.DbContext;
using ApplicationGate.Configuration;
using AutoMapper;
using BusinessService.IService;
using BusinessService.Service;
using BaseApplication.ItemList;
using ApplicationGate.DtoMapping;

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

            // Business services
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ILoggerService, LoggerService>();
            services.AddScoped<IitemListService, ItemListService>();
            // Application helpers
            services.AddScoped<ItemList>();
            return services;
        }
    }
}
