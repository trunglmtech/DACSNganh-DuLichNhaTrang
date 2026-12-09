-- ============================================================================
-- Script: 01_CreateSchema.sql
-- Dự án: Website Quảng bá Du lịch Nha Trang
-- Mô tả: Tạo CSDL NhaTrangTravel_DACS và 3 bảng chuẩn 3NF (Users, Categories, Places)
-- ============================================================================

IF DB_ID(N'NhaTrangTravel_DACS') IS NULL
BEGIN
    CREATE DATABASE [NhaTrangTravel_DACS];
END
GO

USE [NhaTrangTravel_DACS];
GO

-- 1. Bảng Users (Tài khoản quản trị)
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserId       INT            IDENTITY(1,1) NOT NULL,
        Username     NVARCHAR(50)   NOT NULL,
        PasswordHash NVARCHAR(256)  NOT NULL,
        FullName     NVARCHAR(100)  NOT NULL,
        Role         NVARCHAR(20)   NOT NULL CONSTRAINT DF_Users_Role DEFAULT (N'Admin'),
        CONSTRAINT PK_Users          PRIMARY KEY CLUSTERED (UserId),
        CONSTRAINT UQ_Users_Username UNIQUE (Username),
        CONSTRAINT CK_Users_Role     CHECK (Role IN (N'Admin'))
    );
END
GO

-- 2. Bảng Categories (Danh mục địa điểm du lịch)
IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Categories
    (
        CategoryId   INT           IDENTITY(1,1) NOT NULL,
        CategoryName NVARCHAR(100) NOT NULL,
        Description  NVARCHAR(500) NULL,
        CONSTRAINT PK_Categories      PRIMARY KEY CLUSTERED (CategoryId),
        CONSTRAINT UQ_Categories_Name UNIQUE (CategoryName)
    );
END
GO

-- 3. Bảng Places (Địa điểm du lịch Nha Trang)
IF OBJECT_ID(N'dbo.Places', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Places
    (
        PlaceId     INT            IDENTITY(1,1) NOT NULL,
        CategoryId  INT            NOT NULL,
        PlaceName   NVARCHAR(150)  NOT NULL,
        Address     NVARCHAR(250)  NOT NULL,
        Description NVARCHAR(MAX)  NOT NULL,
        ImageUrl    NVARCHAR(500)  NULL,
        CreatedAt   DATETIME2      NOT NULL CONSTRAINT DF_Places_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK_Places            PRIMARY KEY CLUSTERED (PlaceId),
        CONSTRAINT FK_Places_Categories FOREIGN KEY (CategoryId) REFERENCES dbo.Categories (CategoryId)
    );
END
GO

-- 4. Non-Clustered Index tối ưu lọc theo danh mục và tìm kiếm theo tên
IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_Places_CategoryId'
      AND object_id = OBJECT_ID(N'dbo.Places')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Places_CategoryId
        ON dbo.Places (CategoryId);
END
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_Places_PlaceName'
      AND object_id = OBJECT_ID(N'dbo.Places')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Places_PlaceName
        ON dbo.Places (PlaceName);
END
GO
