using Ticketing.Entities;

namespace Ticketing.DAL.Interfaces
{
    public interface IUserRepository
    {
        User GetByEmail(string email);
        bool EmailExists(string email);
        int Insert(User user);
        void UpdatePassword(int userId, string newHash, string newSalt);
    }
}
