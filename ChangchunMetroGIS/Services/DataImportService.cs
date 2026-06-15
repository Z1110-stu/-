using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using ChangchunMetroGIS.Data;

namespace ChangchunMetroGIS.Services
{
    public class DataImportService
    {
        private readonly ConfigService _configService = new ConfigService();

        public int ImportBaseData(string dataDirectory)
        {
            var linePath = Path.Combine(dataDirectory, "metro_lines.csv");
            var stationPath = Path.Combine(dataDirectory, "metro_stations.csv");
            var edgePath = Path.Combine(dataDirectory, "metro_edges.csv");
            if (!File.Exists(linePath) || !File.Exists(stationPath) || !File.Exists(edgePath))
            {
                throw new FileNotFoundException("基础数据文件不完整，请确认 metro_lines.csv、metro_stations.csv、metro_edges.csv 均存在。", dataDirectory);
            }

            var imported = 0;
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (var row in CsvReader.Read(linePath))
                        {
                            UpsertLine(conn, tx, row);
                            imported++;
                        }

                        foreach (var row in CsvReader.Read(stationPath))
                        {
                            var lineId = GetLineId(conn, tx, row["LineCode"]);
                            var stationId = UpsertStation(conn, tx, row);
                            UpsertLineStation(conn, tx, lineId, stationId, row);
                            imported++;
                        }

                        foreach (var row in CsvReader.Read(edgePath))
                        {
                            UpsertConnection(conn, tx, row);
                            imported++;
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }

            _configService.SaveSetting("DefaultDataDirectory", dataDirectory);
            _configService.SaveSetting("BaseDataImported", "true");
            return imported;
        }

        private void UpsertLine(SqlConnection conn, SqlTransaction tx, Dictionary<string, string> row)
        {
            using (var cmd = new SqlCommand(@"
MERGE dbo.MetroLines AS target
USING (SELECT @code AS LineCode) AS source
ON target.LineCode = source.LineCode
WHEN MATCHED THEN UPDATE SET LineName=@name, LineColor=@color, SystemType=@type, OperationStatus=@status, OpenDate=@openDate, MileageKm=@mileage, Remark=@remark
WHEN NOT MATCHED THEN INSERT(LineCode, LineName, LineColor, SystemType, OperationStatus, OpenDate, MileageKm, Remark)
VALUES(@code, @name, @color, @type, @status, @openDate, @mileage, @remark);", conn, tx))
            {
                cmd.Parameters.AddWithValue("@code", row["LineCode"]);
                cmd.Parameters.AddWithValue("@name", row["LineName"]);
                cmd.Parameters.AddWithValue("@color", row["LineColor"]);
                cmd.Parameters.AddWithValue("@type", row["SystemType"]);
                cmd.Parameters.AddWithValue("@status", row["OperationStatus"]);
                cmd.Parameters.AddWithValue("@openDate", ParseDate(row["OpenDate"]));
                cmd.Parameters.AddWithValue("@mileage", ParseDecimal(row["MileageKm"]));
                cmd.Parameters.AddWithValue("@remark", row["Remark"]);
                cmd.ExecuteNonQuery();
            }
        }

        private int UpsertStation(SqlConnection conn, SqlTransaction tx, Dictionary<string, string> row)
        {
            var nodeTypeId = GetNodeTypeId(conn, tx, row["NodeType"]);
            var existing = GetStationId(conn, tx, row["StationName"], row["Longitude"], row["Latitude"]);
            if (existing > 0)
            {
                using (var cmd = new SqlCommand("UPDATE dbo.MetroStations SET NodeTypeId=@type, District=@district, Remark=@remark WHERE StationId=@id", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@type", nodeTypeId);
                    cmd.Parameters.AddWithValue("@district", row["District"]);
                    cmd.Parameters.AddWithValue("@remark", row["Remark"]);
                    cmd.Parameters.AddWithValue("@id", existing);
                    cmd.ExecuteNonQuery();
                }
                return existing;
            }

            using (var cmd = new SqlCommand(@"INSERT INTO dbo.MetroStations(StationName, Longitude, Latitude, NodeTypeId, District, Remark)
OUTPUT INSERTED.StationId VALUES(@name, @lng, @lat, @type, @district, @remark);", conn, tx))
            {
                cmd.Parameters.AddWithValue("@name", row["StationName"]);
                cmd.Parameters.AddWithValue("@lng", ParseDecimal(row["Longitude"]));
                cmd.Parameters.AddWithValue("@lat", ParseDecimal(row["Latitude"]));
                cmd.Parameters.AddWithValue("@type", nodeTypeId);
                cmd.Parameters.AddWithValue("@district", row["District"]);
                cmd.Parameters.AddWithValue("@remark", row["Remark"]);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private void UpsertLineStation(SqlConnection conn, SqlTransaction tx, int lineId, int stationId, Dictionary<string, string> row)
        {
            using (var cmd = new SqlCommand(@"
MERGE dbo.LineStations AS target
USING (SELECT @lineId AS LineId, @stationId AS StationId) AS source
ON target.LineId = source.LineId AND target.StationId = source.StationId
WHEN MATCHED THEN UPDATE SET SequenceNo=@seq, IsTransfer=@transfer
WHEN NOT MATCHED THEN INSERT(LineId, StationId, SequenceNo, IsTransfer) VALUES(@lineId, @stationId, @seq, @transfer);", conn, tx))
            {
                cmd.Parameters.AddWithValue("@lineId", lineId);
                cmd.Parameters.AddWithValue("@stationId", stationId);
                cmd.Parameters.AddWithValue("@seq", Convert.ToInt32(row["SequenceNo"]));
                cmd.Parameters.AddWithValue("@transfer", row["NodeType"].Contains("换乘") || row["NodeType"].Contains("枢纽"));
                cmd.ExecuteNonQuery();
            }
        }

        private void UpsertConnection(SqlConnection conn, SqlTransaction tx, Dictionary<string, string> row)
        {
            var lineId = GetLineId(conn, tx, row["LineCode"]);
            var fromStationId = GetStationIdByLine(conn, tx, lineId, row["FromStationName"]);
            var toStationId = GetStationIdByLine(conn, tx, lineId, row["ToStationName"]);
            using (var cmd = new SqlCommand(@"
MERGE dbo.StationConnections AS target
USING (SELECT @lineId AS LineId, @seq AS SequenceNo) AS source
ON target.LineId = source.LineId AND target.SequenceNo = source.SequenceNo
WHEN MATCHED THEN UPDATE SET FromStationId=@fromId, ToStationId=@toId, DistanceKm=@distance
WHEN NOT MATCHED THEN INSERT(LineId, FromStationId, ToStationId, SequenceNo, DistanceKm) VALUES(@lineId, @fromId, @toId, @seq, @distance);", conn, tx))
            {
                cmd.Parameters.AddWithValue("@lineId", lineId);
                cmd.Parameters.AddWithValue("@fromId", fromStationId);
                cmd.Parameters.AddWithValue("@toId", toStationId);
                cmd.Parameters.AddWithValue("@seq", Convert.ToInt32(row["SequenceNo"]));
                cmd.Parameters.AddWithValue("@distance", ParseDecimal(row["DistanceKm"]));
                cmd.ExecuteNonQuery();
            }
        }

        private int GetLineId(SqlConnection conn, SqlTransaction tx, string lineCode)
        {
            using (var cmd = new SqlCommand("SELECT LineId FROM dbo.MetroLines WHERE LineCode=@code", conn, tx))
            {
                cmd.Parameters.AddWithValue("@code", lineCode);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private int GetNodeTypeId(SqlConnection conn, SqlTransaction tx, string typeName)
        {
            using (var cmd = new SqlCommand("SELECT NodeTypeId FROM dbo.NodeTypes WHERE TypeName=@name", conn, tx))
            {
                cmd.Parameters.AddWithValue("@name", typeName);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private int GetStationId(SqlConnection conn, SqlTransaction tx, string name, string longitude, string latitude)
        {
            using (var cmd = new SqlCommand("SELECT StationId FROM dbo.MetroStations WHERE StationName=@name AND Longitude=@lng AND Latitude=@lat", conn, tx))
            {
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@lng", ParseDecimal(longitude));
                cmd.Parameters.AddWithValue("@lat", ParseDecimal(latitude));
                var value = cmd.ExecuteScalar();
                return value == null ? 0 : Convert.ToInt32(value);
            }
        }

        private int GetStationIdByLine(SqlConnection conn, SqlTransaction tx, int lineId, string stationName)
        {
            using (var cmd = new SqlCommand(@"SELECT TOP 1 s.StationId FROM dbo.MetroStations s JOIN dbo.LineStations ls ON s.StationId=ls.StationId WHERE ls.LineId=@lineId AND s.StationName=@name ORDER BY ls.SequenceNo", conn, tx))
            {
                cmd.Parameters.AddWithValue("@lineId", lineId);
                cmd.Parameters.AddWithValue("@name", stationName);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private object ParseDate(string value)
        {
            if (DateTime.TryParse(value, out var dt)) return dt;
            return DBNull.Value;
        }

        private object ParseDecimal(string value)
        {
            if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var d)) return d;
            return DBNull.Value;
        }
    }
}
