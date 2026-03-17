-- =============================================
-- Zoho Desk Integration - Database Schema
-- Real Production Integration
-- =============================================

USE DevOpsTicketSystem;
GO

PRINT '=============================================';
PRINT 'Creating Zoho Desk Integration Tables...';
PRINT '=============================================';
PRINT '';

-- =============================================
-- Table: ZohoIntegrationConfig
-- Stores Zoho Desk API configuration
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ZohoIntegrationConfig')
BEGIN
    CREATE TABLE ZohoIntegrationConfig (
        ConfigId INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(200) NOT NULL,
        IsEnabled BIT NOT NULL DEFAULT 1,
        OrganizationId NVARCHAR(100) NOT NULL,
        DepartmentId NVARCHAR(100),
        ApiToken NVARCHAR(500) NOT NULL, -- Encrypted
        Email NVARCHAR(255) NOT NULL,
        DataCenter NVARCHAR(50) NOT NULL DEFAULT 'com', -- com, eu, in, au, etc.
        CustomFieldMappings NVARCHAR(MAX), -- JSON: {priority: 'priority', status: 'status'}
        CreatedByUserId INT NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        LastSyncAt DATETIME2,
        LastTestAt DATETIME2,
        LastTestStatus BIT,
        LastTestMessage NVARCHAR(500),
        CONSTRAINT FK_ZohoConfig_User FOREIGN KEY (CreatedByUserId) 
            REFERENCES Users(UserId),
        INDEX IX_ZohoConfig_IsEnabled (IsEnabled),
        INDEX IX_ZohoConfig_OrgId (OrganizationId)
    );
    PRINT '✓ Created table: ZohoIntegrationConfig';
END
ELSE
BEGIN
    PRINT '⚠ Table already exists: ZohoIntegrationConfig';
END
GO

-- =============================================
-- Table: ZohoTicketLinks
-- Links internal tickets to Zoho Desk tickets
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ZohoTicketLinks')
BEGIN
    CREATE TABLE ZohoTicketLinks (
        LinkId INT IDENTITY(1,1) PRIMARY KEY,
        TicketId INT NOT NULL,
        ZohoTicketId NVARCHAR(100) NOT NULL,
        ZohoTicketNumber NVARCHAR(50), -- Human-readable number
        ZohoTicketUrl NVARCHAR(1000),
        SyncStatus NVARCHAR(50) NOT NULL DEFAULT 'synced', 
            -- synced, pending, error, conflict
        SyncDirection NVARCHAR(50) NOT NULL DEFAULT 'to_zoho', 
            -- to_zoho, from_zoho, bidirectional
        LastSyncedAt DATETIME2,
        SyncError NVARCHAR(MAX),
        SyncAttempts INT NOT NULL DEFAULT 0,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_ZohoLinks_Ticket FOREIGN KEY (TicketId) 
            REFERENCES Tickets(TicketId) ON DELETE CASCADE,
        CONSTRAINT UQ_ZohoLinks_Ticket UNIQUE (TicketId),
        CONSTRAINT UQ_ZohoLinks_ZohoTicketId UNIQUE (ZohoTicketId),
        INDEX IX_ZohoLinks_SyncStatus (SyncStatus),
        INDEX IX_ZohoLinks_LastSynced (LastSyncedAt)
    );
    PRINT '✓ Created table: ZohoTicketLinks';
END
ELSE
BEGIN
    PRINT '⚠ Table already exists: ZohoTicketLinks';
END
GO

-- =============================================
-- Table: ZohoSyncLog
-- Audit trail for all Zoho synchronization operations
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ZohoSyncLog')
BEGIN
    CREATE TABLE ZohoSyncLog (
        SyncLogId INT IDENTITY(1,1) PRIMARY KEY,
        TicketId INT,
        ZohoTicketId NVARCHAR(100),
        Action NVARCHAR(100) NOT NULL, 
            -- create_ticket, update_ticket, sync_status, add_comment, add_attachment
        Direction NVARCHAR(50) NOT NULL, 
            -- to_zoho, from_zoho
        Success BIT NOT NULL,
        RequestData NVARCHAR(MAX), -- JSON request payload
        ResponseData NVARCHAR(MAX), -- JSON response from Zoho
        ErrorMessage NVARCHAR(MAX),
        HttpStatusCode INT,
        DurationMs INT, -- API call duration in milliseconds
        TriggeredByUserId INT,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_ZohoSyncLog_Ticket FOREIGN KEY (TicketId) 
            REFERENCES Tickets(TicketId),
        CONSTRAINT FK_ZohoSyncLog_User FOREIGN KEY (TriggeredByUserId)
            REFERENCES Users(UserId),
        INDEX IX_ZohoSyncLog_TicketId (TicketId),
        INDEX IX_ZohoSyncLog_ZohoTicketId (ZohoTicketId),
        INDEX IX_ZohoSyncLog_CreatedAt (CreatedAt),
        INDEX IX_ZohoSyncLog_Success (Success)
    );
    PRINT '✓ Created table: ZohoSyncLog';
END
ELSE
BEGIN
    PRINT '⚠ Table already exists: ZohoSyncLog';
END
GO

-- =============================================
-- Table: ZohoFieldMappings
-- Maps internal fields to Zoho Desk fields
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ZohoFieldMappings')
BEGIN
    CREATE TABLE ZohoFieldMappings (
        MappingId INT IDENTITY(1,1) PRIMARY KEY,
        ConfigId INT NOT NULL,
        InternalFieldName NVARCHAR(100) NOT NULL,
        ZohoFieldName NVARCHAR(100) NOT NULL,
        FieldType NVARCHAR(50) NOT NULL, 
            -- string, number, boolean, date, picklist
        IsRequired BIT NOT NULL DEFAULT 0,
        DefaultValue NVARCHAR(500),
        TransformationRule NVARCHAR(MAX), -- JSON for complex transformations
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_ZohoFieldMappings_Config FOREIGN KEY (ConfigId)
            REFERENCES ZohoIntegrationConfig(ConfigId) ON DELETE CASCADE,
        CONSTRAINT UQ_ZohoFieldMappings UNIQUE (ConfigId, InternalFieldName),
        INDEX IX_ZohoFieldMappings_ConfigId (ConfigId)
    );
    PRINT '✓ Created table: ZohoFieldMappings';
END
ELSE
BEGIN
    PRINT '⚠ Table already exists: ZohoFieldMappings';
END
GO

-- =============================================
-- Stored Procedures for Zoho Integration
-- =============================================

-- Get Active Zoho Configuration
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetZohoConfig')
    DROP PROCEDURE sp_GetZohoConfig;
GO

CREATE PROCEDURE sp_GetZohoConfig
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT TOP 1
        ConfigId,
        Name,
        IsEnabled,
        OrganizationId,
        DepartmentId,
        ApiToken,
        Email,
        DataCenter,
        CustomFieldMappings,
        CreatedByUserId,
        CreatedAt,
        UpdatedAt,
        LastSyncAt,
        LastTestAt,
        LastTestStatus,
        LastTestMessage
    FROM ZohoIntegrationConfig
    WHERE IsEnabled = 1
    ORDER BY CreatedAt DESC;
END
GO

PRINT '✓ Created stored procedure: sp_GetZohoConfig';

-- Upsert Zoho Configuration
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpsertZohoConfig')
    DROP PROCEDURE sp_UpsertZohoConfig;
GO

CREATE PROCEDURE sp_UpsertZohoConfig
    @ConfigId INT = NULL,
    @Name NVARCHAR(200),
    @IsEnabled BIT,
    @OrganizationId NVARCHAR(100),
    @DepartmentId NVARCHAR(100) = NULL,
    @ApiToken NVARCHAR(500),
    @Email NVARCHAR(255),
    @DataCenter NVARCHAR(50) = 'com',
    @CustomFieldMappings NVARCHAR(MAX) = NULL,
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Disable all other configs if this one is enabled
        IF @IsEnabled = 1
        BEGIN
            UPDATE ZohoIntegrationConfig
            SET IsEnabled = 0,
                UpdatedAt = GETUTCDATE()
            WHERE ConfigId != ISNULL(@ConfigId, 0);
        END
        
        IF @ConfigId IS NULL OR @ConfigId = 0
        BEGIN
            -- Insert new config
            INSERT INTO ZohoIntegrationConfig (
                Name, IsEnabled, OrganizationId, DepartmentId, 
                ApiToken, Email, DataCenter, CustomFieldMappings, 
                CreatedByUserId, CreatedAt, UpdatedAt
            )
            VALUES (
                @Name, @IsEnabled, @OrganizationId, @DepartmentId,
                @ApiToken, @Email, @DataCenter, @CustomFieldMappings,
                @UserId, GETUTCDATE(), GETUTCDATE()
            );
            
            SET @ConfigId = SCOPE_IDENTITY();
        END
        ELSE
        BEGIN
            -- Update existing config
            UPDATE ZohoIntegrationConfig
            SET Name = @Name,
                IsEnabled = @IsEnabled,
                OrganizationId = @OrganizationId,
                DepartmentId = @DepartmentId,
                ApiToken = @ApiToken,
                Email = @Email,
                DataCenter = @DataCenter,
                CustomFieldMappings = @CustomFieldMappings,
                UpdatedAt = GETUTCDATE()
            WHERE ConfigId = @ConfigId;
        END
        
        COMMIT TRANSACTION;
        
        -- Return the config
        SELECT 
            ConfigId, Name, IsEnabled, OrganizationId, DepartmentId,
            ApiToken, Email, DataCenter, CustomFieldMappings,
            CreatedByUserId, CreatedAt, UpdatedAt,
            LastSyncAt, LastTestAt, LastTestStatus, LastTestMessage
        FROM ZohoIntegrationConfig
        WHERE ConfigId = @ConfigId;
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

PRINT '✓ Created stored procedure: sp_UpsertZohoConfig';

-- Create Zoho Ticket Link
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_CreateZohoTicketLink')
    DROP PROCEDURE sp_CreateZohoTicketLink;
GO

CREATE PROCEDURE sp_CreateZohoTicketLink
    @TicketId INT,
    @ZohoTicketId NVARCHAR(100),
    @ZohoTicketNumber NVARCHAR(50) = NULL,
    @ZohoTicketUrl NVARCHAR(1000) = NULL,
    @SyncStatus NVARCHAR(50) = 'synced',
    @SyncDirection NVARCHAR(50) = 'to_zoho'
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        INSERT INTO ZohoTicketLinks (
            TicketId, ZohoTicketId, ZohoTicketNumber, ZohoTicketUrl,
            SyncStatus, SyncDirection, LastSyncedAt, CreatedAt, UpdatedAt
        )
        VALUES (
            @TicketId, @ZohoTicketId, @ZohoTicketNumber, @ZohoTicketUrl,
            @SyncStatus, @SyncDirection, GETUTCDATE(), GETUTCDATE(), GETUTCDATE()
        );
        
        SELECT 
            LinkId, TicketId, ZohoTicketId, ZohoTicketNumber, ZohoTicketUrl,
            SyncStatus, SyncDirection, LastSyncedAt, SyncError, 
            SyncAttempts, CreatedAt, UpdatedAt
        FROM ZohoTicketLinks
        WHERE LinkId = SCOPE_IDENTITY();
        
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

PRINT '✓ Created stored procedure: sp_CreateZohoTicketLink';

-- Get Zoho Ticket Link by TicketId
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetZohoTicketLink')
    DROP PROCEDURE sp_GetZohoTicketLink;
GO

CREATE PROCEDURE sp_GetZohoTicketLink
    @TicketId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        LinkId, TicketId, ZohoTicketId, ZohoTicketNumber, ZohoTicketUrl,
        SyncStatus, SyncDirection, LastSyncedAt, SyncError,
        SyncAttempts, CreatedAt, UpdatedAt
    FROM ZohoTicketLinks
    WHERE TicketId = @TicketId;
END
GO

PRINT '✓ Created stored procedure: sp_GetZohoTicketLink';

-- Update Zoho Ticket Link Sync Status
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpdateZohoTicketLinkStatus')
    DROP PROCEDURE sp_UpdateZohoTicketLinkStatus;
GO

CREATE PROCEDURE sp_UpdateZohoTicketLinkStatus
    @TicketId INT,
    @SyncStatus NVARCHAR(50),
    @SyncError NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE ZohoTicketLinks
    SET SyncStatus = @SyncStatus,
        SyncError = @SyncError,
        LastSyncedAt = GETUTCDATE(),
        SyncAttempts = CASE 
            WHEN @SyncStatus = 'error' THEN SyncAttempts + 1 
            ELSE 0 
        END,
        UpdatedAt = GETUTCDATE()
    WHERE TicketId = @TicketId;
    
    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('Zoho ticket link not found for TicketId: %d', 16, 1, @TicketId);
    END
END
GO

PRINT '✓ Created stored procedure: sp_UpdateZohoTicketLinkStatus';

-- Log Zoho Sync Operation
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_LogZohoSync')
    DROP PROCEDURE sp_LogZohoSync;
GO

CREATE PROCEDURE sp_LogZohoSync
    @TicketId INT = NULL,
    @ZohoTicketId NVARCHAR(100) = NULL,
    @Action NVARCHAR(100),
    @Direction NVARCHAR(50),
    @Success BIT,
    @RequestData NVARCHAR(MAX) = NULL,
    @ResponseData NVARCHAR(MAX) = NULL,
    @ErrorMessage NVARCHAR(MAX) = NULL,
    @HttpStatusCode INT = NULL,
    @DurationMs INT = NULL,
    @UserId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO ZohoSyncLog (
        TicketId, ZohoTicketId, Action, Direction, Success,
        RequestData, ResponseData, ErrorMessage, HttpStatusCode,
        DurationMs, TriggeredByUserId, CreatedAt
    )
    VALUES (
        @TicketId, @ZohoTicketId, @Action, @Direction, @Success,
        @RequestData, @ResponseData, @ErrorMessage, @HttpStatusCode,
        @DurationMs, @UserId, GETUTCDATE()
    );
    
    SELECT SCOPE_IDENTITY() AS SyncLogId;
END
GO

PRINT '✓ Created stored procedure: sp_LogZohoSync';

-- Get Zoho Sync Logs for a Ticket
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetZohoSyncLogs')
    DROP PROCEDURE sp_GetZohoSyncLogs;
GO

CREATE PROCEDURE sp_GetZohoSyncLogs
    @TicketId INT = NULL,
    @PageNumber INT = 1,
    @PageSize INT = 50
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;
    
    SELECT 
        zsl.SyncLogId,
        zsl.TicketId,
        zsl.ZohoTicketId,
        zsl.Action,
        zsl.Direction,
        zsl.Success,
        zsl.RequestData,
        zsl.ResponseData,
        zsl.ErrorMessage,
        zsl.HttpStatusCode,
        zsl.DurationMs,
        zsl.TriggeredByUserId,
        u.FullName AS TriggeredByUserName,
        zsl.CreatedAt
    FROM ZohoSyncLog zsl
    LEFT JOIN Users u ON zsl.TriggeredByUserId = u.UserId
    WHERE @TicketId IS NULL OR zsl.TicketId = @TicketId
    ORDER BY zsl.CreatedAt DESC
    OFFSET @Offset ROWS
    FETCH NEXT @PageSize ROWS ONLY;
    
    -- Return total count
    SELECT COUNT(*) AS TotalCount
    FROM ZohoSyncLog
    WHERE @TicketId IS NULL OR TicketId = @TicketId;
END
GO

PRINT '✓ Created stored procedure: sp_GetZohoSyncLogs';

-- Get Tickets Pending Zoho Sync
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetTicketsPendingZohoSync')
    DROP PROCEDURE sp_GetTicketsPendingZohoSync;
GO

CREATE PROCEDURE sp_GetTicketsPendingZohoSync
    @MaxAttempts INT = 3
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        t.TicketId,
        t.Title,
        t.Description,
        t.Status,
        t.Priority,
        ztl.LinkId,
        ztl.ZohoTicketId,
        ztl.SyncStatus,
        ztl.SyncError,
        ztl.SyncAttempts,
        ztl.LastSyncedAt
    FROM Tickets t
    INNER JOIN ZohoTicketLinks ztl ON t.TicketId = ztl.TicketId
    WHERE ztl.SyncStatus IN ('pending', 'error')
        AND ztl.SyncAttempts < @MaxAttempts
    ORDER BY ztl.CreatedAt ASC;
END
GO

PRINT '✓ Created stored procedure: sp_GetTicketsPendingZohoSync';

-- Update Test Connection Status
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpdateZohoTestStatus')
    DROP PROCEDURE sp_UpdateZohoTestStatus;
GO

CREATE PROCEDURE sp_UpdateZohoTestStatus
    @ConfigId INT,
    @Success BIT,
    @Message NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE ZohoIntegrationConfig
    SET LastTestAt = GETUTCDATE(),
        LastTestStatus = @Success,
        LastTestMessage = @Message,
        UpdatedAt = GETUTCDATE()
    WHERE ConfigId = @ConfigId;
END
GO

PRINT '✓ Created stored procedure: sp_UpdateZohoTestStatus';

PRINT '';
PRINT '=============================================';
PRINT 'Zoho Desk Integration Schema Created!';
PRINT '=============================================';
PRINT '';
PRINT 'Tables Created:';
PRINT '  ✓ ZohoIntegrationConfig';
PRINT '  ✓ ZohoTicketLinks';
PRINT '  ✓ ZohoSyncLog';
PRINT '  ✓ ZohoFieldMappings';
PRINT '';
PRINT 'Stored Procedures Created:';
PRINT '  ✓ sp_GetZohoConfig';
PRINT '  ✓ sp_UpsertZohoConfig';
PRINT '  ✓ sp_CreateZohoTicketLink';
PRINT '  ✓ sp_GetZohoTicketLink';
PRINT '  ✓ sp_UpdateZohoTicketLinkStatus';
PRINT '  ✓ sp_LogZohoSync';
PRINT '  ✓ sp_GetZohoSyncLogs';
PRINT '  ✓ sp_GetTicketsPendingZohoSync';
PRINT '  ✓ sp_UpdateZohoTestStatus';
PRINT '';
PRINT '=============================================';
PRINT 'Next Steps:';
PRINT '1. Run this script to create the schema';
PRINT '2. Implement backend DTOs and services';
PRINT '3. Create ZohoController endpoints';
PRINT '4. Update frontend to call real APIs';
PRINT '5. Configure Zoho credentials';
PRINT '=============================================';

GO
