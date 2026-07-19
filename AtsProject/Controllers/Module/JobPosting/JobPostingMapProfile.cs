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
            CreateMap<JobPostingPost, JobPostingDto>()
                .ForMember(d => d.INTERVIEWERID,
                    opt => opt.MapFrom(s => s.INTERVIEWERID == null
                        ? null
                        : string.Join(",", s.INTERVIEWERID)));

            CreateMap<JobPostingPut, JobPostingDto>()
                .ForMember(d => d.INTERVIEWERID,
                    opt => opt.MapFrom(s => s.INTERVIEWERID == null
                        ? null
                        : string.Join(",", s.INTERVIEWERID)));

            CreateMap<JobPostingDto, JobPostingResponse>()
                .ForMember(d => d.INTERVIEWERID, opt => opt.Ignore());

        }
    }
}
