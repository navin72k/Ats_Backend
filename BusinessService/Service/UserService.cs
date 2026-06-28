using ApplicationGate.DbContext;
using ApplicationGate.Entities;
using AutoMapper;
using BusinessModelLayer.EntityDto;
using BusinessService.IService;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using BusinessModelLayer.Response;

namespace BusinessService.Service
{
    public class UserService: IUserService
    {
        private readonly UserDbContext _context;
        private readonly IMapper _mapper;

        public UserService(UserDbContext context, IMapper mapper)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }


        public async Task<UserDto> GetUerBaseProfileAsync(string emailid)
        {
            if (string.IsNullOrWhiteSpace(emailid))
            {
                return new UserDto();
            }

            var userdata = await _context.Users.FirstOrDefaultAsync(u => u.EmailId == emailid);
            if (userdata == null)
            {
                return new UserDto();
            }

            return _mapper.Map<UserDto>(userdata);
        }

        public async Task<UserCredentials> GetUserCredentialsAsync(string emailid)
        {
            var userdata=await GetUerBaseProfileAsync(emailid);
            return new UserCredentials
            {
                EmailId = userdata.EmailId,
                Password = userdata.Password,
                IsActive = userdata.IsActive,
                UserRole=userdata.UserRole
            };
        }
        public async Task<UserDto> GetUserByIdAsync(int id)
        {
            if(id == 0)
            {
                return new UserDto();
            }
            var data = await _context.Users.FirstOrDefaultAsync(u=>u.Id == id);
            var dtos=_mapper.Map<UserDto>(data);
            return dtos;
        }
        public async Task<IEnumerable<UserDto>> GetUerProfileAsync()
        {
            var users = await _context.Users.ToListAsync();
            var dtos = _mapper.Map<List<UserDto>>(users);
            return dtos;
        }

        public async Task<ResponseMessage> AddUser(UserDto user)
        {
            if (user == null) return new ResponseMessage { IsSuccess = false, Message = "Invalid user" };

            var existsdata= await GetUerBaseProfileAsync(user.EmailId);
            if (existsdata.Id>0)
            {
                return new ResponseMessage { IsSuccess = false, Message = "User already exists" };
            }
            var entity = _mapper.Map<User>(user);
            //entity.Password = entity.FirstName;
            await _context.Users.AddAsync(entity);
            await _context.SaveChangesAsync();

            return new ResponseMessage { IsSuccess = true, Message = "User added" };
        }

        public async Task<ResponseMessage> UpdateUser(UserDto user)
        {
            if (user == null) return new ResponseMessage { IsSuccess = false, Message = "Invalid user" };

            var data=await _context.Users.FirstOrDefaultAsync(u=>u.Id !=user.Id && u.EmailId==user.EmailId);
            if (data != null)
            {
                return new ResponseMessage { IsSuccess = false, Message = "This email id already exists for other user" };
            }

            var existing = await _context.Users.FirstOrDefaultAsync(u => u.Id == user.Id);
            if (existing == null) return new ResponseMessage { IsSuccess = false, Message = "User not found" };
            user.Password = existing.Password?? "AQAAAAIAAYagAAAAECZ2/IRmE9toyWzSZkc1s+VWj7tYqr1uZ55Q1unwDUTO+/4LLoSZ3QN7qwk9bjMaGQ==";
            //user.Password = data.Password;
            _mapper.Map(user, existing);
            _context.Users.Update(existing);
            await _context.SaveChangesAsync();

            return new ResponseMessage { IsSuccess = true, Message = "User updated" };
        }

        public async Task<ResponseMessage> DeleteUser(int id)
        {
            if (id==0) return new ResponseMessage { IsSuccess = false, Message = "Invalid email" };

            var existing = await _context.Users.FirstOrDefaultAsync(u => u.Id ==id);
            if (existing == null) return new ResponseMessage { IsSuccess = false, Message = "User not found" };

            _context.Users.Remove(existing);
            await _context.SaveChangesAsync();

            return new ResponseMessage { IsSuccess = true, Message = "User deleted" };
        }
        
        public async Task<ResponseMessage> ResetPasswordAsync(string emailid, string password, string OldPassword)
        {
            var user = await _context.Users
                 .FirstOrDefaultAsync(x => x.EmailId == emailid);


            if (user == null)
            {
                return new ResponseMessage
                {
                    IsSuccess = false,
                    Message = "User not found"
                };
            }
            if (OldPassword != user.Password)
            {
                return new ResponseMessage
                {
                    IsSuccess = false,
                    Message = "Old password is wrong"
                };
            }

            user.Password = password;

            await _context.SaveChangesAsync();

            return new ResponseMessage
            {
                IsSuccess = true,
                Message = "Password updated successfully"
            };
        }
    }
}
