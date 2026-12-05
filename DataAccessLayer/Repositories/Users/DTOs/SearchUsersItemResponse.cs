using DataAccessLayer.Repositories.Users.Enums;

namespace DataAccessLayer.Repositories.User.DTOs
{
    public sealed class SearchUsersItemResponse
    {
        public long UserId { get; set; } 
        public string Username { get; set; }
        public string FullName { get; set; }
        public enUserType UserType { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; } 
    }
}
