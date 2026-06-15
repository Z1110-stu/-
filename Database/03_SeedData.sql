USE ChangchunMetroGISDB;
GO

INSERT INTO dbo.Roles(RoleName, DisplayName, CanManageUsers, CanEditMetroData)
VALUES
(N'Viewer', N'普通用户', 0, 0),
(N'PowerUser', N'高级用户', 1, 1),
(N'Administrator', N'管理员', 1, 1);

INSERT INTO dbo.NodeTypes(TypeName, SymbolName, Description)
VALUES
(N'普通站', N'Circle', N'常规客运站点'),
(N'换乘站', N'DoubleCircle', N'两条及以上线路换乘节点'),
(N'枢纽站', N'Square', N'铁路、公路或城市综合交通枢纽'),
(N'车辆段', N'Triangle', N'车辆检修与停放基地'),
(N'停车场', N'Diamond', N'列车停放与运用维护场所'),
(N'规划站', N'GrayCircle', N'规划或建设中的站点');

DECLARE @adminRoleId INT = (SELECT RoleId FROM dbo.Roles WHERE RoleName = N'Administrator');
INSERT INTO dbo.Users(UserName, PasswordHash, PasswordSalt, RoleId, IsActive, MustChangePassword)
VALUES(N'admin', N'z+arZdn38wyMgibSrvoO5germ9Bg35u2z5YX4Xt3zYI=', N'Q2hhbmdjaHVuTWV0cm9HSVMtQWRtaW4tU2FsdC0yMDI2', @adminRoleId, 1, 1);

INSERT INTO dbo.AppSettings(SettingKey, SettingValue)
VALUES
(N'DefaultDataDirectory', N'..\Data'),
(N'BaseDataImported', N'false');
GO
