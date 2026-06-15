using System.Text.RegularExpressions;
using Ticketing.BLL.Interfaces;
using Ticketing.BLL.Security;
using Ticketing.DAL.Interfaces;
using Ticketing.Entities;

namespace Ticketing.BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _users;

        public AuthService(IUserRepository users)
        {
            _users = users;
        }

        public User Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                throw new BusinessException("Email and password are required.");

            var user = _users.GetByEmail(email.Trim());
            if (user == null || !PasswordHasher.Verify(password, user.PasswordHash, user.PasswordSalt))
                throw new BusinessException("Invalid email or password.");

            return user;
        }

        public User Register(string fullName, string email, string password, string confirm)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new BusinessException("Full name is required.");
            if (!IsValidEmail(email))
                throw new BusinessException("Please enter a valid email address.");
            if (string.IsNullOrEmpty(password) || password.Length < 6)
                throw new BusinessException("Password must be at least 6 characters.");
            if (password != confirm)
                throw new BusinessException("Passwords do not match.");
            if (_users.EmailExists(email.Trim()))
                throw new BusinessException("An account with this email already exists.");

            string hash, salt;
            PasswordHasher.Hash(password, out hash, out salt);

            var user = new User
            {
                FullName = fullName.Trim(),
                Email = email.Trim(),
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = "Customer"
            };
            user.UserId = _users.Insert(user);
            return user;
        }

        public void ResetPassword(string email, string newPassword, string confirm)
        {
            if (!IsValidEmail(email))
                throw new BusinessException("Please enter a valid email address.");
            if (string.IsNullOrEmpty(newPassword) || newPassword.Length < 6)
                throw new BusinessException("Password must be at least 6 characters.");
            if (newPassword != confirm)
                throw new BusinessException("Passwords do not match.");

            var user = _users.GetByEmail(email.Trim());
            if (user == null)
                throw new BusinessException("No account was found with that email.");

            string hash, salt;
            PasswordHasher.Hash(newPassword, out hash, out salt);
            _users.UpdatePassword(user.UserId, hash, salt);
        }

        private static bool IsValidEmail(string email)
        {
            return !string.IsNullOrWhiteSpace(email) &&
                   Regex.IsMatch(email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }
    }
}
