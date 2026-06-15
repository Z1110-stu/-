using System.Configuration;
using System.Data.SqlClient;

namespace ChangchunMetroGIS.Data
{
    public static class DbConnectionFactory
    {
        public static string ConnectionString
        {
            get
            {
                var cs = ConfigurationManager.ConnectionStrings["ChangchunMetroGIS"];
                return cs == null ? string.Empty : cs.ConnectionString;
            }
        }

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
