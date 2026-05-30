using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace AtsProject.Controllers.Authentication.Response
{
    public class LoginResponse
    {
        public string UserName { get; set; }
        public string EmailId { get; set; }
       // public string Password { get; set; }
        public string JwtToke {  get; set; }
    }
}
