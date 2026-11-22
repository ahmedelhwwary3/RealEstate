using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repositories.User.DTOs
{
    public sealed class ChangeUserPasswordRequest
    {
        public long LoggedUserId { get; set; }
        public long UserId { get; set; }
        public string? CurrentPassword { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }
    }
}
