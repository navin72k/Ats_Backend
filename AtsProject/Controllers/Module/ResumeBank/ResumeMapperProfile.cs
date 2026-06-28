using AtsProject.Controllers.Module.ResumeBank.Response;
using AutoMapper;
using BusinessModelLayer.EntityDto;

namespace AtsProject.Controllers.Module.ResumeBank
{
    public class ResumeMapperProfile:Profile
    {
        public ResumeMapperProfile()
        {
            CreateMap<ResumeUploadDto, ResumeUploadResponse>();
        }
    }
}
