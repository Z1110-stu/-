# 长春市地铁线路信息空间管理系统（测绘）

课程题目：DB2026N071 长春市地铁线路信息空间管理系统（测绘）

技术栈：C#、Windows Forms App（.NET Framework 4.7.2）、SQL Server、ADO.NET。

## 目录结构

```text
ChangchunMetroGIS/
├─ ChangchunMetroGIS.sln
├─ ChangchunMetroGIS/          # WinForms 源代码
├─ Database/                   # SQL Server 建库建表脚本
└─ Data/                       # 长春轨道交通基础 CSV 数据
```

## 默认账号

- 用户名：`admin`
- 密码：`admin123`

首次登录会提示建议修改初始密码。

## 数据库初始化

在 SQL Server Management Studio 或 sqlcmd 中按顺序执行：

1. `Database/01_CreateDatabase.sql`
2. `Database/02_CreateTables.sql`
3. `Database/03_SeedData.sql`
4. `Database/04_CreateViewsAndIndexes.sql`

默认连接字符串在 `ChangchunMetroGIS/App.config`：

```xml
Data Source=.;Initial Catalog=ChangchunMetroGISDB;Integrated Security=True;TrustServerCertificate=True
```

如果本机 SQL Server 实例名不同，请改为实际实例，例如 `Data Source=.\SQLEXPRESS`。

## 运行方式

1. 用 Visual Studio 打开 `ChangchunMetroGIS.sln`。
2. 确认目标框架为 .NET Framework 4.7.2。
3. 生成并运行项目。
4. 首次运行时在配置窗口选择 `Data` 目录并点击“导入基础数据”。
5. 使用 `admin/admin123` 登录系统。

## 已实现功能

- 用户名、密码登录。
- 普通用户、高级用户、管理员角色权限控制。
- 高级用户/管理员可维护站点点状信息。
- 管理员/高级用户可进入用户管理，新增、删除、修改用户和重置密码。
- 首次运行配置与基础数据导入。
- SQL Server 数据库表、主外键、索引和视图设计。
- 长春轨道交通 1、2、3、4、6、8 号线示例数据。
- 线路折线与站点节点可视化展示。
- 按线路、节点类型、关键字查询站点。

## 数据说明

`Data` 目录中的线路和站点数据用于课程设计演示。经纬度为根据公开线路资料整理的近似坐标，适用于数据库原理课程中的点状/线状空间信息管理与可视化展示，不作为生产测绘成果使用。
