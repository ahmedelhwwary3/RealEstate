using DataAccessLayer.Repositories.User.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Authentication
{
    public interface IAuthenticationService
    {
        Task<bool> IsServerAvailableAsync();
        LoginUserResponse Login(LoginUserRequest request);
    }
}
