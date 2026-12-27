using DataAccessLayer.Repositories.Users.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DataAccessLayer.Repositories.User.DTOs
{
    public sealed class UpdateUserRequest
    {
        public string FullName { get; set; }
        public bool IsActive { get; set; }
        public enUserType UserType { get; set; } 
        public long UserId { get; set; }
        public string UserName { get; set; }

    }
}
