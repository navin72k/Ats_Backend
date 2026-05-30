using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
namespace BusinessService.IService
{
    public interface IUserService
    {
        Task<UserCredentials> GetUserCredentialsAsync(string emailid);
        Task<UserDto> GetUerBaseProfileAsync(string emailid);
        Task<UserDto> GetUserByIdAsync(int id);
        Task<IEnumerable<UserDto>> GetUerProfileAsync();
        Task<ResponseMessage> AddUser(UserDto user); 
        Task<ResponseMessage> UpdateUser(UserDto user);
        Task<ResponseMessage> DeleteUser(int id);
        Task<ResponseMessage> ResetPasswordAsync(string emailid, string password,string OldPassword);
    }
}
