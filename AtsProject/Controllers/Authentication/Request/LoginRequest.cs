namespace AtsProject.Controllers.Authentication.Request
{
    public class Login_Request
    {
        public string EmailId { get; set; }
        public string Password { get; set; }
    }
    public class ResetPassword
    {
        public string EmailId { get; set; }
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
    }
}
