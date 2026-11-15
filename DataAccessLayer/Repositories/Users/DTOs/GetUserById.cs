using DataAccessLayer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Users.DTOs
{
    public class GetUserById
    {
        public bool IsActive { get; set; }
        public enUserType UserType { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
    }
}
