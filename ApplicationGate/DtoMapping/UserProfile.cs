using AutoMapper;
using ApplicationGate.Entities;
using BusinessModelLayer.EntityDto;

namespace ApplicationGate.DtoMapping
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<User, UserDto>().ReverseMap();
        }
    }
}
