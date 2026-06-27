using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessModelLayer.NonEntity
{
    public class UserProfileCache
    {
        public int? UserId { get; set; }
        public string? FullName { get; set; } = default!;
        public string? Email { get; set; } = default!;
        public int? Role { get; set; } = default!;
        public int? DeptId { get; set; }
    }
}
