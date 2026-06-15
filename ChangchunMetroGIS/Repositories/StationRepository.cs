using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ChangchunMetroGIS.Data;
using ChangchunMetroGIS.Models;

namespace ChangchunMetroGIS.Repositories
{
    public class StationRepository
    {
        public List<NodeType> GetNodeTypes()
        {
            var types = new List<NodeType>();
            using (var conn = DbConnectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("SELECT NodeTypeId, TypeName, SymbolName, Description FROM dbo.NodeTypes ORDER BY NodeTypeId", conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        types.Add(new NodeType
                        {
                            NodeTypeId = Convert.ToInt32(reader["NodeTypeId"]),
                            TypeName = Convert.ToString(reader["TypeName"]),
                            SymbolName = Convert.ToString(reader["SymbolName"]),
                            Description = Convert.ToString(reader["Description"])
                        });
                    }
                }
            }
            return types;
        }

        public List<MetroStation> Search(int? lineId, string keyword, string nodeType)
        {
            var stations = new List<MetroStation>();
            using (var conn = DbConnectionFactory.CreateConnection())
            using (var cmd = new SqlCommand(@"
SELECT * FROM dbo.vw_LineStationDetail
WHERE (@lineId IS NULL OR LineId = @lineId)
  AND (@keyword = N'' OR StationName LIKE N'%' + @keyword + N'%' OR District LIKE N'%' + @keyword + N'%')
  AND (@nodeType = N'' OR NodeType = @nodeType)
ORDER BY LineCode, SequenceNo;", conn))
            {
                cmd.Parameters.Add("@lineId", SqlDbType.Int).Value = (object)lineId ?? DBNull.Value;
                cmd.Parameters.AddWithValue("@keyword", keyword ?? string.Empty);
                cmd.Parameters.AddWithValue("@nodeType", nodeType ?? string.Empty);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read()) stations.Add(ReadStation(reader));
                }
            }
            return stations;
        }

        public MetroStation GetById(int stationId)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            using (var cmd = new SqlCommand(@"
SELECT TOP 1 s.StationId, s.StationName, s.Longitude, s.Latitude, s.NodeTypeId, nt.TypeName AS NodeType, s.District, s.Remark,
       CAST(0 AS int) AS LineId, N'' AS LineCode, N'' AS LineName, N'#999999' AS LineColor, CAST(0 AS int) AS SequenceNo, CAST(0 AS bit) AS IsTransfer
FROM dbo.MetroStations s JOIN dbo.NodeTypes nt ON s.NodeTypeId = nt.NodeTypeId
WHERE s.StationId=@id", conn))
            {
                cmd.Parameters.AddWithValue("@id", stationId);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    return reader.Read() ? ReadStation(reader) : null;
                }
            }
        }

        public int Save(MetroStation station)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            using (var cmd = new SqlCommand())
            {
                cmd.Connection = conn;
                if (station.StationId == 0)
                {
                    cmd.CommandText = @"INSERT INTO dbo.MetroStations(StationName, Longitude, Latitude, NodeTypeId, District, Remark)
OUTPUT INSERTED.StationId VALUES(@name, @lng, @lat, @type, @district, @remark);";
                }
                else
                {
                    cmd.CommandText = @"UPDATE dbo.MetroStations SET StationName=@name, Longitude=@lng, Latitude=@lat, NodeTypeId=@type, District=@district, Remark=@remark WHERE StationId=@id; SELECT @id;";
                    cmd.Parameters.AddWithValue("@id", station.StationId);
                }
                cmd.Parameters.AddWithValue("@name", station.StationName);
                cmd.Parameters.AddWithValue("@lng", station.Longitude);
                cmd.Parameters.AddWithValue("@lat", station.Latitude);
                cmd.Parameters.AddWithValue("@type", station.NodeTypeId);
                cmd.Parameters.AddWithValue("@district", (object)station.District ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@remark", (object)station.Remark ?? DBNull.Value);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public bool CanDelete(int stationId)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.LineStations WHERE StationId=@id", conn))
            {
                cmd.Parameters.AddWithValue("@id", stationId);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) == 0;
            }
        }

        public void Delete(int stationId)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("DELETE FROM dbo.MetroStations WHERE StationId=@id", conn))
            {
                cmd.Parameters.AddWithValue("@id", stationId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private bool HasColumn(SqlDataReader reader, string columnName)
        {
            for (var i = 0; i < reader.FieldCount; i++)
            {
                if (string.Equals(reader.GetName(i), columnName, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        private MetroStation ReadStation(SqlDataReader reader)
        {
            return new MetroStation
            {
                StationId = Convert.ToInt32(reader["StationId"]),
                LineId = Convert.ToInt32(reader["LineId"]),
                LineCode = Convert.ToString(reader["LineCode"]),
                LineName = Convert.ToString(reader["LineName"]),
                LineColor = Convert.ToString(reader["LineColor"]),
                SequenceNo = Convert.ToInt32(reader["SequenceNo"]),
                StationName = Convert.ToString(reader["StationName"]),
                Longitude = Convert.ToDecimal(reader["Longitude"]),
                Latitude = Convert.ToDecimal(reader["Latitude"]),
                NodeTypeId = HasColumn(reader, "NodeTypeId") && reader["NodeTypeId"] != DBNull.Value ? Convert.ToInt32(reader["NodeTypeId"]) : 0,
                NodeType = Convert.ToString(reader["NodeType"]),
                District = Convert.ToString(reader["District"]),
                IsTransfer = Convert.ToBoolean(reader["IsTransfer"]),
                Remark = Convert.ToString(reader["Remark"])
            };
        }
    }
}
