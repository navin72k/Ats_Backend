using AtsProject.Controllers.Module.Candidate.Request;
using AtsProject.Controllers.Module.Candidate.Response;
using AutoMapper;
using BusinessModelLayer.EntityDto;

namespace AtsProject.Controllers.Module.Candidate
{
    public class CandidateMapProfile:Profile
    {
        public CandidateMapProfile()
        {
            CreateMap<CandidateDto, CandidateResponse>();
            CreateMap<CandidatePostRequest, CandidateDto>();
            CreateMap<CandidatePostRequest, CandidateDto>();
        }
    }
}
