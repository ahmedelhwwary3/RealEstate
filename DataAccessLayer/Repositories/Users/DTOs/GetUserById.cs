using DataAccessLayer.Repositories.Users.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.User.DTOs
{
    public sealed class GetUserById
    {
        public bool IsActive { get; set; }
        public enUserType UserType { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
    }
}
