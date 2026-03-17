-- =============================================
-- Phase 1: Core Infrastructure & Authentication
-- Database Tables and Stored Procedures
-- =============================================

USE master;
GO

-- Create Database if not exists
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'DevOpsTicketSystem')
BEGIN
    CREATE DATABASE DevOpsTicketSystem;
END
GO

USE DevOpsTicketSystem;
GO

-- =============================================
-- Tables
-- =============================================

-- Users Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE Users (
        UserId INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(100) NOT NULL UNIQUE,
        Email NVARCHAR(255) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(500) NOT NULL,
        FirstName NVARCHAR(100),
        LastName NVARCHAR(100),
        Role NVARCHAR(50) NOT NULL CHECK (Role IN ('admin', 'delivery', 'devops')),
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        LastLoginAt DATETIME2,
        RefreshToken NVARCHAR(500),
        RefreshTokenExpiryTime DATETIME2,
        INDEX IX_Users_Email (Email),
        INDEX IX_Users_Username (Username),
        INDEX IX_Users_Role (Role)
    );
END
GO

-- Audit Log Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AuditLogs')
BEGIN
    CREATE TABLE AuditLogs (
        AuditLogId INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT,
        Action NVARCHAR(100) NOT NULL,
        EntityType NVARCHAR(100),
        EntityId NVARCHAR(100),
        OldValue NVARCHAR(MAX),
        NewValue NVARCHAR(MAX),
        IPAddress NVARCHAR(50),
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        FOREIGN KEY (UserId) REFERENCES Users(UserId),
        INDEX IX_AuditLogs_UserId (UserId),
        INDEX IX_AuditLogs_CreatedAt (CreatedAt),
        INDEX IX_AuditLogs_EntityType (EntityType)
    );
END
GO

-- =============================================
-- Stored Procedures
-- =============================================

-- Get User by Email
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetUserByEmail')
    DROP PROCEDURE sp_GetUserByEmail;
GO

CREATE PROCEDURE sp_GetUserByEmail
    @Email NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        UserId,
        Username,
        Email,
        PasswordHash,
        FirstName,
        LastName,
        Role,
        IsActive,
        CreatedAt,
        UpdatedAt,
        LastLoginAt,
        RefreshToken,
        RefreshTokenExpiryTime
    FROM Users
    WHERE Email = @Email AND IsActive = 1;
END
GO

-- Get User by Username
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetUserByUsername')
    DROP PROCEDURE sp_GetUserByUsername;
GO

CREATE PROCEDURE sp_GetUserByUsername
    @Username NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        UserId,
        Username,
        Email,
        PasswordHash,
        FirstName,
        LastName,
        Role,
        IsActive,
        CreatedAt,
        UpdatedAt,
        LastLoginAt,
        RefreshToken,
        RefreshTokenExpiryTime
    FROM Users
    WHERE Username = @Username AND IsActive = 1;
END
GO

-- Get User by ID
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetUserById')
    DROP PROCEDURE sp_GetUserById;
GO

CREATE PROCEDURE sp_GetUserById
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        UserId,
        Username,
        Email,
        PasswordHash,
        FirstName,
        LastName,
        Role,
        IsActive,
        CreatedAt,
        UpdatedAt,
        LastLoginAt,
        RefreshToken,
        RefreshTokenExpiryTime
    FROM Users
    WHERE UserId = @UserId AND IsActive = 1;
END
GO

-- Create User
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_CreateUser')
    DROP PROCEDURE sp_CreateUser;
GO

CREATE PROCEDURE sp_CreateUser
    @Username NVARCHAR(100),
    @Email NVARCHAR(255),
    @PasswordHash NVARCHAR(500),
    @FirstName NVARCHAR(100),
    @LastName NVARCHAR(100),
    @Role NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        INSERT INTO Users (Username, Email, PasswordHash, FirstName, LastName, Role)
        VALUES (@Username, @Email, @PasswordHash, @FirstName, @LastName, @Role);
        
        SELECT 
            UserId,
            Username,
            Email,
            FirstName,
            LastName,
            Role,
            IsActive,
            CreatedAt,
            UpdatedAt
        FROM Users
        WHERE UserId = SCOPE_IDENTITY();
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Update User Last Login
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpdateUserLastLogin')
    DROP PROCEDURE sp_UpdateUserLastLogin;
GO

CREATE PROCEDURE sp_UpdateUserLastLogin
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE Users
    SET LastLoginAt = GETUTCDATE(),
        UpdatedAt = GETUTCDATE()
    WHERE UserId = @UserId;
END
GO

-- Update User Refresh Token
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpdateUserRefreshToken')
    DROP PROCEDURE sp_UpdateUserRefreshToken;
GO

CREATE PROCEDURE sp_UpdateUserRefreshToken
    @UserId INT,
    @RefreshToken NVARCHAR(500),
    @RefreshTokenExpiryTime DATETIME2
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE Users
    SET RefreshToken = @RefreshToken,
        RefreshTokenExpiryTime = @RefreshTokenExpiryTime,
        UpdatedAt = GETUTCDATE()
    WHERE UserId = @UserId;
END
GO

-- Validate Refresh Token
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_ValidateRefreshToken')
    DROP PROCEDURE sp_ValidateRefreshToken;
GO

CREATE PROCEDURE sp_ValidateRefreshToken
    @UserId INT,
    @RefreshToken NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        UserId,
        Username,
        Email,
        FirstName,
        LastName,
        Role,
        IsActive
    FROM Users
    WHERE UserId = @UserId 
        AND RefreshToken = @RefreshToken 
        AND RefreshTokenExpiryTime > GETUTCDATE()
        AND IsActive = 1;
END
GO

-- Create Audit Log
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_CreateAuditLog')
    DROP PROCEDURE sp_CreateAuditLog;
GO

CREATE PROCEDURE sp_CreateAuditLog
    @UserId INT = NULL,
    @Action NVARCHAR(100),
    @EntityType NVARCHAR(100) = NULL,
    @EntityId NVARCHAR(100) = NULL,
    @OldValue NVARCHAR(MAX) = NULL,
    @NewValue NVARCHAR(MAX) = NULL,
    @IPAddress NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO AuditLogs (UserId, Action, EntityType, EntityId, OldValue, NewValue, IPAddress)
    VALUES (@UserId, @Action, @EntityType, @EntityId, @OldValue, @NewValue, @IPAddress);
END
GO

-- =============================================
-- Seed Default Admin User
-- Password: Admin@123 (you should change this)
-- =============================================

IF NOT EXISTS (SELECT * FROM Users WHERE Username = 'admin')
BEGIN
    -- Hash for "Admin@123" - this is a placeholder, will be properly hashed by the API
    INSERT INTO Users (Username, Email, PasswordHash, FirstName, LastName, Role)
    VALUES ('admin', 'admin@devopsticket.com', 'PLACEHOLDER_HASH', 'System', 'Administrator', 'admin');
    
    PRINT 'Default admin user created. Please use the API to set the proper password.';
END
GO

PRINT 'Phase 1: Core Infrastructure & Authentication - Database setup completed successfully!';
GO
