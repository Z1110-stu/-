using System;
using System.Data.SqlClient;
using ChangchunMetroGIS.Data;
using ChangchunMetroGIS.Models;

namespace ChangchunMetroGIS.Services
{
    public class AuthService
    {
        public AppUser Login(string userName, string password)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            using (var cmd = new SqlCommand(@"
SELECT u.UserId, u.UserName, u.PasswordHash, u.PasswordSalt, u.RoleId, u.IsActive, u.MustChangePassword,
       r.RoleName, r.DisplayName, r.CanManageUsers, r.CanEditMetroData
FROM dbo.Users u
JOIN dbo.Roles r ON u.RoleId = r.RoleId
WHERE u.UserName = @userName;", conn))
            {
                cmd.Parameters.AddWithValue("@userName", userName.Trim());
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    if (!Convert.ToBoolean(reader["IsActive"])) return null;
                    if (!PasswordHasher.Verify(password, Convert.ToString(reader["PasswordHash"]), Convert.ToString(reader["PasswordSalt"]))) return null;

                    var user = new AppUser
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
                    reader.Close();
                    MarkLogin(conn, user.UserId);
                    return user;
                }
            }
        }

        private void MarkLogin(SqlConnection conn, int userId)
        {
            using (var cmd = new SqlCommand("UPDATE dbo.Users SET LastLoginAt = SYSDATETIME() WHERE UserId=@id", conn))
            {
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.ExecuteNonQuery();
            }
            using (var cmd = new SqlCommand("INSERT INTO dbo.OperationLogs(UserId, OperationType, TargetTable, Description) VALUES(@id, N'登录', N'Users', N'用户登录系统')", conn))
            {
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
