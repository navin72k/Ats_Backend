using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessModelLayer.EntityDto
{
    public class UserDto
    {
        public int Id { get; set; }
        public string FirstName {  get; set; }
        public string MiddleNmae {  get; set; }
        public string LastName { get; set; }
        public string EmailId {  get; set; }
        public string Password {  get; set; }
        public int UserRole {  get; set; }

    }
    public class UserCredentials
    {
        public string EmailId { get; set; }
        public string Password { get; set; }
    }
}
