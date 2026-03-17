-- =============================================
-- Phase 10: Audit Logs, Settings & Advanced Features
-- Database Tables and Stored Procedures
-- =============================================

USE DevOpsTicketSystem;
GO

-- =============================================
-- Table: AuditLogs (if not exists from previous phases)
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AuditLogs')
BEGIN
    CREATE TABLE AuditLogs (
        LogId INT PRIMARY KEY IDENTITY(1,1),
        UserId INT,
        Action NVARCHAR(100) NOT NULL,
        EntityType NVARCHAR(100) NOT NULL, -- Ticket, User, Client, etc.
        EntityId INT,
        OldValue NVARCHAR(MAX),
        NewValue NVARCHAR(MAX),
        Changes NVARCHAR(MAX), -- JSON of changed fields
        IPAddress NVARCHAR(50),
        UserAgent NVARCHAR(500),
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_AuditLogs_User FOREIGN KEY (UserId) REFERENCES Users(UserId)
    );

    CREATE INDEX IX_AuditLogs_UserId ON AuditLogs(UserId);
    CREATE INDEX IX_AuditLogs_EntityType ON AuditLogs(EntityType);
    CREATE INDEX IX_AuditLogs_EntityId ON AuditLogs(EntityId);
    CREATE INDEX IX_AuditLogs_CreatedAt ON AuditLogs(CreatedAt DESC);
    CREATE INDEX IX_AuditLogs_Action ON AuditLogs(Action);
    
    PRINT 'Table AuditLogs created successfully!';
END
GO

-- =============================================
-- Table: SystemSettings
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SystemSettings')
BEGIN
    CREATE TABLE SystemSettings (
        SettingId INT PRIMARY KEY IDENTITY(1,1),
        SettingKey NVARCHAR(200) UNIQUE NOT NULL,
        SettingValue NVARCHAR(MAX),
        SettingType NVARCHAR(50) NOT NULL, -- string, number, boolean, json
        Category NVARCHAR(100), -- general, email, notification, sla, etc.
        Description NVARCHAR(500),
        IsEditable BIT NOT NULL DEFAULT 1,
        UpdatedByUserId INT,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_SystemSettings_UpdatedBy FOREIGN KEY (UpdatedByUserId) REFERENCES Users(UserId)
    );

    CREATE INDEX IX_SystemSettings_Category ON SystemSettings(Category);
    CREATE INDEX IX_SystemSettings_SettingKey ON SystemSettings(SettingKey);
    
    PRINT 'Table SystemSettings created successfully!';
END
GO

-- =============================================
-- Table: FileAttachments
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'FileAttachments')
BEGIN
    CREATE TABLE FileAttachments (
        AttachmentId INT PRIMARY KEY IDENTITY(1,1),
        FileName NVARCHAR(500) NOT NULL,
        FileSize BIGINT NOT NULL,
        FileType NVARCHAR(100),
        FilePath NVARCHAR(1000) NOT NULL,
        FileUrl NVARCHAR(1000),
        EntityType NVARCHAR(100) NOT NULL, -- Ticket, Comment, KnowledgeBase, etc.
        EntityId INT NOT NULL,
        UploadedByUserId INT NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_FileAttachments_User FOREIGN KEY (UploadedByUserId) REFERENCES Users(UserId)
    );

    CREATE INDEX IX_FileAttachments_EntityType ON FileAttachments(EntityType, EntityId);
    CREATE INDEX IX_FileAttachments_UploadedBy ON FileAttachments(UploadedByUserId);
    CREATE INDEX IX_FileAttachments_CreatedAt ON FileAttachments(CreatedAt DESC);
    
    PRINT 'Table FileAttachments created successfully!';
END
GO

-- =============================================
-- Table: ActivityFeed
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ActivityFeed')
BEGIN
    CREATE TABLE ActivityFeed (
        ActivityId INT PRIMARY KEY IDENTITY(1,1),
        UserId INT,
        ActivityType NVARCHAR(100) NOT NULL, -- ticket_created, comment_added, status_changed, etc.
        ActivityText NVARCHAR(MAX) NOT NULL,
        EntityType NVARCHAR(100),
        EntityId INT,
        Metadata NVARCHAR(MAX), -- JSON for additional data
        IsPublic BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_ActivityFeed_User FOREIGN KEY (UserId) REFERENCES Users(UserId)
    );

    CREATE INDEX IX_ActivityFeed_UserId ON ActivityFeed(UserId);
    CREATE INDEX IX_ActivityFeed_CreatedAt ON ActivityFeed(CreatedAt DESC);
    CREATE INDEX IX_ActivityFeed_ActivityType ON ActivityFeed(ActivityType);
    CREATE INDEX IX_ActivityFeed_EntityType ON ActivityFeed(EntityType, EntityId);
    
    PRINT 'Table ActivityFeed created successfully!';
END
GO

-- =============================================
-- Table: Tags
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Tags')
BEGIN
    CREATE TABLE Tags (
        TagId INT PRIMARY KEY IDENTITY(1,1),
        TagName NVARCHAR(100) UNIQUE NOT NULL,
        TagColor NVARCHAR(20),
        Category NVARCHAR(100),
        UsageCount INT NOT NULL DEFAULT 0,
        CreatedByUserId INT,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_Tags_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES Users(UserId)
    );

    CREATE INDEX IX_Tags_TagName ON Tags(TagName);
    CREATE INDEX IX_Tags_Category ON Tags(Category);
    
    PRINT 'Table Tags created successfully!';
END
GO

-- =============================================
-- Table: TicketTags
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TicketTags')
BEGIN
    CREATE TABLE TicketTags (
        TicketTagId INT PRIMARY KEY IDENTITY(1,1),
        TicketId INT NOT NULL,
        TagId INT NOT NULL,
        AddedByUserId INT,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_TicketTags_Ticket FOREIGN KEY (TicketId) REFERENCES Tickets(TicketId) ON DELETE CASCADE,
        CONSTRAINT FK_TicketTags_Tag FOREIGN KEY (TagId) REFERENCES Tags(TagId) ON DELETE CASCADE,
        CONSTRAINT FK_TicketTags_User FOREIGN KEY (AddedByUserId) REFERENCES Users(UserId),
        CONSTRAINT UQ_TicketTags UNIQUE (TicketId, TagId)
    );

    CREATE INDEX IX_TicketTags_TicketId ON TicketTags(TicketId);
    CREATE INDEX IX_TicketTags_TagId ON TicketTags(TagId);
    
    PRINT 'Table TicketTags created successfully!';
END
GO

-- =============================================
-- Stored Procedures - Audit Logs
-- =============================================

-- Create Audit Log
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_CreateAuditLog')
    DROP PROCEDURE sp_CreateAuditLog;
GO

CREATE PROCEDURE sp_CreateAuditLog
    @UserId INT,
    @Action NVARCHAR(100),
    @EntityType NVARCHAR(100),
    @EntityId INT = NULL,
    @OldValue NVARCHAR(MAX) = NULL,
    @NewValue NVARCHAR(MAX) = NULL,
    @Changes NVARCHAR(MAX) = NULL,
    @IPAddress NVARCHAR(50) = NULL,
    @UserAgent NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO AuditLogs (
        UserId,
        Action,
        EntityType,
        EntityId,
        OldValue,
        NewValue,
        Changes,
        IPAddress,
        UserAgent,
        CreatedAt
    ) VALUES (
        @UserId,
        @Action,
        @EntityType,
        @EntityId,
        @OldValue,
        @NewValue,
        @Changes,
        @IPAddress,
        @UserAgent,
        GETUTCDATE()
    );
    
    SELECT SCOPE_IDENTITY() AS LogId;
END
GO

-- Get Audit Logs
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetAuditLogs')
    DROP PROCEDURE sp_GetAuditLogs;
GO

CREATE PROCEDURE sp_GetAuditLogs
    @UserId INT = NULL,
    @EntityType NVARCHAR(100) = NULL,
    @EntityId INT = NULL,
    @Action NVARCHAR(100) = NULL,
    @StartDate DATETIME2 = NULL,
    @EndDate DATETIME2 = NULL,
    @MaxResults INT = 100
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @StartDate IS NULL
        SET @StartDate = DATEADD(DAY, -30, GETUTCDATE());
    
    IF @EndDate IS NULL
        SET @EndDate = GETUTCDATE();
    
    SELECT TOP (@MaxResults)
        al.LogId,
        al.UserId,
        u.Username,
        u.FullName,
        al.Action,
        al.EntityType,
        al.EntityId,
        al.OldValue,
        al.NewValue,
        al.Changes,
        al.IPAddress,
        al.UserAgent,
        al.CreatedAt
    FROM AuditLogs al
    LEFT JOIN Users u ON al.UserId = u.UserId
    WHERE 
        (@UserId IS NULL OR al.UserId = @UserId)
        AND (@EntityType IS NULL OR al.EntityType = @EntityType)
        AND (@EntityId IS NULL OR al.EntityId = @EntityId)
        AND (@Action IS NULL OR al.Action = @Action)
        AND al.CreatedAt BETWEEN @StartDate AND @EndDate
    ORDER BY al.CreatedAt DESC;
END
GO

-- Get Entity Audit Trail
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetEntityAuditTrail')
    DROP PROCEDURE sp_GetEntityAuditTrail;
GO

CREATE PROCEDURE sp_GetEntityAuditTrail
    @EntityType NVARCHAR(100),
    @EntityId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        al.LogId,
        al.UserId,
        u.Username,
        u.FullName,
        al.Action,
        al.OldValue,
        al.NewValue,
        al.Changes,
        al.CreatedAt
    FROM AuditLogs al
    LEFT JOIN Users u ON al.UserId = u.UserId
    WHERE al.EntityType = @EntityType
        AND al.EntityId = @EntityId
    ORDER BY al.CreatedAt DESC;
END
GO

-- =============================================
-- Stored Procedures - System Settings
-- =============================================

-- Get All Settings
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetSystemSettings')
    DROP PROCEDURE sp_GetSystemSettings;
GO

CREATE PROCEDURE sp_GetSystemSettings
    @Category NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        SettingId,
        SettingKey,
        SettingValue,
        SettingType,
        Category,
        Description,
        IsEditable,
        UpdatedByUserId,
        CreatedAt,
        UpdatedAt
    FROM SystemSettings
    WHERE @Category IS NULL OR Category = @Category
    ORDER BY Category, SettingKey;
END
GO

-- Get Setting by Key
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetSettingByKey')
    DROP PROCEDURE sp_GetSettingByKey;
GO

CREATE PROCEDURE sp_GetSettingByKey
    @SettingKey NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        SettingId,
        SettingKey,
        SettingValue,
        SettingType,
        Category,
        Description,
        IsEditable,
        UpdatedByUserId,
        CreatedAt,
        UpdatedAt
    FROM SystemSettings
    WHERE SettingKey = @SettingKey;
END
GO

-- Upsert Setting
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpsertSystemSetting')
    DROP PROCEDURE sp_UpsertSystemSetting;
GO

CREATE PROCEDURE sp_UpsertSystemSetting
    @SettingKey NVARCHAR(200),
    @SettingValue NVARCHAR(MAX),
    @SettingType NVARCHAR(50),
    @Category NVARCHAR(100),
    @Description NVARCHAR(500) = NULL,
    @IsEditable BIT = 1,
    @UpdatedByUserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    IF EXISTS (SELECT 1 FROM SystemSettings WHERE SettingKey = @SettingKey)
    BEGIN
        UPDATE SystemSettings
        SET 
            SettingValue = @SettingValue,
            UpdatedByUserId = @UpdatedByUserId,
            UpdatedAt = GETUTCDATE()
        WHERE SettingKey = @SettingKey AND IsEditable = 1;
        
        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR('Setting is not editable', 16, 1);
            RETURN;
        END
    END
    ELSE
    BEGIN
        INSERT INTO SystemSettings (
            SettingKey,
            SettingValue,
            SettingType,
            Category,
            Description,
            IsEditable,
            UpdatedByUserId,
            CreatedAt,
            UpdatedAt
        ) VALUES (
            @SettingKey,
            @SettingValue,
            @SettingType,
            @Category,
            @Description,
            @IsEditable,
            @UpdatedByUserId,
            GETUTCDATE(),
            GETUTCDATE()
        );
    END
    
    SELECT * FROM SystemSettings WHERE SettingKey = @SettingKey;
END
GO

-- =============================================
-- Stored Procedures - File Attachments
-- =============================================

-- Create Attachment
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_CreateFileAttachment')
    DROP PROCEDURE sp_CreateFileAttachment;
GO

CREATE PROCEDURE sp_CreateFileAttachment
    @FileName NVARCHAR(500),
    @FileSize BIGINT,
    @FileType NVARCHAR(100),
    @FilePath NVARCHAR(1000),
    @FileUrl NVARCHAR(1000) = NULL,
    @EntityType NVARCHAR(100),
    @EntityId INT,
    @UploadedByUserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO FileAttachments (
        FileName,
        FileSize,
        FileType,
        FilePath,
        FileUrl,
        EntityType,
        EntityId,
        UploadedByUserId,
        CreatedAt
    ) VALUES (
        @FileName,
        @FileSize,
        @FileType,
        @FilePath,
        @FileUrl,
        @EntityType,
        @EntityId,
        @UploadedByUserId,
        GETUTCDATE()
    );
    
    SELECT * FROM FileAttachments WHERE AttachmentId = SCOPE_IDENTITY();
END
GO

-- Get Attachments
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetFileAttachments')
    DROP PROCEDURE sp_GetFileAttachments;
GO

CREATE PROCEDURE sp_GetFileAttachments
    @EntityType NVARCHAR(100),
    @EntityId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        fa.AttachmentId,
        fa.FileName,
        fa.FileSize,
        fa.FileType,
        fa.FilePath,
        fa.FileUrl,
        fa.EntityType,
        fa.EntityId,
        fa.UploadedByUserId,
        u.Username AS UploadedByUsername,
        u.FullName AS UploadedByFullName,
        fa.CreatedAt
    FROM FileAttachments fa
    LEFT JOIN Users u ON fa.UploadedByUserId = u.UserId
    WHERE fa.EntityType = @EntityType
        AND fa.EntityId = @EntityId
    ORDER BY fa.CreatedAt DESC;
END
GO

-- Delete Attachment
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_DeleteFileAttachment')
    DROP PROCEDURE sp_DeleteFileAttachment;
GO

CREATE PROCEDURE sp_DeleteFileAttachment
    @AttachmentId INT,
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check if user owns the attachment or is admin
    DECLARE @IsOwner BIT = 0;
    DECLARE @IsAdmin BIT = 0;
    
    SELECT @IsOwner = 1 FROM FileAttachments WHERE AttachmentId = @AttachmentId AND UploadedByUserId = @UserId;
    SELECT @IsAdmin = 1 FROM Users WHERE UserId = @UserId AND Role = 'admin';
    
    IF @IsOwner = 1 OR @IsAdmin = 1
    BEGIN
        DELETE FROM FileAttachments WHERE AttachmentId = @AttachmentId;
        SELECT 1 AS Success;
    END
    ELSE
    BEGIN
        RAISERROR('Unauthorized to delete this attachment', 16, 1);
    END
END
GO

-- =============================================
-- Stored Procedures - Activity Feed
-- =============================================

-- Create Activity
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_CreateActivity')
    DROP PROCEDURE sp_CreateActivity;
GO

CREATE PROCEDURE sp_CreateActivity
    @UserId INT,
    @ActivityType NVARCHAR(100),
    @ActivityText NVARCHAR(MAX),
    @EntityType NVARCHAR(100) = NULL,
    @EntityId INT = NULL,
    @Metadata NVARCHAR(MAX) = NULL,
    @IsPublic BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO ActivityFeed (
        UserId,
        ActivityType,
        ActivityText,
        EntityType,
        EntityId,
        Metadata,
        IsPublic,
        CreatedAt
    ) VALUES (
        @UserId,
        @ActivityType,
        @ActivityText,
        @EntityType,
        @EntityId,
        @Metadata,
        @IsPublic,
        GETUTCDATE()
    );
    
    SELECT SCOPE_IDENTITY() AS ActivityId;
END
GO

-- Get Activity Feed
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetActivityFeed')
    DROP PROCEDURE sp_GetActivityFeed;
GO

CREATE PROCEDURE sp_GetActivityFeed
    @UserId INT = NULL,
    @EntityType NVARCHAR(100) = NULL,
    @EntityId INT = NULL,
    @MaxResults INT = 50
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT TOP (@MaxResults)
        af.ActivityId,
        af.UserId,
        u.Username,
        u.FullName,
        af.ActivityType,
        af.ActivityText,
        af.EntityType,
        af.EntityId,
        af.Metadata,
        af.IsPublic,
        af.CreatedAt
    FROM ActivityFeed af
    LEFT JOIN Users u ON af.UserId = u.UserId
    WHERE 
        (@UserId IS NULL OR af.UserId = @UserId)
        AND (@EntityType IS NULL OR af.EntityType = @EntityType)
        AND (@EntityId IS NULL OR af.EntityId = @EntityId)
        AND af.IsPublic = 1
    ORDER BY af.CreatedAt DESC;
END
GO

-- =============================================
-- Stored Procedures - Tags
-- =============================================

-- Get All Tags
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetAllTags')
    DROP PROCEDURE sp_GetAllTags;
GO

CREATE PROCEDURE sp_GetAllTags
    @Category NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        TagId,
        TagName,
        TagColor,
        Category,
        UsageCount,
        CreatedByUserId,
        CreatedAt
    FROM Tags
    WHERE @Category IS NULL OR Category = @Category
    ORDER BY UsageCount DESC, TagName;
END
GO

-- Create Tag
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_CreateTag')
    DROP PROCEDURE sp_CreateTag;
GO

CREATE PROCEDURE sp_CreateTag
    @TagName NVARCHAR(100),
    @TagColor NVARCHAR(20) = NULL,
    @Category NVARCHAR(100) = NULL,
    @CreatedByUserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    IF EXISTS (SELECT 1 FROM Tags WHERE TagName = @TagName)
    BEGIN
        SELECT * FROM Tags WHERE TagName = @TagName;
        RETURN;
    END
    
    INSERT INTO Tags (
        TagName,
        TagColor,
        Category,
        UsageCount,
        CreatedByUserId,
        CreatedAt
    ) VALUES (
        @TagName,
        @TagColor,
        @Category,
        0,
        @CreatedByUserId,
        GETUTCDATE()
    );
    
    SELECT * FROM Tags WHERE TagId = SCOPE_IDENTITY();
END
GO

-- Add Tag to Ticket
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_AddTagToTicket')
    DROP PROCEDURE sp_AddTagToTicket;
GO

CREATE PROCEDURE sp_AddTagToTicket
    @TicketId INT,
    @TagId INT,
    @AddedByUserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    IF EXISTS (SELECT 1 FROM TicketTags WHERE TicketId = @TicketId AND TagId = @TagId)
    BEGIN
        SELECT 0 AS Success, 'Tag already added to ticket' AS Message;
        RETURN;
    END
    
    INSERT INTO TicketTags (TicketId, TagId, AddedByUserId, CreatedAt)
    VALUES (@TicketId, @TagId, @AddedByUserId, GETUTCDATE());
    
    UPDATE Tags SET UsageCount = UsageCount + 1 WHERE TagId = @TagId;
    
    SELECT 1 AS Success, 'Tag added successfully' AS Message;
END
GO

-- Remove Tag from Ticket
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_RemoveTagFromTicket')
    DROP PROCEDURE sp_RemoveTagFromTicket;
GO

CREATE PROCEDURE sp_RemoveTagFromTicket
    @TicketId INT,
    @TagId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM TicketTags WHERE TicketId = @TicketId AND TagId = @TagId;
    
    IF @@ROWCOUNT > 0
    BEGIN
        UPDATE Tags SET UsageCount = UsageCount - 1 WHERE TagId = @TagId AND UsageCount > 0;
        SELECT 1 AS Success;
    END
    ELSE
    BEGIN
        SELECT 0 AS Success;
    END
END
GO

-- Get Ticket Tags
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetTicketTags')
    DROP PROCEDURE sp_GetTicketTags;
GO

CREATE PROCEDURE sp_GetTicketTags
    @TicketId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        t.TagId,
        t.TagName,
        t.TagColor,
        t.Category,
        tt.AddedByUserId,
        tt.CreatedAt
    FROM TicketTags tt
    INNER JOIN Tags t ON tt.TagId = t.TagId
    WHERE tt.TicketId = @TicketId
    ORDER BY tt.CreatedAt;
END
GO

PRINT 'Phase 10: Audit Logs, Settings & Advanced Features - Database setup completed successfully!';
GO
