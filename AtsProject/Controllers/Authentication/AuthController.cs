using ApplicationGate.Entities;
using AtsProject.Controllers.Authentication.Request;
using AtsProject.Controllers.Authentication.Response;
using AutoMapper;
using BusinessModelLayer;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
using BusinessService.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AtsProject.Controllers.Authentication
{
    
    [ApiController]
    [Route("api/V1/Authentication")]
    public class AuthController: ControllerBase
    {
        public readonly IUserService _userService;
        public readonly IMapper _mapper;
        private readonly ILoggerService _logger;
        private readonly IConfiguration _configuration;


        public AuthController(IUserService userService, IMapper mapper, ILoggerService loggerService, IConfiguration configuration)
        {
            _userService = userService;
            _mapper = mapper;
            _logger = loggerService;
            _configuration = configuration;
        }


        [HttpPost]
        [Route("Token")]
        public async Task<ActionResult<AuthResponse>> GetToken(Login_Request loginRequest)
        {
            if (loginRequest.EmailId == null)
            {
                return NotFound("Please enter email id for login");
            }
            if(loginRequest.Password == null)
            {
                return NotFound("Please enter password");
            }
            var userdata=await _userService.GetUserCredentialsAsync(loginRequest.EmailId);
            if (userdata.EmailId==null)
            {
                await _logger.Add("User not found");
                return BadRequest("Invalid user id or password.");
            }

            var passwordHasher = new PasswordHasher<UserCredentials>();

            var result = passwordHasher.VerifyHashedPassword(
                userdata,
                userdata.Password,
                loginRequest.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                await _logger.Add("Invalid user id or password");
                return BadRequest("Invalid user id or password.");
            }

            // Token lifetime in minutes (configurable)
            var tokenLifetimeMinutes = _configuration.GetValue<int?>("Jwt:TokenLifetimeMinutes") ?? 1440; // default 1 day

            string token = CreateToken(userdata, tokenLifetimeMinutes);

            var utcNow = DateTime.UtcNow;
            var localNow = DateTime.Now;
            var loginOffset = DateTimeOffset.Now;
            return new AuthResponse
            {
                token = token,
                LoginTime = utcNow,
                ExpiryMinutes = tokenLifetimeMinutes,
                ExpiryAt = utcNow.AddMinutes(tokenLifetimeMinutes),
                LoginTimeOffset = loginOffset,
                ExpiryAtOffset = loginOffset.AddMinutes(tokenLifetimeMinutes),
                TimeZoneId = TimeZoneInfo.Local.Id
            };
        }
        [HttpPost]
        [Route("ResetPassword")]
        public async Task<ActionResult<ResponseMessage>> ResetPassword(ResetPassword resetPassword)
        {
            try
            {
                if (resetPassword == null)
                {
                    await _logger.Add("Auth Controller Reset Password Api", "Api returning status code 404 (Not Found)");
                    return NotFound("Please pass the data");
                }

                var userdata = await _userService.GetUserCredentialsAsync(resetPassword.EmailId);
                if (userdata == null)
                {
                    await _logger.Add("User not found");
                    return BadRequest("Invalid user id or password.");
                }

                var passwordHasher = new PasswordHasher<UserCredentials>();

                var result = passwordHasher.VerifyHashedPassword(
                    userdata,
                    userdata.Password,
                    resetPassword.OldPassword);

                if (result == PasswordVerificationResult.Failed)
                {
                    return new ResponseMessage
                    {
                        IsSuccess = false,
                        Message = "Old password is incorrect"
                    };
                }
                resetPassword.OldPassword = userdata.Password;
                resetPassword.NewPassword = passwordHasher.HashPassword(userdata, resetPassword.NewPassword);
                
                var response=await _userService.ResetPasswordAsync(resetPassword.EmailId,resetPassword.NewPassword,resetPassword.OldPassword);
                return Ok(response);
            }
            catch(Exception ex)
            {
                await _logger.Add("Auth Controller Reset Password Api", "Api returning status code 500 (Internal server error)");
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        private string CreateToken(UserCredentials request, int lifetimeMinutes)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name,request.EmailId)
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetValue<string>("Jwt:Key")!));
            var creds = new SigningCredentials(key,SecurityAlgorithms.HmacSha512);
            var tokenDescription = new JwtSecurityToken(
                issuer: _configuration.GetValue<string>("Jwt:Issuer"),
                audience: _configuration.GetValue<string>("Jwt:Audience"),
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(lifetimeMinutes),
                signingCredentials:creds
                );
            return new JwtSecurityTokenHandler().WriteToken(tokenDescription);
        }

    }
}
