using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DataAccessLayer.Repositories.User.DTOs
{
    public sealed class LoginUserResponse
    {
        public bool IsSuccess { get; set; }
        public LoginSessionResponse? Session { get; set; } = null;
        public string Message { get; set; }
    }
}
