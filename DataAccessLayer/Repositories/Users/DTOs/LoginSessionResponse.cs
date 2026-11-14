using DataAccessLayer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.Users.DTOs
{
    public class LoginSessionResponse
    {
        public long UserId { get; set; }
        public string UserName { get; set; }  
        public enUserType UserType { get; set; }  
        public short? AutoLockSetting { get; set; }

    }
}
