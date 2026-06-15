USE ChangchunMetroGISDB;
GO

CREATE INDEX IX_MetroStations_Name ON dbo.MetroStations(StationName);
CREATE INDEX IX_LineStations_Line ON dbo.LineStations(LineId, SequenceNo);
CREATE INDEX IX_StationConnections_Line ON dbo.StationConnections(LineId, SequenceNo);
GO

CREATE OR ALTER VIEW dbo.vw_LineStationDetail
AS
SELECT
    l.LineId,
    l.LineCode,
    l.LineName,
    l.LineColor,
    l.SystemType,
    l.OperationStatus,
    ls.SequenceNo,
    s.StationId,
    s.StationName,
    s.Longitude,
    s.Latitude,
    nt.TypeName AS NodeType,
    s.District,
    ls.IsTransfer,
    s.Remark
FROM dbo.LineStations ls
JOIN dbo.MetroLines l ON ls.LineId = l.LineId
JOIN dbo.MetroStations s ON ls.StationId = s.StationId
JOIN dbo.NodeTypes nt ON s.NodeTypeId = nt.NodeTypeId;
GO
