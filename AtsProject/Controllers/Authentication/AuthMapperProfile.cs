using AtsProject.Controllers.Authentication.Request;
using AutoMapper;
using BusinessModelLayer.EntityDto;

namespace AtsProject.Controllers.Authentication
{
    public class AuthMapperProfile:Profile
    {
        public AuthMapperProfile()
        {
            CreateMap<CandidateRegistrationRequest, CandidateRegistrationDto>();
        }
    }
}
