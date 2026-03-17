-- =============================================
-- Phase 2: User Management
-- Database Tables and Stored Procedures
-- =============================================

USE DevOpsTicketSystem;
GO

-- =============================================
-- Stored Procedures for User Management
-- =============================================

-- Get All Users (with pagination and filtering)
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetAllUsers')
    DROP PROCEDURE sp_GetAllUsers;
GO

CREATE PROCEDURE sp_GetAllUsers
    @PageNumber INT = 1,
    @PageSize INT = 50,
    @Role NVARCHAR(50) = NULL,
    @SearchTerm NVARCHAR(255) = NULL,
    @IsActive BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;
    
    SELECT 
        UserId,
        Username,
        Email,
        FirstName,
        LastName,
        Role,
        IsActive,
        CreatedAt,
        UpdatedAt,
        LastLoginAt
    FROM Users
    WHERE 
        (@Role IS NULL OR Role = @Role)
        AND (@IsActive IS NULL OR IsActive = @IsActive)
        AND (
            @SearchTerm IS NULL 
            OR Username LIKE '%' + @SearchTerm + '%'
            OR Email LIKE '%' + @SearchTerm + '%'
            OR FirstName LIKE '%' + @SearchTerm + '%'
            OR LastName LIKE '%' + @SearchTerm + '%'
        )
    ORDER BY CreatedAt DESC
    OFFSET @Offset ROWS
    FETCH NEXT @PageSize ROWS ONLY;
    
    -- Return total count
    SELECT COUNT(*) AS TotalCount
    FROM Users
    WHERE 
        (@Role IS NULL OR Role = @Role)
        AND (@IsActive IS NULL OR IsActive = @IsActive)
        AND (
            @SearchTerm IS NULL 
            OR Username LIKE '%' + @SearchTerm + '%'
            OR Email LIKE '%' + @SearchTerm + '%'
            OR FirstName LIKE '%' + @SearchTerm + '%'
            OR LastName LIKE '%' + @SearchTerm + '%'
        );
END
GO

-- Update User
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpdateUser')
    DROP PROCEDURE sp_UpdateUser;
GO

CREATE PROCEDURE sp_UpdateUser
    @UserId INT,
    @Username NVARCHAR(100) = NULL,
    @Email NVARCHAR(255) = NULL,
    @FirstName NVARCHAR(100) = NULL,
    @LastName NVARCHAR(100) = NULL,
    @Role NVARCHAR(50) = NULL,
    @IsActive BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        UPDATE Users
        SET 
            Username = COALESCE(@Username, Username),
            Email = COALESCE(@Email, Email),
            FirstName = COALESCE(@FirstName, FirstName),
            LastName = COALESCE(@LastName, LastName),
            Role = COALESCE(@Role, Role),
            IsActive = COALESCE(@IsActive, IsActive),
            UpdatedAt = GETUTCDATE()
        WHERE UserId = @UserId;
        
        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR('User not found', 16, 1);
            RETURN;
        END
        
        SELECT 
            UserId,
            Username,
            Email,
            FirstName,
            LastName,
            Role,
            IsActive,
            CreatedAt,
            UpdatedAt,
            LastLoginAt
        FROM Users
        WHERE UserId = @UserId;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Delete User (Soft Delete)
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_DeleteUser')
    DROP PROCEDURE sp_DeleteUser;
GO

CREATE PROCEDURE sp_DeleteUser
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        UPDATE Users
        SET IsActive = 0,
            UpdatedAt = GETUTCDATE()
        WHERE UserId = @UserId;
        
        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR('User not found', 16, 1);
            RETURN;
        END
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Restore User (Activate)
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_RestoreUser')
    DROP PROCEDURE sp_RestoreUser;
GO

CREATE PROCEDURE sp_RestoreUser
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        UPDATE Users
        SET IsActive = 1,
            UpdatedAt = GETUTCDATE()
        WHERE UserId = @UserId;
        
        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR('User not found', 16, 1);
            RETURN;
        END
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Update User Password
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpdateUserPassword')
    DROP PROCEDURE sp_UpdateUserPassword;
GO

CREATE PROCEDURE sp_UpdateUserPassword
    @UserId INT,
    @NewPasswordHash NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        UPDATE Users
        SET PasswordHash = @NewPasswordHash,
            UpdatedAt = GETUTCDATE()
        WHERE UserId = @UserId;
        
        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR('User not found', 16, 1);
            RETURN;
        END
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Get Users by Role
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetUsersByRole')
    DROP PROCEDURE sp_GetUsersByRole;
GO

CREATE PROCEDURE sp_GetUsersByRole
    @Role NVARCHAR(50)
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
        IsActive,
        CreatedAt,
        UpdatedAt,
        LastLoginAt
    FROM Users
    WHERE Role = @Role AND IsActive = 1
    ORDER BY FirstName, LastName;
END
GO

-- Get User Statistics
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetUserStatistics')
    DROP PROCEDURE sp_GetUserStatistics;
GO

CREATE PROCEDURE sp_GetUserStatistics
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        COUNT(*) AS TotalUsers,
        SUM(CASE WHEN IsActive = 1 THEN 1 ELSE 0 END) AS ActiveUsers,
        SUM(CASE WHEN IsActive = 0 THEN 1 ELSE 0 END) AS InactiveUsers,
        SUM(CASE WHEN Role = 'admin' THEN 1 ELSE 0 END) AS AdminUsers,
        SUM(CASE WHEN Role = 'delivery' THEN 1 ELSE 0 END) AS DeliveryUsers,
        SUM(CASE WHEN Role = 'devops' THEN 1 ELSE 0 END) AS DevOpsUsers,
        SUM(CASE WHEN LastLoginAt IS NOT NULL AND LastLoginAt >= DATEADD(DAY, -30, GETUTCDATE()) THEN 1 ELSE 0 END) AS ActiveInLast30Days
    FROM Users;
END
GO

-- Bulk Update User Status
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_BulkUpdateUserStatus')
    DROP PROCEDURE sp_BulkUpdateUserStatus;
GO

CREATE PROCEDURE sp_BulkUpdateUserStatus
    @UserIds NVARCHAR(MAX), -- Comma-separated list of user IDs
    @IsActive BIT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Create temp table for user IDs
        DECLARE @UserIdTable TABLE (UserId INT);
        
        -- Parse comma-separated list
        INSERT INTO @UserIdTable (UserId)
        SELECT CAST(value AS INT)
        FROM STRING_SPLIT(@UserIds, ',');
        
        -- Update users
        UPDATE Users
        SET IsActive = @IsActive,
            UpdatedAt = GETUTCDATE()
        WHERE UserId IN (SELECT UserId FROM @UserIdTable);
        
        SELECT @@ROWCOUNT AS UpdatedCount;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Check if Email Exists (excluding specific user)
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_CheckEmailExists')
    DROP PROCEDURE sp_CheckEmailExists;
GO

CREATE PROCEDURE sp_CheckEmailExists
    @Email NVARCHAR(255),
    @ExcludeUserId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF EXISTS (
        SELECT 1 
        FROM Users 
        WHERE Email = @Email 
        AND (@ExcludeUserId IS NULL OR UserId != @ExcludeUserId)
    )
        SELECT 1 AS Exists;
    ELSE
        SELECT 0 AS Exists;
END
GO

-- Check if Username Exists (excluding specific user)
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_CheckUsernameExists')
    DROP PROCEDURE sp_CheckUsernameExists;
GO

CREATE PROCEDURE sp_CheckUsernameExists
    @Username NVARCHAR(100),
    @ExcludeUserId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF EXISTS (
        SELECT 1 
        FROM Users 
        WHERE Username = @Username 
        AND (@ExcludeUserId IS NULL OR UserId != @ExcludeUserId)
    )
        SELECT 1 AS Exists;
    ELSE
        SELECT 0 AS Exists;
END
GO

PRINT 'Phase 2: User Management - Database setup completed successfully!';
GO
