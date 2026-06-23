namespace AtsProject.Controllers.Module.User
{
    public class UserRequest
    {
        public string FirstName { get; set; }
        public string MiddleNmae { get; set; }
        public string LastName { get; set; }
        public string EmailId { get; set; }
        //public string Password { get; set; }
        public int UserRole { get; set; }
        public string Gender { get; set; }
        public string COID { get; set; }
        public string PhoneNo { get; set; }
    }
    public class UserPutRequest
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string MiddleNmae { get; set; }
        public string LastName { get; set; }
        public string EmailId { get; set; }
        //public string Password { get; set; }
        public int UserRole { get; set; }
        public string Gender { get; set; }
        public string COID { get; set; }
        public string PhoneNo { get; set; }

    }
}
