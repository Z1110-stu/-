using System;
using System.Data.SqlClient;
using ChangchunMetroGIS.Data;

namespace ChangchunMetroGIS.Services
{
    public class ConfigService
    {
        public bool AreTablesAvailable()
        {
            try
            {
                using (var conn = DbConnectionFactory.CreateConnection())
                using (var cmd = new SqlCommand("SELECT COUNT(*) FROM sys.tables WHERE name IN ('Users','MetroLines','MetroStations','AppSettings')", conn))
                {
                    conn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar()) >= 4;
                }
            }
            catch
            {
                return false;
            }
        }

        public bool IsBaseDataImported()
        {
            try
            {
                return string.Equals(GetSetting("BaseDataImported"), "true", StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        public string GetSetting(string key)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("SELECT SettingValue FROM dbo.AppSettings WHERE SettingKey=@key", conn))
            {
                cmd.Parameters.AddWithValue("@key", key);
                conn.Open();
                var value = cmd.ExecuteScalar();
                return value == null || value == DBNull.Value ? string.Empty : Convert.ToString(value);
            }
        }

        public void SaveSetting(string key, string value)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            using (var cmd = new SqlCommand(@"
MERGE dbo.AppSettings AS target
USING (SELECT @key AS SettingKey, @value AS SettingValue) AS source
ON target.SettingKey = source.SettingKey
WHEN MATCHED THEN UPDATE SET SettingValue = source.SettingValue, UpdatedAt = SYSDATETIME()
WHEN NOT MATCHED THEN INSERT(SettingKey, SettingValue) VALUES(source.SettingKey, source.SettingValue);", conn))
            {
                cmd.Parameters.AddWithValue("@key", key);
                cmd.Parameters.AddWithValue("@value", (object)value ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
