using AutoMapper;
using BusinessModelLayer.EntityDto;
namespace AtsProject.Controllers.Module.User
{
    public class UserProfile:Profile
    {
        public UserProfile()
        {
            CreateMap<UserRequest, UserDto>();
            CreateMap<UserPutRequest,UserDto>();
            CreateMap<UserDto,UserResponse>()
                .ForMember(m => m.Id, opt => opt.MapFrom(s => s.Id))
                .ForMember(m => m.FirstName, opt => opt.MapFrom(s => s.FirstName))
                .ForMember(m => m.MiddleNmae, opt => opt.MapFrom(s => s.MiddleNmae))
                .ForMember(m => m.LastName, opt => opt.MapFrom(s => s.LastName))
                .ForMember(m => m.EmailId, opt => opt.MapFrom(s => s.EmailId))
                .ForMember(m => m.UserRole, opt => opt.MapFrom(s => s.UserRole));
        }
    }
}
