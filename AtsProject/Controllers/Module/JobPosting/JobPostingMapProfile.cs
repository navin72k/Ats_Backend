using AtsProject.Controllers.Module.JobPosting.Request;
using AtsProject.Controllers.Module.JobPosting.Response;
using AutoMapper;
using BusinessModelLayer.EntityDto;

namespace AtsProject.Controllers.Module.JobPosting
{
    public class JobPostingMapProfile:Profile
    {
        public JobPostingMapProfile()
        {
            CreateMap<JobPostingPost, JobPostingDto>();
            CreateMap<JobPostingPut, JobPostingDto>();
            CreateMap<JobPostingDto, JobPostingResponse>();

        }
    }
}
