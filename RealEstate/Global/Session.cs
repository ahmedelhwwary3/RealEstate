

using DataAccessLayer.Repositories.Users.DTOs;

namespace SmartPOS_UILayer.Global
{
    public static class Session
    { 
        public static LoginSessionResponse? User {  get; set; }
    }
}
