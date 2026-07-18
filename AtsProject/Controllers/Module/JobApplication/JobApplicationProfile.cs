using AtsProject.Controllers.Module.JobApplication.Request;
using AtsProject.Controllers.Module.JobApplication.Response;
using AutoMapper;
using BusinessModelLayer.EntityDto;

namespace AtsProject.Controllers.Module.JobApplication
{
    public class JobApplicationProfile :Profile
    {
        public JobApplicationProfile()
        {
            CreateMap<JobApplicationDto, JobApplicationResponse>();
            CreateMap<JobApplicationPutRequest, JobApplicationDto>();
        }
    }
}
