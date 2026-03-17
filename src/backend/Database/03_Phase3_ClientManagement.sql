-- =============================================
-- Phase 3: Client Management
-- Database Tables and Stored Procedures
-- =============================================

USE DevOpsTicketSystem;
GO

-- =============================================
-- Table: Clients
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Clients')
BEGIN
    CREATE TABLE Clients (
        ClientId INT PRIMARY KEY IDENTITY(1,1),
        ClientName NVARCHAR(200) NOT NULL,
        ClientCode NVARCHAR(50) UNIQUE NOT NULL,
        ContactPerson NVARCHAR(200),
        ContactEmail NVARCHAR(255),
        ContactPhone NVARCHAR(50),
        Address NVARCHAR(500),
        Description NVARCHAR(MAX),
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CreatedBy INT,
        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedBy INT,
        CONSTRAINT FK_Clients_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES Users(UserId),
        CONSTRAINT FK_Clients_UpdatedBy FOREIGN KEY (UpdatedBy) REFERENCES Users(UserId)
    );

    CREATE INDEX IX_Clients_ClientCode ON Clients(ClientCode);
    CREATE INDEX IX_Clients_IsActive ON Clients(IsActive);
    CREATE INDEX IX_Clients_ClientName ON Clients(ClientName);
    
    PRINT 'Table Clients created successfully!';
END
GO

-- =============================================
-- Stored Procedures
-- =============================================

-- Get All Clients (with pagination and filtering)
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetAllClients')
    DROP PROCEDURE sp_GetAllClients;
GO

CREATE PROCEDURE sp_GetAllClients
    @PageNumber INT = 1,
    @PageSize INT = 50,
    @SearchTerm NVARCHAR(255) = NULL,
    @IsActive BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;
    
    SELECT 
        c.ClientId,
        c.ClientName,
        c.ClientCode,
        c.ContactPerson,
        c.ContactEmail,
        c.ContactPhone,
        c.Address,
        c.Description,
        c.IsActive,
        c.CreatedAt,
        c.UpdatedAt,
        cb.Username AS CreatedByUsername,
        ub.Username AS UpdatedByUsername
    FROM Clients c
    LEFT JOIN Users cb ON c.CreatedBy = cb.UserId
    LEFT JOIN Users ub ON c.UpdatedBy = ub.UserId
    WHERE 
        (@IsActive IS NULL OR c.IsActive = @IsActive)
        AND (
            @SearchTerm IS NULL 
            OR c.ClientName LIKE '%' + @SearchTerm + '%'
            OR c.ClientCode LIKE '%' + @SearchTerm + '%'
            OR c.ContactPerson LIKE '%' + @SearchTerm + '%'
            OR c.ContactEmail LIKE '%' + @SearchTerm + '%'
        )
    ORDER BY c.ClientName
    OFFSET @Offset ROWS
    FETCH NEXT @PageSize ROWS ONLY;
    
    -- Return total count
    SELECT COUNT(*) AS TotalCount
    FROM Clients c
    WHERE 
        (@IsActive IS NULL OR c.IsActive = @IsActive)
        AND (
            @SearchTerm IS NULL 
            OR c.ClientName LIKE '%' + @SearchTerm + '%'
            OR c.ClientCode LIKE '%' + @SearchTerm + '%'
            OR c.ContactPerson LIKE '%' + @SearchTerm + '%'
            OR c.ContactEmail LIKE '%' + @SearchTerm + '%'
        );
END
GO

-- Get Client by ID
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetClientById')
    DROP PROCEDURE sp_GetClientById;
GO

CREATE PROCEDURE sp_GetClientById
    @ClientId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        c.ClientId,
        c.ClientName,
        c.ClientCode,
        c.ContactPerson,
        c.ContactEmail,
        c.ContactPhone,
        c.Address,
        c.Description,
        c.IsActive,
        c.CreatedAt,
        c.UpdatedAt,
        cb.Username AS CreatedByUsername,
        ub.Username AS UpdatedByUsername
    FROM Clients c
    LEFT JOIN Users cb ON c.CreatedBy = cb.UserId
    LEFT JOIN Users ub ON c.UpdatedBy = ub.UserId
    WHERE c.ClientId = @ClientId;
END
GO

-- Get Client by Code
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetClientByCode')
    DROP PROCEDURE sp_GetClientByCode;
GO

CREATE PROCEDURE sp_GetClientByCode
    @ClientCode NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        c.ClientId,
        c.ClientName,
        c.ClientCode,
        c.ContactPerson,
        c.ContactEmail,
        c.ContactPhone,
        c.Address,
        c.Description,
        c.IsActive,
        c.CreatedAt,
        c.UpdatedAt
    FROM Clients c
    WHERE c.ClientCode = @ClientCode;
END
GO

-- Create Client
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_CreateClient')
    DROP PROCEDURE sp_CreateClient;
GO

CREATE PROCEDURE sp_CreateClient
    @ClientName NVARCHAR(200),
    @ClientCode NVARCHAR(50),
    @ContactPerson NVARCHAR(200) = NULL,
    @ContactEmail NVARCHAR(255) = NULL,
    @ContactPhone NVARCHAR(50) = NULL,
    @Address NVARCHAR(500) = NULL,
    @Description NVARCHAR(MAX) = NULL,
    @CreatedBy INT,
    @ClientId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Check if client code already exists
        IF EXISTS (SELECT 1 FROM Clients WHERE ClientCode = @ClientCode)
        BEGIN
            RAISERROR('Client code already exists', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        INSERT INTO Clients (
            ClientName,
            ClientCode,
            ContactPerson,
            ContactEmail,
            ContactPhone,
            Address,
            Description,
            IsActive,
            CreatedBy,
            UpdatedBy,
            CreatedAt,
            UpdatedAt
        ) VALUES (
            @ClientName,
            @ClientCode,
            @ContactPerson,
            @ContactEmail,
            @ContactPhone,
            @Address,
            @Description,
            1,
            @CreatedBy,
            @CreatedBy,
            GETUTCDATE(),
            GETUTCDATE()
        );
        
        SET @ClientId = SCOPE_IDENTITY();
        
        COMMIT TRANSACTION;
        
        -- Return the created client
        EXEC sp_GetClientById @ClientId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- Update Client
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpdateClient')
    DROP PROCEDURE sp_UpdateClient;
GO

CREATE PROCEDURE sp_UpdateClient
    @ClientId INT,
    @ClientName NVARCHAR(200) = NULL,
    @ClientCode NVARCHAR(50) = NULL,
    @ContactPerson NVARCHAR(200) = NULL,
    @ContactEmail NVARCHAR(255) = NULL,
    @ContactPhone NVARCHAR(50) = NULL,
    @Address NVARCHAR(500) = NULL,
    @Description NVARCHAR(MAX) = NULL,
    @IsActive BIT = NULL,
    @UpdatedBy INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Check if client code is being changed and if it already exists
        IF @ClientCode IS NOT NULL AND EXISTS (
            SELECT 1 FROM Clients 
            WHERE ClientCode = @ClientCode 
            AND ClientId != @ClientId
        )
        BEGIN
            RAISERROR('Client code already exists', 16, 1);
            RETURN;
        END
        
        UPDATE Clients
        SET 
            ClientName = COALESCE(@ClientName, ClientName),
            ClientCode = COALESCE(@ClientCode, ClientCode),
            ContactPerson = CASE WHEN @ContactPerson IS NULL THEN ContactPerson ELSE @ContactPerson END,
            ContactEmail = CASE WHEN @ContactEmail IS NULL THEN ContactEmail ELSE @ContactEmail END,
            ContactPhone = CASE WHEN @ContactPhone IS NULL THEN ContactPhone ELSE @ContactPhone END,
            Address = CASE WHEN @Address IS NULL THEN Address ELSE @Address END,
            Description = CASE WHEN @Description IS NULL THEN Description ELSE @Description END,
            IsActive = COALESCE(@IsActive, IsActive),
            UpdatedBy = @UpdatedBy,
            UpdatedAt = GETUTCDATE()
        WHERE ClientId = @ClientId;
        
        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR('Client not found', 16, 1);
            RETURN;
        END
        
        -- Return updated client
        EXEC sp_GetClientById @ClientId;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Delete Client (Soft Delete)
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_DeleteClient')
    DROP PROCEDURE sp_DeleteClient;
GO

CREATE PROCEDURE sp_DeleteClient
    @ClientId INT,
    @UpdatedBy INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        UPDATE Clients
        SET IsActive = 0,
            UpdatedBy = @UpdatedBy,
            UpdatedAt = GETUTCDATE()
        WHERE ClientId = @ClientId;
        
        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR('Client not found', 16, 1);
            RETURN;
        END
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Restore Client (Activate)
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_RestoreClient')
    DROP PROCEDURE sp_RestoreClient;
GO

CREATE PROCEDURE sp_RestoreClient
    @ClientId INT,
    @UpdatedBy INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        UPDATE Clients
        SET IsActive = 1,
            UpdatedBy = @UpdatedBy,
            UpdatedAt = GETUTCDATE()
        WHERE ClientId = @ClientId;
        
        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR('Client not found', 16, 1);
            RETURN;
        END
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Get Active Clients (for dropdowns)
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetActiveClients')
    DROP PROCEDURE sp_GetActiveClients;
GO

CREATE PROCEDURE sp_GetActiveClients
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        ClientId,
        ClientName,
        ClientCode,
        ContactPerson,
        ContactEmail
    FROM Clients
    WHERE IsActive = 1
    ORDER BY ClientName;
END
GO

-- Get Client Statistics
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetClientStatistics')
    DROP PROCEDURE sp_GetClientStatistics;
GO

CREATE PROCEDURE sp_GetClientStatistics
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        COUNT(*) AS TotalClients,
        SUM(CASE WHEN IsActive = 1 THEN 1 ELSE 0 END) AS ActiveClients,
        SUM(CASE WHEN IsActive = 0 THEN 1 ELSE 0 END) AS InactiveClients
    FROM Clients;
END
GO

-- Check if Client Code exists
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_CheckClientCodeExists')
    DROP PROCEDURE sp_CheckClientCodeExists;
GO

CREATE PROCEDURE sp_CheckClientCodeExists
    @ClientCode NVARCHAR(50),
    @ExcludeClientId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF EXISTS (
        SELECT 1 
        FROM Clients 
        WHERE ClientCode = @ClientCode 
        AND (@ExcludeClientId IS NULL OR ClientId != @ExcludeClientId)
    )
        SELECT 1 AS Exists;
    ELSE
        SELECT 0 AS Exists;
END
GO

-- Bulk Update Client Status
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_BulkUpdateClientStatus')
    DROP PROCEDURE sp_BulkUpdateClientStatus;
GO

CREATE PROCEDURE sp_BulkUpdateClientStatus
    @ClientIds NVARCHAR(MAX),
    @IsActive BIT,
    @UpdatedBy INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        DECLARE @ClientIdTable TABLE (ClientId INT);
        
        INSERT INTO @ClientIdTable (ClientId)
        SELECT CAST(value AS INT)
        FROM STRING_SPLIT(@ClientIds, ',');
        
        UPDATE Clients
        SET IsActive = @IsActive,
            UpdatedBy = @UpdatedBy,
            UpdatedAt = GETUTCDATE()
        WHERE ClientId IN (SELECT ClientId FROM @ClientIdTable);
        
        SELECT @@ROWCOUNT AS UpdatedCount;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

PRINT 'Phase 3: Client Management - Database setup completed successfully!';
GO
