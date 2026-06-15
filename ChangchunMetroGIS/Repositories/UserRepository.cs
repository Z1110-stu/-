using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using ChangchunMetroGIS.Data;
using ChangchunMetroGIS.Models;
using ChangchunMetroGIS.Services;

namespace ChangchunMetroGIS.Repositories
{
    public class UserRepository
    {
        public List<AppUser> GetUsers()
        {
            var users = new List<AppUser>();
            using (var conn = DbConnectionFactory.CreateConnection())
            using (var cmd = new SqlCommand(@"
SELECT u.UserId, u.UserName, u.RoleId, r.RoleName, r.DisplayName, r.CanManageUsers, r.CanEditMetroData, u.IsActive, u.MustChangePassword
FROM dbo.Users u JOIN dbo.Roles r ON u.RoleId = r.RoleId
ORDER BY u.UserId", conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read()) users.Add(ReadUser(reader));
                }
            }
            return users;
        }

        public List<UserRole> GetRoles()
        {
            var roles = new List<UserRole>();
            using (var conn = DbConnectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("SELECT RoleId, RoleName, DisplayName, CanManageUsers, CanEditMetroData FROM dbo.Roles ORDER BY RoleId", conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        roles.Add(new UserRole
                        {
                            RoleId = Convert.ToInt32(reader["RoleId"]),
                            RoleName = Convert.ToString(reader["RoleName"]),
                            DisplayName = Convert.ToString(reader["DisplayName"]),
                            CanManageUsers = Convert.ToBoolean(reader["CanManageUsers"]),
                            CanEditMetroData = Convert.ToBoolean(reader["CanEditMetroData"])
                        });
                    }
                }
            }
            return roles;
        }

        public void AddUser(string userName, string password, int roleId)
        {
            PasswordHasher.CreateHash(password, out var hash, out var salt);
            using (var conn = DbConnectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("INSERT INTO dbo.Users(UserName, PasswordHash, PasswordSalt, RoleId, IsActive) VALUES(@name,@hash,@salt,@role,1)", conn))
            {
                cmd.Parameters.AddWithValue("@name", userName.Trim());
                cmd.Parameters.AddWithValue("@hash", hash);
                cmd.Parameters.AddWithValue("@salt", salt);
                cmd.Parameters.AddWithValue("@role", roleId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateUser(int userId, int roleId, bool isActive)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("UPDATE dbo.Users SET RoleId=@role, IsActive=@active WHERE UserId=@id", conn))
            {
                cmd.Parameters.AddWithValue("@role", roleId);
                cmd.Parameters.AddWithValue("@active", isActive);
                cmd.Parameters.AddWithValue("@id", userId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void ResetPassword(int userId, string password)
        {
            PasswordHasher.CreateHash(password, out var hash, out var salt);
            using (var conn = DbConnectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("UPDATE dbo.Users SET PasswordHash=@hash, PasswordSalt=@salt, MustChangePassword=1 WHERE UserId=@id", conn))
            {
                cmd.Parameters.AddWithValue("@hash", hash);
                cmd.Parameters.AddWithValue("@salt", salt);
                cmd.Parameters.AddWithValue("@id", userId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteUser(int userId)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("DELETE FROM dbo.Users WHERE UserId=@id AND UserName<>N'admin'", conn))
            {
                cmd.Parameters.AddWithValue("@id", userId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private AppUser ReadUser(SqlDataReader reader)
        {
            return new AppUser
            {
                UserId = Convert.ToInt32(reader["UserId"]),
                UserName = Convert.ToString(reader["UserName"]),
                RoleId = Convert.ToInt32(reader["RoleId"]),
                RoleName = Convert.ToString(reader["RoleName"]),
                RoleDisplayName = Convert.ToString(reader["DisplayName"]),
                CanManageUsers = Convert.ToBoolean(reader["CanManageUsers"]),
                CanEditMetroData = Convert.ToBoolean(reader["CanEditMetroData"]),
                IsActive = Convert.ToBoolean(reader["IsActive"]),
                MustChangePassword = Convert.ToBoolean(reader["MustChangePassword"])
            };
        }
    }
}
