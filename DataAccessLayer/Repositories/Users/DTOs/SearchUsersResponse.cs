using DataAccessLayer.Enums;
using RepositoryLayer.Enums; 

namespace DataAccessLayer.Repositories.Users.DTOs
{
    public class SearchUsersResponse
    {
        public long UserId { get; set; } 
        public string Username { get; set; }
        public string FullName { get; set; }
        public enUserType UserType { get; set; }
        public enRecordStatus Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime LastLogin { get; set; }
    }
}
