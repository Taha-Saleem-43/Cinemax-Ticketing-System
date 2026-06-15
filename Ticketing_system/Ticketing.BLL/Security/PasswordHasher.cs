using System;
using System.Security.Cryptography;

namespace Ticketing.BLL.Security
{
    /// <summary>PBKDF2 password hashing (Rfc2898DeriveBytes) with a per-user random salt.</summary>
    public static class PasswordHasher
    {
        private const int SaltSize = 16;     // 128-bit salt
        private const int KeySize = 32;      // 256-bit derived key
        private const int Iterations = 100000;

        /// <summary>Returns (hash, salt) both Base64-encoded, ready to store.</summary>
        public static void Hash(string password, out string hash, out string salt)
        {
            byte[] saltBytes = new byte[SaltSize];
            using (var rng = new RNGCryptoServiceProvider())
                rng.GetBytes(saltBytes);

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, Iterations))
            {
                byte[] key = pbkdf2.GetBytes(KeySize);
                hash = Convert.ToBase64String(key);
                salt = Convert.ToBase64String(saltBytes);
            }
        }

        public static bool Verify(string password, string storedHash, string storedSalt)
        {
            if (string.IsNullOrEmpty(storedHash) || string.IsNullOrEmpty(storedSalt))
                return false;

            byte[] saltBytes = Convert.FromBase64String(storedSalt);
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, Iterations))
            {
                byte[] key = pbkdf2.GetBytes(KeySize);
                return Convert.ToBase64String(key) == storedHash;
            }
        }
    }
}
