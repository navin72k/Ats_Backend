namespace AtsProject.Controllers.Authentication.Request
{
    public class CandidateRegistrationRequest
    {
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNo { get; set; }
        public string? Password { get; set; }
    }
}
