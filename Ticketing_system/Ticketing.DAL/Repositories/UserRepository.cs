using System.Data.SqlClient;
using Ticketing.DAL.Infrastructure;
using Ticketing.DAL.Interfaces;
using Ticketing.Entities;

namespace Ticketing.DAL.Repositories
{
    public class UserRepository : IUserRepository
    {
        public User GetByEmail(string email)
        {
            const string sql = @"SELECT UserId, FullName, Email, PasswordHash, PasswordSalt, Role, CreatedAt
                                 FROM Users WHERE Email = @Email";
            using (var con = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                con.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    return Map(r);
                }
            }
        }

        public bool EmailExists(string email)
        {
            const string sql = "SELECT COUNT(1) FROM Users WHERE Email = @Email";
            using (var con = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                con.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public int Insert(User u)
        {
            const string sql = @"INSERT INTO Users (FullName, Email, PasswordHash, PasswordSalt, Role)
                                 VALUES (@FullName, @Email, @Hash, @Salt, @Role);
                                 SELECT CAST(SCOPE_IDENTITY() AS INT);";
            using (var con = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@FullName", u.FullName);
                cmd.Parameters.AddWithValue("@Email", u.Email);
                cmd.Parameters.AddWithValue("@Hash", u.PasswordHash);
                cmd.Parameters.AddWithValue("@Salt", u.PasswordSalt);
                cmd.Parameters.AddWithValue("@Role", u.Role);
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public void UpdatePassword(int userId, string newHash, string newSalt)
        {
            const string sql = "UPDATE Users SET PasswordHash=@Hash, PasswordSalt=@Salt WHERE UserId=@Id";
            using (var con = DbHelper.CreateConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Hash", newHash);
                cmd.Parameters.AddWithValue("@Salt", newSalt);
                cmd.Parameters.AddWithValue("@Id", userId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static User Map(SqlDataReader r)
        {
            return new User
            {
                UserId = DbHelper.GetInt(r, "UserId"),
                FullName = DbHelper.GetString(r, "FullName"),
                Email = DbHelper.GetString(r, "Email"),
                PasswordHash = DbHelper.GetString(r, "PasswordHash"),
                PasswordSalt = DbHelper.GetString(r, "PasswordSalt"),
                Role = DbHelper.GetString(r, "Role"),
                CreatedAt = DbHelper.GetDateTime(r, "CreatedAt")
            };
        }
    }
}
