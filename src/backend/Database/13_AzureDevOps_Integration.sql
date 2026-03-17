-- =============================================
-- Azure DevOps Integration - Database Schema
-- Real Production Integration
-- =============================================

USE DevOpsTicketSystem;
GO

PRINT '=============================================';
PRINT 'Creating Azure DevOps Integration Tables...';
PRINT '=============================================';
PRINT '';

-- =============================================
-- Table: AzureDevOpsConfig
-- Stores Azure DevOps API configuration
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AzureDevOpsConfig')
BEGIN
    CREATE TABLE AzureDevOpsConfig (
        ConfigId INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(200) NOT NULL,
        IsEnabled BIT NOT NULL DEFAULT 1,
        Organization NVARCHAR(200) NOT NULL,
        Project NVARCHAR(200) NOT NULL,
        PersonalAccessToken NVARCHAR(500) NOT NULL, -- Encrypted
        WorkItemType NVARCHAR(50) NOT NULL DEFAULT 'Task', -- Task, Bug, User Story, Issue
        AreaPath NVARCHAR(500),
        IterationPath NVARCHAR(500),
        DefaultAssignedTo NVARCHAR(255),
        CustomFieldMappings NVARCHAR(MAX), -- JSON
        CreatedByUserId INT NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        LastSyncAt DATETIME2,
        LastTestAt DATETIME2,
        LastTestStatus BIT,
        LastTestMessage NVARCHAR(500),
        CONSTRAINT FK_AzureDevOpsConfig_User FOREIGN KEY (CreatedByUserId) 
            REFERENCES Users(UserId),
        INDEX IX_AzureDevOpsConfig_IsEnabled (IsEnabled),
        INDEX IX_AzureDevOpsConfig_Organization (Organization)
    );
    PRINT '✓ Created table: AzureDevOpsConfig';
END
ELSE
BEGIN
    PRINT '⚠ Table already exists: AzureDevOpsConfig';
END
GO

-- =============================================
-- Table: AzureDevOpsWorkItemLinks
-- Links internal tickets to Azure DevOps work items
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AzureDevOpsWorkItemLinks')
BEGIN
    CREATE TABLE AzureDevOpsWorkItemLinks (
        LinkId INT IDENTITY(1,1) PRIMARY KEY,
        TicketId INT NOT NULL,
        WorkItemId NVARCHAR(50) NOT NULL,
        WorkItemType NVARCHAR(50) NOT NULL,
        WorkItemUrl NVARCHAR(1000),
        SyncStatus NVARCHAR(50) NOT NULL DEFAULT 'synced', 
            -- synced, pending, error, conflict
        SyncDirection NVARCHAR(50) NOT NULL DEFAULT 'to_devops',
            -- to_devops, from_devops, bidirectional
        LastSyncedAt DATETIME2,
        SyncError NVARCHAR(MAX),
        SyncAttempts INT NOT NULL DEFAULT 0,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_AzureDevOpsLinks_Ticket FOREIGN KEY (TicketId) 
            REFERENCES Tickets(TicketId) ON DELETE CASCADE,
        CONSTRAINT UQ_AzureDevOpsLinks_Ticket UNIQUE (TicketId),
        CONSTRAINT UQ_AzureDevOpsLinks_WorkItemId UNIQUE (WorkItemId),
        INDEX IX_AzureDevOpsLinks_SyncStatus (SyncStatus),
        INDEX IX_AzureDevOpsLinks_LastSynced (LastSyncedAt)
    );
    PRINT '✓ Created table: AzureDevOpsWorkItemLinks';
END
ELSE
BEGIN
    PRINT '⚠ Table already exists: AzureDevOpsWorkItemLinks';
END
GO

-- =============================================
-- Table: AzureDevOpsSyncLog
-- Audit trail for all Azure DevOps sync operations
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AzureDevOpsSyncLog')
BEGIN
    CREATE TABLE AzureDevOpsSyncLog (
        SyncLogId INT IDENTITY(1,1) PRIMARY KEY,
        TicketId INT,
        WorkItemId NVARCHAR(50),
        Action NVARCHAR(100) NOT NULL,
            -- create_workitem, update_workitem, sync_status, add_comment
        Direction NVARCHAR(50) NOT NULL,
            -- to_devops, from_devops
        Success BIT NOT NULL,
        RequestData NVARCHAR(MAX), -- JSON request payload
        ResponseData NVARCHAR(MAX), -- JSON response from Azure DevOps
        ErrorMessage NVARCHAR(MAX),
        HttpStatusCode INT,
        DurationMs INT,
        TriggeredByUserId INT,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_AzureDevOpsSyncLog_Ticket FOREIGN KEY (TicketId) 
            REFERENCES Tickets(TicketId),
        CONSTRAINT FK_AzureDevOpsSyncLog_User FOREIGN KEY (TriggeredByUserId)
            REFERENCES Users(UserId),
        INDEX IX_AzureDevOpsSyncLog_TicketId (TicketId),
        INDEX IX_AzureDevOpsSyncLog_WorkItemId (WorkItemId),
        INDEX IX_AzureDevOpsSyncLog_CreatedAt (CreatedAt),
        INDEX IX_AzureDevOpsSyncLog_Success (Success)
    );
    PRINT '✓ Created table: AzureDevOpsSyncLog';
END
ELSE
BEGIN
    PRINT '⚠ Table already exists: AzureDevOpsSyncLog';
END
GO

-- =============================================
-- Stored Procedures
-- =============================================

-- Get Active Azure DevOps Configuration
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetAzureDevOpsConfig')
    DROP PROCEDURE sp_GetAzureDevOpsConfig;
GO

CREATE PROCEDURE sp_GetAzureDevOpsConfig
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT TOP 1
        ConfigId, Name, IsEnabled, Organization, Project,
        PersonalAccessToken, WorkItemType, AreaPath, IterationPath,
        DefaultAssignedTo, CustomFieldMappings, CreatedByUserId,
        CreatedAt, UpdatedAt, LastSyncAt, LastTestAt,
        LastTestStatus, LastTestMessage
    FROM AzureDevOpsConfig
    WHERE IsEnabled = 1
    ORDER BY CreatedAt DESC;
END
GO

PRINT '✓ Created stored procedure: sp_GetAzureDevOpsConfig';

-- Upsert Azure DevOps Configuration
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpsertAzureDevOpsConfig')
    DROP PROCEDURE sp_UpsertAzureDevOpsConfig;
GO

CREATE PROCEDURE sp_UpsertAzureDevOpsConfig
    @ConfigId INT = NULL,
    @Name NVARCHAR(200),
    @IsEnabled BIT,
    @Organization NVARCHAR(200),
    @Project NVARCHAR(200),
    @PersonalAccessToken NVARCHAR(500),
    @WorkItemType NVARCHAR(50) = 'Task',
    @AreaPath NVARCHAR(500) = NULL,
    @IterationPath NVARCHAR(500) = NULL,
    @DefaultAssignedTo NVARCHAR(255) = NULL,
    @CustomFieldMappings NVARCHAR(MAX) = NULL,
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        IF @IsEnabled = 1
        BEGIN
            UPDATE AzureDevOpsConfig
            SET IsEnabled = 0, UpdatedAt = GETUTCDATE()
            WHERE ConfigId != ISNULL(@ConfigId, 0);
        END
        
        IF @ConfigId IS NULL OR @ConfigId = 0
        BEGIN
            INSERT INTO AzureDevOpsConfig (
                Name, IsEnabled, Organization, Project, PersonalAccessToken,
                WorkItemType, AreaPath, IterationPath, DefaultAssignedTo,
                CustomFieldMappings, CreatedByUserId, CreatedAt, UpdatedAt
            )
            VALUES (
                @Name, @IsEnabled, @Organization, @Project, @PersonalAccessToken,
                @WorkItemType, @AreaPath, @IterationPath, @DefaultAssignedTo,
                @CustomFieldMappings, @UserId, GETUTCDATE(), GETUTCDATE()
            );
            
            SET @ConfigId = SCOPE_IDENTITY();
        END
        ELSE
        BEGIN
            UPDATE AzureDevOpsConfig
            SET Name = @Name,
                IsEnabled = @IsEnabled,
                Organization = @Organization,
                Project = @Project,
                PersonalAccessToken = @PersonalAccessToken,
                WorkItemType = @WorkItemType,
                AreaPath = @AreaPath,
                IterationPath = @IterationPath,
                DefaultAssignedTo = @DefaultAssignedTo,
                CustomFieldMappings = @CustomFieldMappings,
                UpdatedAt = GETUTCDATE()
            WHERE ConfigId = @ConfigId;
        END
        
        COMMIT TRANSACTION;
        
        SELECT * FROM AzureDevOpsConfig WHERE ConfigId = @ConfigId;
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

PRINT '✓ Created stored procedure: sp_UpsertAzureDevOpsConfig';

-- Create Work Item Link
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_CreateAzureDevOpsWorkItemLink')
    DROP PROCEDURE sp_CreateAzureDevOpsWorkItemLink;
GO

CREATE PROCEDURE sp_CreateAzureDevOpsWorkItemLink
    @TicketId INT,
    @WorkItemId NVARCHAR(50),
    @WorkItemType NVARCHAR(50),
    @WorkItemUrl NVARCHAR(1000) = NULL,
    @SyncStatus NVARCHAR(50) = 'synced'
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO AzureDevOpsWorkItemLinks (
        TicketId, WorkItemId, WorkItemType, WorkItemUrl,
        SyncStatus, LastSyncedAt, CreatedAt, UpdatedAt
    )
    VALUES (
        @TicketId, @WorkItemId, @WorkItemType, @WorkItemUrl,
        @SyncStatus, GETUTCDATE(), GETUTCDATE(), GETUTCDATE()
    );
    
    SELECT * FROM AzureDevOpsWorkItemLinks WHERE LinkId = SCOPE_IDENTITY();
END
GO

PRINT '✓ Created stored procedure: sp_CreateAzureDevOpsWorkItemLink';

-- Get Work Item Link
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetAzureDevOpsWorkItemLink')
    DROP PROCEDURE sp_GetAzureDevOpsWorkItemLink;
GO

CREATE PROCEDURE sp_GetAzureDevOpsWorkItemLink
    @TicketId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT * FROM AzureDevOpsWorkItemLinks WHERE TicketId = @TicketId;
END
GO

PRINT '✓ Created stored procedure: sp_GetAzureDevOpsWorkItemLink';

-- Update Work Item Link Status
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpdateAzureDevOpsLinkStatus')
    DROP PROCEDURE sp_UpdateAzureDevOpsLinkStatus;
GO

CREATE PROCEDURE sp_UpdateAzureDevOpsLinkStatus
    @TicketId INT,
    @SyncStatus NVARCHAR(50),
    @SyncError NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE AzureDevOpsWorkItemLinks
    SET SyncStatus = @SyncStatus,
        SyncError = @SyncError,
        LastSyncedAt = GETUTCDATE(),
        SyncAttempts = CASE WHEN @SyncStatus = 'error' THEN SyncAttempts + 1 ELSE 0 END,
        UpdatedAt = GETUTCDATE()
    WHERE TicketId = @TicketId;
END
GO

PRINT '✓ Created stored procedure: sp_UpdateAzureDevOpsLinkStatus';

-- Log Sync Operation
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_LogAzureDevOpsSync')
    DROP PROCEDURE sp_LogAzureDevOpsSync;
GO

CREATE PROCEDURE sp_LogAzureDevOpsSync
    @TicketId INT = NULL,
    @WorkItemId NVARCHAR(50) = NULL,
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
    
    INSERT INTO AzureDevOpsSyncLog (
        TicketId, WorkItemId, Action, Direction, Success,
        RequestData, ResponseData, ErrorMessage, HttpStatusCode,
        DurationMs, TriggeredByUserId, CreatedAt
    )
    VALUES (
        @TicketId, @WorkItemId, @Action, @Direction, @Success,
        @RequestData, @ResponseData, @ErrorMessage, @HttpStatusCode,
        @DurationMs, @UserId, GETUTCDATE()
    );
    
    SELECT SCOPE_IDENTITY() AS SyncLogId;
END
GO

PRINT '✓ Created stored procedure: sp_LogAzureDevOpsSync';

-- Update Test Status
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpdateAzureDevOpsTestStatus')
    DROP PROCEDURE sp_UpdateAzureDevOpsTestStatus;
GO

CREATE PROCEDURE sp_UpdateAzureDevOpsTestStatus
    @ConfigId INT,
    @Success BIT,
    @Message NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE AzureDevOpsConfig
    SET LastTestAt = GETUTCDATE(),
        LastTestStatus = @Success,
        LastTestMessage = @Message,
        UpdatedAt = GETUTCDATE()
    WHERE ConfigId = @ConfigId;
END
GO

PRINT '✓ Created stored procedure: sp_UpdateAzureDevOpsTestStatus';

PRINT '';
PRINT '=============================================';
PRINT 'Azure DevOps Integration Schema Created!';
PRINT '=============================================';
PRINT '';
PRINT 'Tables Created: 3';
PRINT 'Stored Procedures Created: 7';
PRINT '';

GO
