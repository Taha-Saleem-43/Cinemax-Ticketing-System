using Ticketing.Entities;

namespace Ticketing.BLL.Interfaces
{
    public interface IAuthService
    {
        User Login(string email, string password);
        User Register(string fullName, string email, string password, string confirm);
        void ResetPassword(string email, string newPassword, string confirm);
    }
}
