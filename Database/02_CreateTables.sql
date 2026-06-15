USE ChangchunMetroGISDB;
GO

IF OBJECT_ID(N'dbo.StationConnections', N'U') IS NOT NULL DROP TABLE dbo.StationConnections;
IF OBJECT_ID(N'dbo.LineStations', N'U') IS NOT NULL DROP TABLE dbo.LineStations;
IF OBJECT_ID(N'dbo.OperationLogs', N'U') IS NOT NULL DROP TABLE dbo.OperationLogs;
IF OBJECT_ID(N'dbo.MetroStations', N'U') IS NOT NULL DROP TABLE dbo.MetroStations;
IF OBJECT_ID(N'dbo.MetroLines', N'U') IS NOT NULL DROP TABLE dbo.MetroLines;
IF OBJECT_ID(N'dbo.NodeTypes', N'U') IS NOT NULL DROP TABLE dbo.NodeTypes;
IF OBJECT_ID(N'dbo.AppSettings', N'U') IS NOT NULL DROP TABLE dbo.AppSettings;
IF OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL DROP TABLE dbo.Users;
IF OBJECT_ID(N'dbo.Roles', N'U') IS NOT NULL DROP TABLE dbo.Roles;
GO

CREATE TABLE dbo.Roles (
    RoleId INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(30) NOT NULL UNIQUE,
    DisplayName NVARCHAR(50) NOT NULL,
    CanManageUsers BIT NOT NULL DEFAULT 0,
    CanEditMetroData BIT NOT NULL DEFAULT 0
);

CREATE TABLE dbo.Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    UserName NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(200) NOT NULL,
    PasswordSalt NVARCHAR(200) NOT NULL,
    RoleId INT NOT NULL REFERENCES dbo.Roles(RoleId),
    IsActive BIT NOT NULL DEFAULT 1,
    MustChangePassword BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    LastLoginAt DATETIME2 NULL
);

CREATE TABLE dbo.AppSettings (
    SettingKey NVARCHAR(80) NOT NULL PRIMARY KEY,
    SettingValue NVARCHAR(500) NULL,
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);

CREATE TABLE dbo.NodeTypes (
    NodeTypeId INT IDENTITY(1,1) PRIMARY KEY,
    TypeName NVARCHAR(40) NOT NULL UNIQUE,
    SymbolName NVARCHAR(40) NOT NULL,
    Description NVARCHAR(200) NULL
);

CREATE TABLE dbo.MetroLines (
    LineId INT IDENTITY(1,1) PRIMARY KEY,
    LineCode NVARCHAR(20) NOT NULL UNIQUE,
    LineName NVARCHAR(80) NOT NULL,
    LineColor NVARCHAR(20) NOT NULL,
    SystemType NVARCHAR(30) NOT NULL,
    OperationStatus NVARCHAR(30) NOT NULL,
    OpenDate DATE NULL,
    MileageKm DECIMAL(8,2) NULL,
    Remark NVARCHAR(300) NULL
);

CREATE TABLE dbo.MetroStations (
    StationId INT IDENTITY(1,1) PRIMARY KEY,
    StationName NVARCHAR(80) NOT NULL,
    Longitude DECIMAL(10,6) NOT NULL,
    Latitude DECIMAL(10,6) NOT NULL,
    NodeTypeId INT NOT NULL REFERENCES dbo.NodeTypes(NodeTypeId),
    District NVARCHAR(80) NULL,
    Remark NVARCHAR(300) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT UQ_MetroStations_Name_Point UNIQUE(StationName, Longitude, Latitude)
);

CREATE TABLE dbo.LineStations (
    LineStationId INT IDENTITY(1,1) PRIMARY KEY,
    LineId INT NOT NULL REFERENCES dbo.MetroLines(LineId) ON DELETE CASCADE,
    StationId INT NOT NULL REFERENCES dbo.MetroStations(StationId),
    SequenceNo INT NOT NULL,
    MileageFromStartKm DECIMAL(8,2) NULL,
    IsTransfer BIT NOT NULL DEFAULT 0,
    CONSTRAINT UQ_LineStations_Line_Seq UNIQUE(LineId, SequenceNo),
    CONSTRAINT UQ_LineStations_Line_Station UNIQUE(LineId, StationId)
);

CREATE TABLE dbo.StationConnections (
    ConnectionId INT IDENTITY(1,1) PRIMARY KEY,
    LineId INT NOT NULL REFERENCES dbo.MetroLines(LineId) ON DELETE CASCADE,
    FromStationId INT NOT NULL REFERENCES dbo.MetroStations(StationId),
    ToStationId INT NOT NULL REFERENCES dbo.MetroStations(StationId),
    SequenceNo INT NOT NULL,
    DistanceKm DECIMAL(8,2) NULL,
    CONSTRAINT CK_StationConnections_Different CHECK (FromStationId <> ToStationId),
    CONSTRAINT UQ_StationConnections_Line_Seq UNIQUE(LineId, SequenceNo)
);

CREATE TABLE dbo.OperationLogs (
    LogId BIGINT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NULL REFERENCES dbo.Users(UserId),
    OperationType NVARCHAR(40) NOT NULL,
    TargetTable NVARCHAR(80) NULL,
    TargetId NVARCHAR(80) NULL,
    Description NVARCHAR(500) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);
GO
