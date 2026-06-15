# 会议室管理系统

基于 ASP.NET Core Razor Pages、WinForms 和 SQL Server 的数据库课程设计项目。仓库同时保留网页版与桌面版，两者连接同一个 `MeetingRoomDB` 数据库。

## 功能

- 用户登录与注册
- 首页数据总览
- 楼栋与会议室类别维护
- 会议室新增、修改、删除与重名校验
- 按日期、会议室和时间段预订
- 预订冲突检查、取消与完成处理
- 响应式管理界面、下拉菜单、日期选择及页面过渡动画

## 项目结构

```text
meeting-room-management-system/
├─ database/
│  └─ MeetingRoomDB.sql
└─ src/
   ├─ MeetingRoomWeb/        ASP.NET Core Razor Pages 网页版
   └─ MeetingRoomWinForms/   Windows Forms 桌面版
```

## 环境要求

- Windows 10/11
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server LocalDB、SQL Server Express 或 SQL Server
- 可选：SQL Server Management Studio

## 本地部署

1. 在 SQL Server Management Studio 中连接 `(localdb)\MSSQLLocalDB`。
2. 执行 `database/MeetingRoomDB.sql` 创建数据库和演示数据。
3. 在仓库根目录还原并构建：

```powershell
dotnet restore
dotnet build
```

4. 启动网页版：

```powershell
dotnet run --project .\src\MeetingRoomWeb --urls http://localhost:5147
```

5. 浏览器打开 <http://localhost:5147/Login>。

演示账号：`admin`，密码：`123456`。

桌面版可通过 Visual Studio 打开 `src/MeetingRoomWinForms/MeetingRoomWinForms.csproj` 后运行。

## 数据库连接

两个程序默认使用：

```text
Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=MeetingRoomDB;Integrated Security=True;TrustServerCertificate=True
```

如果使用 SQL Server Express，可将两个项目中 `AppDb` 的连接地址改为 `localhost\SQLEXPRESS`。

## 安全说明

本项目用于数据库课程设计和本地演示。演示密码采用明文存储，不应直接用于生产环境；正式系统应使用密码哈希、权限控制、HTTPS 和安全的配置管理。

## License

[MIT](LICENSE)

