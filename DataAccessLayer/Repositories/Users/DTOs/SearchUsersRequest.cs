 
using DataAccessLayer.Repositories.Users.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.User.DTOs
{
    public sealed class SearchUsersRequest
    {
        public enUserType? UserType { get; set; } = null;
        public bool? IsActive { get; set; } = null;
        public string SearchText { get; set; } = string.Empty;
    }
}
