using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using ChangchunMetroGIS.Data;
using ChangchunMetroGIS.Models;

namespace ChangchunMetroGIS.Repositories
{
    public class LineRepository
    {
        public List<MetroLine> GetAll()
        {
            var lines = new List<MetroLine>();
            using (var conn = DbConnectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("SELECT * FROM dbo.MetroLines ORDER BY TRY_CONVERT(INT, LineCode), LineCode", conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lines.Add(new MetroLine
                        {
                            LineId = Convert.ToInt32(reader["LineId"]),
                            LineCode = Convert.ToString(reader["LineCode"]),
                            LineName = Convert.ToString(reader["LineName"]),
                            LineColor = Convert.ToString(reader["LineColor"]),
                            SystemType = Convert.ToString(reader["SystemType"]),
                            OperationStatus = Convert.ToString(reader["OperationStatus"]),
                            OpenDate = reader["OpenDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["OpenDate"]),
                            MileageKm = reader["MileageKm"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["MileageKm"]),
                            Remark = Convert.ToString(reader["Remark"])
                        });
                    }
                }
            }
            return lines;
        }
    }
}
