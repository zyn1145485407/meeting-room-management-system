/*
    会议室管理系统数据库初始化脚本
    SQL Server / SQL Server LocalDB
*/

IF DB_ID(N'MeetingRoomDB') IS NULL
BEGIN
    CREATE DATABASE MeetingRoomDB;
END
GO

USE MeetingRoomDB;
GO

IF OBJECT_ID(N'dbo.[User]', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.[User]
    (
        UserID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        UserName NVARCHAR(30) NOT NULL UNIQUE,
        [Password] NVARCHAR(50) NOT NULL,
        Phone NVARCHAR(20) NULL
    );
END
GO

IF OBJECT_ID(N'dbo.Building', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Building
    (
        BuildingID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        BuildingName NVARCHAR(50) NOT NULL UNIQUE
    );
END
GO

IF OBJECT_ID(N'dbo.RoomType', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RoomType
    (
        TypeID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        TypeName NVARCHAR(30) NOT NULL UNIQUE
    );
END
GO

IF OBJECT_ID(N'dbo.Room', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Room
    (
        RoomID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        RoomName NVARCHAR(50) NOT NULL,
        Capacity INT NOT NULL CONSTRAINT CK_Room_Capacity CHECK (Capacity > 0),
        BuildingID INT NOT NULL,
        TypeID INT NOT NULL,
        CONSTRAINT UQ_Room_RoomName UNIQUE (RoomName),
        CONSTRAINT FK_Room_Building FOREIGN KEY (BuildingID)
            REFERENCES dbo.Building(BuildingID),
        CONSTRAINT FK_Room_RoomType FOREIGN KEY (TypeID)
            REFERENCES dbo.RoomType(TypeID)
    );
END
GO

IF OBJECT_ID(N'dbo.Booking', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Booking
    (
        BookingID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        UserID INT NOT NULL,
        RoomID INT NOT NULL,
        BookDate DATE NOT NULL,
        TimeSlot NVARCHAR(30) NOT NULL,
        Status NVARCHAR(20) NOT NULL CONSTRAINT DF_Booking_Status DEFAULT N'已预订',
        CONSTRAINT FK_Booking_User FOREIGN KEY (UserID)
            REFERENCES dbo.[User](UserID),
        CONSTRAINT FK_Booking_Room FOREIGN KEY (RoomID)
            REFERENCES dbo.Room(RoomID)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.[User] WHERE UserName = N'admin')
    INSERT INTO dbo.[User](UserName, [Password], Phone)
    VALUES (N'admin', N'123456', N'13800138000');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Building WHERE BuildingName = N'计算机大楼')
    INSERT INTO dbo.Building(BuildingName) VALUES (N'计算机大楼');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.RoomType WHERE TypeName = N'大型会议室')
    INSERT INTO dbo.RoomType(TypeName) VALUES (N'大型会议室');
IF NOT EXISTS (SELECT 1 FROM dbo.RoomType WHERE TypeName = N'中型会议室')
    INSERT INTO dbo.RoomType(TypeName) VALUES (N'中型会议室');
IF NOT EXISTS (SELECT 1 FROM dbo.RoomType WHERE TypeName = N'小型会议室')
    INSERT INTO dbo.RoomType(TypeName) VALUES (N'小型会议室');
GO

DECLARE @BuildingID INT =
    (SELECT TOP 1 BuildingID FROM dbo.Building WHERE BuildingName = N'计算机大楼');
DECLARE @LargeTypeID INT =
    (SELECT TOP 1 TypeID FROM dbo.RoomType WHERE TypeName = N'大型会议室');
DECLARE @MiddleTypeID INT =
    (SELECT TOP 1 TypeID FROM dbo.RoomType WHERE TypeName = N'中型会议室');

IF NOT EXISTS (SELECT 1 FROM dbo.Room WHERE RoomName = N'计科101会议室')
    INSERT INTO dbo.Room(RoomName, Capacity, BuildingID, TypeID)
    VALUES (N'计科101会议室', 100, @BuildingID, @LargeTypeID);

IF NOT EXISTS (SELECT 1 FROM dbo.Room WHERE RoomName = N'计科231会议室')
    INSERT INTO dbo.Room(RoomName, Capacity, BuildingID, TypeID)
    VALUES (N'计科231会议室', 50, @BuildingID, @MiddleTypeID);

IF NOT EXISTS (SELECT 1 FROM dbo.Room WHERE RoomName = N'计科420会议室')
    INSERT INTO dbo.Room(RoomName, Capacity, BuildingID, TypeID)
    VALUES (N'计科420会议室', 50, @BuildingID, @MiddleTypeID);
GO

DECLARE @AdminID INT =
    (SELECT TOP 1 UserID FROM dbo.[User] WHERE UserName = N'admin');
DECLARE @RoomID INT =
    (SELECT TOP 1 RoomID FROM dbo.Room WHERE RoomName = N'计科101会议室');

IF NOT EXISTS
(
    SELECT 1 FROM dbo.Booking
    WHERE UserID = @AdminID
      AND RoomID = @RoomID
      AND BookDate = '2025-12-01'
      AND TimeSlot = N'上午'
)
    INSERT INTO dbo.Booking(UserID, RoomID, BookDate, TimeSlot, Status)
    VALUES (@AdminID, @RoomID, '2025-12-01', N'上午', N'已预订');
GO
