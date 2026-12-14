using DataAccessLayer.Repositories.User.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BusinessLayer.Authentication
{
    public interface IAuthenticationService
    {
        bool IsServerAvailable();
        LoginUserResponse Login(LoginUserRequest request);
    }
}
