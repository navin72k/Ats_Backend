using AtsProject.Configuration;
using AtsProject.Controllers.Authentication.Request;
using AutoMapper;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
using BusinessService.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
namespace AtsProject.Controllers.Module.User
{
    
    [ApiController]
    [Route("api/v1/User")]
    public class UserController : BaseController
    {
        private readonly IUserService _userService;
        private readonly ILoggerService _logger;
        private readonly IMapper _mapper; 
        public UserController(IUserService userService, ILoggerService logger, IMapper mapper)
        {
            _userService = userService;
            _logger = logger;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("GetUsers")]
        public async Task<ActionResult<IEnumerable<UserResponse>>> GetUsers()
        {
            try
            {
                await _logger.Add("Fetching data from database");
                var data = await _userService.GetUerProfileAsync();
                // Check if data is null or contains no elements
                if (data == null || !data.Any())
                {
                    await _logger.Add("Api returning status code 200 with empty array");
                    return Ok(Enumerable.Empty<UserResponse>()); // Returns a clean, empty array []
                }


                // Map the entire collection from the source entity to your Dto tier
                var mappedData = _mapper.Map<IEnumerable<UserResponse>>(data);

                await _logger.Add("Data fetched successfully. Api returning status code 200 (OK)");
                return Ok(mappedData);
            }
            catch(Exception ex)
            {
                await _logger.Add(StatusCodes.Status500InternalServerError.ToString(), ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetUserById")]
        public async Task<ActionResult<UserResponse>> GetUserById(int id)
        {
            try
            {
                await _logger.Add("Fetching data from database");
                var data = await _userService.GetUserByIdAsync(id);
                // Check if data is null or contains no elements
                if (data == null)
                {
                    await _logger.Add("Api returning status code 200 with empty array");
                    return Ok(new UserResponse()); // Returns a clean, empty array []
                }


                // Map the entire collection from the source entity to your Dto tier
                var mappedData = _mapper.Map<UserResponse>(data);

                await _logger.Add("Data fetched successfully. Api returning status code 200 (OK)");
                return Ok(mappedData);
            }
            catch (Exception ex)
            {
                await _logger.Add(StatusCodes.Status500InternalServerError.ToString(), ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("GetUserByEmail")]
        public async Task<ActionResult<UserResponse>> GetUserEmail(string email)
        {
            try
            {
                await _logger.Add("Fetching data from database");
                var data = await _userService.GetUerBaseProfileAsync(email);
                // Check if data is null or contains no elements
                if (data == null)
                {
                    await _logger.Add("Api returning status code 200 with empty array");
                    return Ok(new UserResponse()); // Returns a clean, empty array []
                }


                // Map the entire collection from the source entity to your Dto tier
                var mappedData = _mapper.Map<UserResponse>(data);

                await _logger.Add("Data fetched successfully. Api returning status code 200 (OK)");
                return Ok(mappedData);
            }
            catch (Exception ex)
            {
                await _logger.Add(StatusCodes.Status500InternalServerError.ToString(), ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpPost]
        [Route("AddUser")]
        public async Task<ActionResult<ResponseMessage>> AddUser(UserRequest request)
        {
            if(request == null)
            {
                await _logger.Add("User Request is null");
                return NotFound("Please fill user data");
            }
            var data=_mapper.Map<UserDto>(request);
            var passwordHasher = new PasswordHasher<UserDto>();
            var defaultPassword = request.FirstName;
            data.Password = passwordHasher.HashPassword(data, defaultPassword);
            var response = await _userService.AddUser(data);
            if (response.IsSuccess)
            {
                 await _logger.Add("Add User Controller","Api returning status code 200 (OK)");
                return Ok(response);
            }
            await _logger.Add("Add User Controller", "Api returning status code 500 (Internal error)");
            return Ok(response);
        }
        [HttpPut]
        [Route("UpdateUser")]
        public async Task<ActionResult<ResponseMessage>> UpdateUser(UserPutRequest request)
        {
            try
            {
                if(request == null)
                {
                    await _logger.Add("User controller update user", "Api returning status code 404 (Not Found)");
                    return NotFound("Please fill the data");
                }
                var data=_mapper.Map<UserDto>(request);
                var response= await _userService.UpdateUser(data);
                if (response.IsSuccess)
                {
                    await _logger.Add("User controller update user", "Api returnign status code 200 (OK)");
                    return Ok(response);
                }
                await _logger.Add("User controller update user", "Api returnign status code 500 (Internal error)");
                return Ok(response);
            }
            catch(Exception ex)
            {
                await _logger.Add("User controller update user","Api returning status code 500 (Internal server error)");
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        [HttpDelete]
        [Route("DeleteUser")]
        public async Task<ActionResult<ResponseMessage>> DeleteUser(int id)
        {
            try
            {
                if(id == 0)
                {
                    await _logger.Add("Please pass the id");
                    return NotFound("Please pass id");
                }
                var response=await _userService.DeleteUser(id);
                if (response.IsSuccess)
                {
                    await _logger.Add("User Controller delete user method", "Api get status code 200 (OK)");
                    return Ok(response);
                }
                await _logger.Add("User Controller delete user method", "Api get status code 500 (Internal server error)");
                return BadRequest(response);
            }
            catch(Exception ex)
            {
                await _logger.Add("User Controller delete user method", $"Web Api returnign status code 500 (Internal server issue){ex.Message}");
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
