-- =============================================
-- Client SQL Server Integration - Database Schema
-- Real Production Integration for External SQL Databases
-- =============================================

USE DevOpsTicketSystem;
GO

PRINT '=============================================';
PRINT 'Creating Client SQL Integration Tables...';
PRINT '=============================================';
PRINT '';

-- =============================================
-- Table: ClientSqlConnectionConfig
-- Stores external SQL Server connection configurations
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ClientSqlConnectionConfig')
BEGIN
    CREATE TABLE ClientSqlConnectionConfig (
        ConfigId INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(200) NOT NULL,
        IsEnabled BIT NOT NULL DEFAULT 1,
        ConnectionString NVARCHAR(1000) NOT NULL, -- Encrypted in production
        ServerAddress NVARCHAR(255) NOT NULL,
        DatabaseName NVARCHAR(255) NOT NULL,
        Username NVARCHAR(255),
        Password NVARCHAR(500), -- Encrypted
        UseWindowsAuth BIT NOT NULL DEFAULT 0,
        QueryType NVARCHAR(50) NOT NULL DEFAULT 'table', 
            -- table, view, stored_procedure, custom_query
        SourceTableOrQuery NVARCHAR(MAX) NOT NULL,
        FieldMappings NVARCHAR(MAX) NOT NULL, -- JSON: {externalField: internalField}
        SyncSchedule NVARCHAR(50) NOT NULL DEFAULT 'manual', 
            -- manual, hourly, daily, weekly
        LastSyncAt DATETIME2,
        NextSyncAt DATETIME2,
        SyncStatus NVARCHAR(50) DEFAULT 'pending', 
            -- pending, running, success, error
        CreatedByUserId INT NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        LastTestAt DATETIME2,
        LastTestStatus BIT,
        LastTestMessage NVARCHAR(500),
        CONSTRAINT FK_ClientSqlConfig_User FOREIGN KEY (CreatedByUserId) 
            REFERENCES Users(UserId),
        INDEX IX_ClientSqlConfig_IsEnabled (IsEnabled),
        INDEX IX_ClientSqlConfig_NextSync (NextSyncAt)
    );
    PRINT '✓ Created table: ClientSqlConnectionConfig';
END
ELSE
BEGIN
    PRINT '⚠ Table already exists: ClientSqlConnectionConfig';
END
GO

-- =============================================
-- Table: ClientSqlSyncLog
-- Audit trail for all SQL sync operations
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ClientSqlSyncLog')
BEGIN
    CREATE TABLE ClientSqlSyncLog (
        SyncLogId INT IDENTITY(1,1) PRIMARY KEY,
        ConfigId INT NOT NULL,
        SyncType NVARCHAR(50) NOT NULL, 
            -- full_sync, incremental_sync, test_connection
        Success BIT NOT NULL,
        RecordsFetched INT DEFAULT 0,
        RecordsCreated INT DEFAULT 0,
        RecordsUpdated INT DEFAULT 0,
        RecordsSkipped INT DEFAULT 0,
        RecordsFailed INT DEFAULT 0,
        ErrorMessage NVARCHAR(MAX),
        QueryExecuted NVARCHAR(MAX),
        DurationMs INT,
        TriggeredByUserId INT,
        TriggeredBy NVARCHAR(50) DEFAULT 'manual', 
            -- manual, scheduled, api
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_ClientSqlSyncLog_Config FOREIGN KEY (ConfigId)
            REFERENCES ClientSqlConnectionConfig(ConfigId) ON DELETE CASCADE,
        CONSTRAINT FK_ClientSqlSyncLog_User FOREIGN KEY (TriggeredByUserId)
            REFERENCES Users(UserId),
        INDEX IX_ClientSqlSyncLog_ConfigId (ConfigId),
        INDEX IX_ClientSqlSyncLog_CreatedAt (CreatedAt),
        INDEX IX_ClientSqlSyncLog_Success (Success)
    );
    PRINT '✓ Created table: ClientSqlSyncLog';
END
ELSE
BEGIN
    PRINT '⚠ Table already exists: ClientSqlSyncLog';
END
GO

-- =============================================
-- Table: ClientSqlFieldMappings
-- Detailed field mappings from external SQL to internal schema
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ClientSqlFieldMappings')
BEGIN
    CREATE TABLE ClientSqlFieldMappings (
        MappingId INT IDENTITY(1,1) PRIMARY KEY,
        ConfigId INT NOT NULL,
        ExternalFieldName NVARCHAR(255) NOT NULL,
        InternalFieldName NVARCHAR(100) NOT NULL,
        DataType NVARCHAR(50) NOT NULL, 
            -- string, int, decimal, date, boolean
        IsRequired BIT NOT NULL DEFAULT 0,
        IsUniqueKey BIT NOT NULL DEFAULT 0,
        DefaultValue NVARCHAR(500),
        TransformationRule NVARCHAR(MAX), -- JSON or C# expression
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_ClientSqlFieldMappings_Config FOREIGN KEY (ConfigId)
            REFERENCES ClientSqlConnectionConfig(ConfigId) ON DELETE CASCADE,
        CONSTRAINT UQ_ClientSqlFieldMappings UNIQUE (ConfigId, ExternalFieldName),
        INDEX IX_ClientSqlFieldMappings_ConfigId (ConfigId)
    );
    PRINT '✓ Created table: ClientSqlFieldMappings';
END
ELSE
BEGIN
    PRINT '⚠ Table already exists: ClientSqlFieldMappings';
END
GO

-- =============================================
-- Stored Procedures
-- =============================================

-- Get Active SQL Configurations
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetClientSqlConfigs')
    DROP PROCEDURE sp_GetClientSqlConfigs;
GO

CREATE PROCEDURE sp_GetClientSqlConfigs
    @IsEnabled BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        ConfigId, Name, IsEnabled, ConnectionString, ServerAddress,
        DatabaseName, Username, Password, UseWindowsAuth, QueryType,
        SourceTableOrQuery, FieldMappings, SyncSchedule,
        LastSyncAt, NextSyncAt, SyncStatus, CreatedByUserId,
        CreatedAt, UpdatedAt, LastTestAt, LastTestStatus, LastTestMessage
    FROM ClientSqlConnectionConfig
    WHERE (@IsEnabled IS NULL OR IsEnabled = @IsEnabled)
    ORDER BY Name;
END
GO

PRINT '✓ Created stored procedure: sp_GetClientSqlConfigs';

-- Get Single Configuration
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetClientSqlConfig')
    DROP PROCEDURE sp_GetClientSqlConfig;
GO

CREATE PROCEDURE sp_GetClientSqlConfig
    @ConfigId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT * FROM ClientSqlConnectionConfig WHERE ConfigId = @ConfigId;
END
GO

PRINT '✓ Created stored procedure: sp_GetClientSqlConfig';

-- Upsert SQL Connection Configuration
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpsertClientSqlConfig')
    DROP PROCEDURE sp_UpsertClientSqlConfig;
GO

CREATE PROCEDURE sp_UpsertClientSqlConfig
    @ConfigId INT = NULL,
    @Name NVARCHAR(200),
    @IsEnabled BIT,
    @ConnectionString NVARCHAR(1000) = NULL,
    @ServerAddress NVARCHAR(255),
    @DatabaseName NVARCHAR(255),
    @Username NVARCHAR(255) = NULL,
    @Password NVARCHAR(500) = NULL,
    @UseWindowsAuth BIT = 0,
    @QueryType NVARCHAR(50) = 'table',
    @SourceTableOrQuery NVARCHAR(MAX),
    @FieldMappings NVARCHAR(MAX),
    @SyncSchedule NVARCHAR(50) = 'manual',
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Build connection string if not provided
        IF @ConnectionString IS NULL
        BEGIN
            IF @UseWindowsAuth = 1
            BEGIN
                SET @ConnectionString = 
                    'Server=' + @ServerAddress + ';Database=' + @DatabaseName + 
                    ';Integrated Security=true;TrustServerCertificate=true;';
            END
            ELSE
            BEGIN
                SET @ConnectionString = 
                    'Server=' + @ServerAddress + ';Database=' + @DatabaseName + 
                    ';User Id=' + @Username + ';Password=' + @Password + 
                    ';TrustServerCertificate=true;';
            END
        END
        
        IF @ConfigId IS NULL OR @ConfigId = 0
        BEGIN
            -- Insert new config
            INSERT INTO ClientSqlConnectionConfig (
                Name, IsEnabled, ConnectionString, ServerAddress, DatabaseName,
                Username, Password, UseWindowsAuth, QueryType, SourceTableOrQuery,
                FieldMappings, SyncSchedule, CreatedByUserId, CreatedAt, UpdatedAt
            )
            VALUES (
                @Name, @IsEnabled, @ConnectionString, @ServerAddress, @DatabaseName,
                @Username, @Password, @UseWindowsAuth, @QueryType, @SourceTableOrQuery,
                @FieldMappings, @SyncSchedule, @UserId, GETUTCDATE(), GETUTCDATE()
            );
            
            SET @ConfigId = SCOPE_IDENTITY();
        END
        ELSE
        BEGIN
            -- Update existing config
            UPDATE ClientSqlConnectionConfig
            SET Name = @Name,
                IsEnabled = @IsEnabled,
                ConnectionString = @ConnectionString,
                ServerAddress = @ServerAddress,
                DatabaseName = @DatabaseName,
                Username = @Username,
                Password = @Password,
                UseWindowsAuth = @UseWindowsAuth,
                QueryType = @QueryType,
                SourceTableOrQuery = @SourceTableOrQuery,
                FieldMappings = @FieldMappings,
                SyncSchedule = @SyncSchedule,
                UpdatedAt = GETUTCDATE()
            WHERE ConfigId = @ConfigId;
        END
        
        COMMIT TRANSACTION;
        
        -- Return the config
        SELECT * FROM ClientSqlConnectionConfig WHERE ConfigId = @ConfigId;
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

PRINT '✓ Created stored procedure: sp_UpsertClientSqlConfig';

-- Delete Configuration
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_DeleteClientSqlConfig')
    DROP PROCEDURE sp_DeleteClientSqlConfig;
GO

CREATE PROCEDURE sp_DeleteClientSqlConfig
    @ConfigId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Delete field mappings first
        DELETE FROM ClientSqlFieldMappings WHERE ConfigId = @ConfigId;
        
        -- Delete sync logs
        DELETE FROM ClientSqlSyncLog WHERE ConfigId = @ConfigId;
        
        -- Delete config
        DELETE FROM ClientSqlConnectionConfig WHERE ConfigId = @ConfigId;
        
        COMMIT TRANSACTION;
        
        SELECT 1 AS Success;
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

PRINT '✓ Created stored procedure: sp_DeleteClientSqlConfig';

-- Log Sync Operation
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_LogClientSqlSync')
    DROP PROCEDURE sp_LogClientSqlSync;
GO

CREATE PROCEDURE sp_LogClientSqlSync
    @ConfigId INT,
    @SyncType NVARCHAR(50),
    @Success BIT,
    @RecordsFetched INT = 0,
    @RecordsCreated INT = 0,
    @RecordsUpdated INT = 0,
    @RecordsSkipped INT = 0,
    @RecordsFailed INT = 0,
    @ErrorMessage NVARCHAR(MAX) = NULL,
    @QueryExecuted NVARCHAR(MAX) = NULL,
    @DurationMs INT = NULL,
    @UserId INT = NULL,
    @TriggeredBy NVARCHAR(50) = 'manual'
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO ClientSqlSyncLog (
        ConfigId, SyncType, Success, RecordsFetched, RecordsCreated,
        RecordsUpdated, RecordsSkipped, RecordsFailed, ErrorMessage,
        QueryExecuted, DurationMs, TriggeredByUserId, TriggeredBy, CreatedAt
    )
    VALUES (
        @ConfigId, @SyncType, @Success, @RecordsFetched, @RecordsCreated,
        @RecordsUpdated, @RecordsSkipped, @RecordsFailed, @ErrorMessage,
        @QueryExecuted, @DurationMs, @UserId, @TriggeredBy, GETUTCDATE()
    );
    
    -- Update config sync status
    UPDATE ClientSqlConnectionConfig
    SET LastSyncAt = GETUTCDATE(),
        SyncStatus = CASE WHEN @Success = 1 THEN 'success' ELSE 'error' END,
        UpdatedAt = GETUTCDATE()
    WHERE ConfigId = @ConfigId;
    
    SELECT SCOPE_IDENTITY() AS SyncLogId;
END
GO

PRINT '✓ Created stored procedure: sp_LogClientSqlSync';

-- Get Sync Logs
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetClientSqlSyncLogs')
    DROP PROCEDURE sp_GetClientSqlSyncLogs;
GO

CREATE PROCEDURE sp_GetClientSqlSyncLogs
    @ConfigId INT = NULL,
    @PageNumber INT = 1,
    @PageSize INT = 50
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;
    
    SELECT 
        csl.SyncLogId,
        csl.ConfigId,
        csc.Name AS ConfigName,
        csl.SyncType,
        csl.Success,
        csl.RecordsFetched,
        csl.RecordsCreated,
        csl.RecordsUpdated,
        csl.RecordsSkipped,
        csl.RecordsFailed,
        csl.ErrorMessage,
        csl.QueryExecuted,
        csl.DurationMs,
        csl.TriggeredByUserId,
        u.FullName AS TriggeredByUserName,
        csl.TriggeredBy,
        csl.CreatedAt
    FROM ClientSqlSyncLog csl
    INNER JOIN ClientSqlConnectionConfig csc ON csl.ConfigId = csc.ConfigId
    LEFT JOIN Users u ON csl.TriggeredByUserId = u.UserId
    WHERE @ConfigId IS NULL OR csl.ConfigId = @ConfigId
    ORDER BY csl.CreatedAt DESC
    OFFSET @Offset ROWS
    FETCH NEXT @PageSize ROWS ONLY;
    
    -- Return total count
    SELECT COUNT(*) AS TotalCount
    FROM ClientSqlSyncLog
    WHERE @ConfigId IS NULL OR ConfigId = @ConfigId;
END
GO

PRINT '✓ Created stored procedure: sp_GetClientSqlSyncLogs';

-- Update Test Status
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpdateClientSqlTestStatus')
    DROP PROCEDURE sp_UpdateClientSqlTestStatus;
GO

CREATE PROCEDURE sp_UpdateClientSqlTestStatus
    @ConfigId INT,
    @Success BIT,
    @Message NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE ClientSqlConnectionConfig
    SET LastTestAt = GETUTCDATE(),
        LastTestStatus = @Success,
        LastTestMessage = @Message,
        UpdatedAt = GETUTCDATE()
    WHERE ConfigId = @ConfigId;
END
GO

PRINT '✓ Created stored procedure: sp_UpdateClientSqlTestStatus';

-- Update Next Sync Time
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpdateClientSqlNextSync')
    DROP PROCEDURE sp_UpdateClientSqlNextSync;
GO

CREATE PROCEDURE sp_UpdateClientSqlNextSync
    @ConfigId INT,
    @NextSyncAt DATETIME2
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE ClientSqlConnectionConfig
    SET NextSyncAt = @NextSyncAt,
        UpdatedAt = GETUTCDATE()
    WHERE ConfigId = @ConfigId;
END
GO

PRINT '✓ Created stored procedure: sp_UpdateClientSqlNextSync';

-- Get Configurations Due for Sync
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetClientSqlConfigsDueForSync')
    DROP PROCEDURE sp_GetClientSqlConfigsDueForSync;
GO

CREATE PROCEDURE sp_GetClientSqlConfigsDueForSync
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT * 
    FROM ClientSqlConnectionConfig
    WHERE IsEnabled = 1
        AND SyncSchedule != 'manual'
        AND (NextSyncAt IS NULL OR NextSyncAt <= GETUTCDATE())
        AND (SyncStatus != 'running')
    ORDER BY NextSyncAt;
END
GO

PRINT '✓ Created stored procedure: sp_GetClientSqlConfigsDueForSync';

PRINT '';
PRINT '=============================================';
PRINT 'Client SQL Integration Schema Created!';
PRINT '=============================================';
PRINT '';
PRINT 'Tables Created: 3';
PRINT 'Stored Procedures Created: 10';
PRINT '';
PRINT 'Features:';
PRINT '  ✓ External SQL Server connections';
PRINT '  ✓ Windows & SQL authentication';
PRINT '  ✓ Table, View, SP, Custom query support';
PRINT '  ✓ Field mapping configuration';
PRINT '  ✓ Scheduled sync (manual, hourly, daily, weekly)';
PRINT '  ✓ Comprehensive sync logging';
PRINT '  ✓ Test connection capability';
PRINT '';
PRINT '=============================================';

GO
