 
using DataAccessLayer.Repositories.User.DTOs;
using DataAccessLayer.Repositories.Users; 
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Authentication
{
    public class AuthenticationService : IAuthenticationService
    { 
        private readonly IUserRepository _repo;

        public AuthenticationService(IUserRepository repo )
        {
            _repo = repo; 
        }
        public async Task<bool> IsServerAvailableAsync()
        {
            try
            {
                return await _repo.CanConnectAsync();
            }
            catch
            {
                return false;
            }
        }

        public LoginUserResponse Login(LoginUserRequest request)
        {
            var user = _repo.GetByUserName(request.UserName);
            if (user == null)
                return new LoginUserResponse { IsSuccess = false, Message = "اسم المستخدم أو كلمة المرور غير صحيحة" };

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
            if (!isPasswordValid)
                return new LoginUserResponse { IsSuccess = false, Message = "اسم المستخدم أو كلمة المرور غير صحيحة" };

            // deleted user will be not found, so we only need to check if the user is active or not
            if (!user.IsActive)
                return new LoginUserResponse { IsSuccess = false, Message = "الحساب غير مفعل" };

            bool canConnect = _repo.CanConnect();
            if (!canConnect)
                return new LoginUserResponse { IsSuccess = true, Message = "تعذر الاتصال بالخادم، تأكد من اتصال الشبكة" };

            var session = _repo.GetLoginSession(user.UserId);
            return new LoginUserResponse { IsSuccess = true, Message = "تم تسجيل الدخول بنجاح", Session = session }; 
        }
    }
}
