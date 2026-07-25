using ApplicationGate.Entities;
using AtsProject.Controllers.Authentication.Request;
using AtsProject.Controllers.Authentication.Response;
using AutoMapper;
using Azure.Core;
using BaseApplication.Candidate;
using BusinessModelLayer;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.NonEntity;
using BusinessModelLayer.Response;
using BusinessModelLayer.Response;
using BusinessService.IService;
using BusinessService.IService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;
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
        private readonly IPasswordHasher<UserCredentials> _passwordhasher;
        private readonly IUserProfileCacheService _userProfileCache;
       // private readonly ICandidateService _candidateService;
        private readonly CandidateBase _candidateBase;

        public AuthController(IUserService userService, IMapper mapper, ILoggerService loggerService, IConfiguration configuration, 
            IPasswordHasher<UserCredentials> passwordhasher, IUserProfileCacheService userProfileCache,
            CandidateBase candidatebase)
        {
            _userService = userService;
            _mapper = mapper;
            _logger = loggerService;
            _configuration = configuration;
            _passwordhasher = passwordhasher;
            _userProfileCache = userProfileCache;
            //_candidateService= candidateService;
            _candidateBase= candidatebase;
        }


        [HttpPost]
        [Route("Token")]
        public async Task<ActionResult<AuthResponse>> GetToken( Login_Request loginRequest, CancellationToken ct,[FromHeader(Name = "X-Is-Authority")] string isAuthority) // moved out of query string
        {
            if (string.IsNullOrWhiteSpace(loginRequest.EmailId))
                return BadRequest("Please enter email id for login");

            if (string.IsNullOrWhiteSpace(loginRequest.Password))
                return BadRequest("Please enter password");

            // Fetch credentials based on user type
            UserCredentials? userdata = isAuthority == "Y"
                ? await _userService.GetUserCredentialsAsync(loginRequest.EmailId)
                : await _candidateBase.GetCandidateCredentialsBase(loginRequest.EmailId);//await _candidateService.GetCandidateCredentialsAsync(loginRequest.EmailId);

            if (userdata is null || string.IsNullOrWhiteSpace(userdata.EmailId))
            {
                await _logger.Add("User not found");
                return BadRequest("Invalid user id or password.");
            }

            if (userdata.IsActive==false)
            {
                await _logger.Add("User is inactive");
                return BadRequest("User is Inactive.");
            }

            // Timing-safe: always run hash verify even if user not found
            var dummyHash = "AQAAAAIAAYagAAAAEDummyDummyDummyDummyDummyDummyDummyDummyDummyDummyDummyDummyDummyDummyDw==";
            var verificationTarget = userdata.Password ?? dummyHash;

            var result = _passwordhasher.VerifyHashedPassword(
                userdata,
                verificationTarget,
                loginRequest.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                await _logger.Add("Invalid user id or password");
                return BadRequest("Invalid user id or password.");
            }

            // Build cache profile
            var profile = new UserProfileCache();
            int userprofileid;
            string? companyId = null;

            if (isAuthority == "Y")
            {
                var userprofile = await _userService.GetUerBaseProfileAsync(userdata.EmailId);
                userprofileid = userprofile.Id??0;
                companyId = userprofile.COID;
                profile.UserId = userprofile.Id;
                profile.FullName = $"{userprofile.FirstName} {userprofile.LastName}";
                profile.Email = userprofile.EmailId;
                profile.Role = userprofile.UserRole;
            }
            else
            {
                var candidateinfo = await _candidateBase.GetCandidateRegistrationBase(userdata.EmailId);//await _candidateService.GetCandidateRegistrationAsync(userdata.EmailId);
                userprofileid = candidateinfo.CandidateId ?? 0;
                profile.UserId = candidateinfo.CandidateId;
                profile.FullName = candidateinfo.FullName;
                profile.Email = candidateinfo.Email;
                profile.Role = candidateinfo.CRole;
            }

            var tokenLifetimeMinutes = _configuration.GetValue<int?>("Jwt:TokenLifetimeMinutes") ?? 1440;

            // FIX: store userId integer in claim so GetUserId() and cache key both match
            string token = CreateToken(userdata, userprofileid, companyId, tokenLifetimeMinutes);

            await _userProfileCache.SetAsync(userprofileid.ToString(), profile, ct); // key = "123"

            var utcNow = DateTime.UtcNow;
            var loginOffset = DateTimeOffset.UtcNow; // use UTC consistently

            return Ok(new AuthResponse
            {
                token = token,
                LoginTime = utcNow,
                ExpiryMinutes = tokenLifetimeMinutes,
                ExpiryAt = utcNow.AddMinutes(tokenLifetimeMinutes),
                LoginTimeOffset = loginOffset,
                ExpiryAtOffset = loginOffset.AddMinutes(tokenLifetimeMinutes),
                TimeZoneId = TimeZoneInfo.Local.Id
            });
        }
        [HttpPost]
        [Route("ResetPassword")]
        public async Task<ActionResult<ResponseMessage>> ResetPassword(ResetPassword resetPassword, CancellationToken ct)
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

        private string CreateToken(UserCredentials request, int userId, string? companyId, int lifetimeMinutes)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Name, request.EmailId),
                new Claim(ClaimTypes.Email, request.EmailId),
                new Claim(ClaimTypes.Role, (request.UserRole ?? 0).ToString())
            };

            if (!string.IsNullOrWhiteSpace(companyId))
            {
                claims.Add(new Claim("companyId", companyId));
            }

            // Signing (proves the token wasn't tampered with)
            var signingKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var signingCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha512);

            // Encryption (hides the claim contents)
            // Must be exactly 32 bytes (256 bits) for Aes256KW key-wrapping
            var encryptionKeyBytes = Convert.FromBase64String(_configuration["Jwt:EncryptionKey"]!);

            if (encryptionKeyBytes.Length != 32)
            {
                throw new InvalidOperationException(
                    $"Jwt:EncryptionKey must be exactly 32 bytes for A256KW. Current length: {encryptionKeyBytes.Length} bytes.");
            }

            var encryptionKey = new SymmetricSecurityKey(encryptionKeyBytes);
            var encryptingCredentials = new EncryptingCredentials(
                encryptionKey,
                SecurityAlgorithms.Aes256KW,              // key-wrap algorithm — needs 32-byte key
                SecurityAlgorithms.Aes256CbcHmacSha512);  // content encryption — CEK auto-generated internally

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"],
                Expires = DateTime.UtcNow.AddMinutes(lifetimeMinutes),
                SigningCredentials = signingCredentials,
                EncryptingCredentials = encryptingCredentials
            };

            var handler = new JwtSecurityTokenHandler();
            var token = handler.CreateToken(tokenDescriptor);
            return handler.WriteToken(token);
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value; // from JWT claims
            if (userId is null)
            {
                return Unauthorized();
            }

            await _userProfileCache.RemoveAsync(userId);
            await _logger.Add($"User {userId} logged out");

            return Ok(new { message = "Logged out successfully" });
        }

        [HttpGet]
        [Route("TestTokenRoundTrip")]
        [AllowAnonymous]
        public IActionResult TestTokenRoundTrip()
        {
            Microsoft.IdentityModel.Logging.IdentityModelEventSource.ShowPII = true;
            var sb = new System.Text.StringBuilder();

            string signingKeyString = _configuration["Jwt:Key"]!;
            string encryptionKeyBase64 = _configuration["Jwt:EncryptionKey"]!;
            string issuer = _configuration["Jwt:Issuer"]!;
            string audience = _configuration["Jwt:Audience"]!;

            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKeyString));
            var signingCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha512);

            var encryptionKeyBytes = Convert.FromBase64String(encryptionKeyBase64);
            sb.AppendLine($"Encryption key length: {encryptionKeyBytes.Length} bytes");

            var encryptionKey = new SymmetricSecurityKey(encryptionKeyBytes);
            var encryptingCredentials = new EncryptingCredentials(
                encryptionKey,
                SecurityAlgorithms.Aes256KW,
                SecurityAlgorithms.Aes256CbcHmacSha512);

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, "test@example.com"),
        new Claim(ClaimTypes.Name, "test@example.com")
    };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Issuer = issuer,
                Audience = audience,
                Expires = DateTime.UtcNow.AddMinutes(30),
                SigningCredentials = signingCredentials,
                EncryptingCredentials = encryptingCredentials
            };

            var handler = new JwtSecurityTokenHandler();
            var token = handler.CreateToken(tokenDescriptor);
            string tokenString = handler.WriteToken(token);
            sb.AppendLine("Generated token:");
            sb.AppendLine(tokenString);

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = issuer,
                ValidAudience = audience,
                IssuerSigningKey = signingKey,
                TokenDecryptionKey = new SymmetricSecurityKey(encryptionKeyBytes),
                //ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha512 },
                ClockSkew = TimeSpan.FromMinutes(1)
            };

            try
            {
                var principal = handler.ValidateToken(tokenString, validationParameters, out _);
                sb.AppendLine("✅ VALIDATION SUCCESS");
                foreach (var claim in principal.Claims)
                    sb.AppendLine($"  {claim.Type}: {claim.Value}");
            }
            catch (Exception ex)
            {
                sb.AppendLine("❌ VALIDATION FAILED");
                sb.AppendLine(ex.GetType().Name);
                sb.AppendLine(ex.Message);
                sb.AppendLine(ex.StackTrace);
            }

            return Content(sb.ToString(), "text/plain");
        }

        [HttpPost]
        [Route("RegisterCandidate")]
        public async Task<ActionResult> RegisterCandidate(CandidateRegistrationRequest candidateRegistration)
        {
            try
            {
                var mappedData = _mapper.Map<CandidateRegistrationDto>(candidateRegistration);

                var passwordHasher = new PasswordHasher<CandidateRegistrationDto>();
                var defaultPassword = candidateRegistration.Password;
                mappedData.Password = passwordHasher.HashPassword(mappedData, defaultPassword);

                var response = await _candidateBase.RegisterNewCandidateBase(mappedData);//_candidateService.RegisterNewCandidate(mappedData);
                if (response.IsSuccess)
                {
                    return Ok(response);
                }
                return BadRequest(response);
            }
            catch(Exception ex)
            {
                await _logger.Add("Get Resume Api returnign status code 500 internal server error", ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

    }
}
