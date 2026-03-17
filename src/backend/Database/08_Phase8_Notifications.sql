-- =============================================
-- Phase 8: Notifications & Alerts System
-- Database Tables and Stored Procedures
-- =============================================

USE DevOpsTicketSystem;
GO

-- =============================================
-- Table: NotificationTemplates
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'NotificationTemplates')
BEGIN
    CREATE TABLE NotificationTemplates (
        TemplateId INT PRIMARY KEY IDENTITY(1,1),
        TemplateName NVARCHAR(200) NOT NULL,
        TemplateCode NVARCHAR(100) UNIQUE NOT NULL,
        EventType NVARCHAR(100) NOT NULL, -- ticket_created, ticket_assigned, ticket_updated, etc.
        Subject NVARCHAR(500),
        EmailBody NVARCHAR(MAX),
        InAppBody NVARCHAR(MAX),
        SMSBody NVARCHAR(500),
        IsActive BIT NOT NULL DEFAULT 1,
        Priority NVARCHAR(20) DEFAULT 'normal', -- low, normal, high, urgent
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
    );

    CREATE INDEX IX_NotificationTemplates_TemplateCode ON NotificationTemplates(TemplateCode);
    CREATE INDEX IX_NotificationTemplates_EventType ON NotificationTemplates(EventType);
    CREATE INDEX IX_NotificationTemplates_IsActive ON NotificationTemplates(IsActive);
    
    PRINT 'Table NotificationTemplates created successfully!';
END
GO

-- =============================================
-- Table: NotificationRules
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'NotificationRules')
BEGIN
    CREATE TABLE NotificationRules (
        RuleId INT PRIMARY KEY IDENTITY(1,1),
        RuleName NVARCHAR(200) NOT NULL,
        EventType NVARCHAR(100) NOT NULL,
        Conditions NVARCHAR(MAX), -- JSON conditions for triggering
        RecipientType NVARCHAR(50) NOT NULL, -- assigned_user, team, role, specific_users, watchers
        RecipientValue NVARCHAR(MAX), -- JSON array of user IDs, role names, etc.
        Channels NVARCHAR(200), -- Comma-separated: email, in_app, sms
        TemplateId INT,
        IsActive BIT NOT NULL DEFAULT 1,
        Priority INT NOT NULL DEFAULT 0,
        CreatedByUserId INT,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_NotificationRules_Template FOREIGN KEY (TemplateId) REFERENCES NotificationTemplates(TemplateId),
        CONSTRAINT FK_NotificationRules_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES Users(UserId)
    );

    CREATE INDEX IX_NotificationRules_EventType ON NotificationRules(EventType);
    CREATE INDEX IX_NotificationRules_IsActive ON NotificationRules(IsActive);
    CREATE INDEX IX_NotificationRules_Priority ON NotificationRules(Priority DESC);
    
    PRINT 'Table NotificationRules created successfully!';
END
GO

-- =============================================
-- Table: Notifications
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Notifications')
BEGIN
    CREATE TABLE Notifications (
        NotificationId INT PRIMARY KEY IDENTITY(1,1),
        UserId INT NOT NULL,
        Title NVARCHAR(500) NOT NULL,
        Message NVARCHAR(MAX) NOT NULL,
        NotificationType NVARCHAR(50) NOT NULL, -- info, success, warning, error, ticket, assignment
        Channel NVARCHAR(20) NOT NULL, -- in_app, email, sms
        Priority NVARCHAR(20) DEFAULT 'normal',
        RelatedEntityType NVARCHAR(50), -- Ticket, User, Team, etc.
        RelatedEntityId INT,
        ActionUrl NVARCHAR(500),
        IsRead BIT NOT NULL DEFAULT 0,
        ReadAt DATETIME2,
        IsDismissed BIT NOT NULL DEFAULT 0,
        DismissedAt DATETIME2,
        DeliveryStatus NVARCHAR(50) DEFAULT 'pending', -- pending, sent, failed, bounced
        DeliveryAttempts INT DEFAULT 0,
        LastDeliveryAttempt DATETIME2,
        ErrorMessage NVARCHAR(MAX),
        Metadata NVARCHAR(MAX), -- JSON for additional data
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_Notifications_User FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE
    );

    CREATE INDEX IX_Notifications_UserId ON Notifications(UserId);
    CREATE INDEX IX_Notifications_IsRead ON Notifications(IsRead);
    CREATE INDEX IX_Notifications_CreatedAt ON Notifications(CreatedAt DESC);
    CREATE INDEX IX_Notifications_NotificationType ON Notifications(NotificationType);
    CREATE INDEX IX_Notifications_Channel ON Notifications(Channel);
    CREATE INDEX IX_Notifications_DeliveryStatus ON Notifications(DeliveryStatus);
    
    PRINT 'Table Notifications created successfully!';
END
GO

-- =============================================
-- Table: UserNotificationPreferences
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'UserNotificationPreferences')
BEGIN
    CREATE TABLE UserNotificationPreferences (
        PreferenceId INT PRIMARY KEY IDENTITY(1,1),
        UserId INT NOT NULL,
        EventType NVARCHAR(100) NOT NULL,
        EmailEnabled BIT NOT NULL DEFAULT 1,
        InAppEnabled BIT NOT NULL DEFAULT 1,
        SMSEnabled BIT NOT NULL DEFAULT 0,
        Frequency NVARCHAR(50) DEFAULT 'immediate', -- immediate, hourly, daily, weekly
        QuietHoursStart TIME,
        QuietHoursEnd TIME,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_UserNotificationPreferences_User FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE,
        CONSTRAINT UQ_UserNotificationPreferences UNIQUE (UserId, EventType)
    );

    CREATE INDEX IX_UserNotificationPreferences_UserId ON UserNotificationPreferences(UserId);
    CREATE INDEX IX_UserNotificationPreferences_EventType ON UserNotificationPreferences(EventType);
    
    PRINT 'Table UserNotificationPreferences created successfully!';
END
GO

-- =============================================
-- Table: TicketWatchers
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TicketWatchers')
BEGIN
    CREATE TABLE TicketWatchers (
        WatcherId INT PRIMARY KEY IDENTITY(1,1),
        TicketId INT NOT NULL,
        UserId INT NOT NULL,
        WatchedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_TicketWatchers_Ticket FOREIGN KEY (TicketId) REFERENCES Tickets(TicketId) ON DELETE CASCADE,
        CONSTRAINT FK_TicketWatchers_User FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE,
        CONSTRAINT UQ_TicketWatchers UNIQUE (TicketId, UserId)
    );

    CREATE INDEX IX_TicketWatchers_TicketId ON TicketWatchers(TicketId);
    CREATE INDEX IX_TicketWatchers_UserId ON TicketWatchers(UserId);
    
    PRINT 'Table TicketWatchers created successfully!';
END
GO

-- =============================================
-- Table: NotificationQueue
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'NotificationQueue')
BEGIN
    CREATE TABLE NotificationQueue (
        QueueId INT PRIMARY KEY IDENTITY(1,1),
        NotificationId INT NOT NULL,
        ScheduledFor DATETIME2 NOT NULL,
        ProcessedAt DATETIME2,
        Status NVARCHAR(50) DEFAULT 'pending', -- pending, processing, completed, failed
        Retries INT DEFAULT 0,
        MaxRetries INT DEFAULT 3,
        CONSTRAINT FK_NotificationQueue_Notification FOREIGN KEY (NotificationId) REFERENCES Notifications(NotificationId) ON DELETE CASCADE
    );

    CREATE INDEX IX_NotificationQueue_ScheduledFor ON NotificationQueue(ScheduledFor);
    CREATE INDEX IX_NotificationQueue_Status ON NotificationQueue(Status);
    
    PRINT 'Table NotificationQueue created successfully!';
END
GO

-- =============================================
-- Stored Procedures
-- =============================================

-- Get User Notifications
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetUserNotifications')
    DROP PROCEDURE sp_GetUserNotifications;
GO

CREATE PROCEDURE sp_GetUserNotifications
    @UserId INT,
    @IsRead BIT = NULL,
    @NotificationType NVARCHAR(50) = NULL,
    @MaxResults INT = 50
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT TOP (@MaxResults)
        NotificationId,
        UserId,
        Title,
        Message,
        NotificationType,
        Channel,
        Priority,
        RelatedEntityType,
        RelatedEntityId,
        ActionUrl,
        IsRead,
        ReadAt,
        IsDismissed,
        DismissedAt,
        DeliveryStatus,
        Metadata,
        CreatedAt
    FROM Notifications
    WHERE 
        UserId = @UserId
        AND (@IsRead IS NULL OR IsRead = @IsRead)
        AND (@NotificationType IS NULL OR NotificationType = @NotificationType)
        AND IsDismissed = 0
    ORDER BY CreatedAt DESC;
END
GO

-- Get Unread Count
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetUnreadNotificationCount')
    DROP PROCEDURE sp_GetUnreadNotificationCount;
GO

CREATE PROCEDURE sp_GetUnreadNotificationCount
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT COUNT(*) AS UnreadCount
    FROM Notifications
    WHERE UserId = @UserId
        AND IsRead = 0
        AND IsDismissed = 0;
END
GO

-- Create Notification
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_CreateNotification')
    DROP PROCEDURE sp_CreateNotification;
GO

CREATE PROCEDURE sp_CreateNotification
    @UserId INT,
    @Title NVARCHAR(500),
    @Message NVARCHAR(MAX),
    @NotificationType NVARCHAR(50),
    @Channel NVARCHAR(20) = 'in_app',
    @Priority NVARCHAR(20) = 'normal',
    @RelatedEntityType NVARCHAR(50) = NULL,
    @RelatedEntityId INT = NULL,
    @ActionUrl NVARCHAR(500) = NULL,
    @Metadata NVARCHAR(MAX) = NULL,
    @NotificationId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO Notifications (
        UserId,
        Title,
        Message,
        NotificationType,
        Channel,
        Priority,
        RelatedEntityType,
        RelatedEntityId,
        ActionUrl,
        IsRead,
        IsDismissed,
        DeliveryStatus,
        DeliveryAttempts,
        Metadata,
        CreatedAt
    ) VALUES (
        @UserId,
        @Title,
        @Message,
        @NotificationType,
        @Channel,
        @Priority,
        @RelatedEntityType,
        @RelatedEntityId,
        @ActionUrl,
        0,
        0,
        'pending',
        0,
        @Metadata,
        GETUTCDATE()
    );
    
    SET @NotificationId = SCOPE_IDENTITY();
    
    SELECT * FROM Notifications WHERE NotificationId = @NotificationId;
END
GO

-- Mark as Read
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_MarkNotificationAsRead')
    DROP PROCEDURE sp_MarkNotificationAsRead;
GO

CREATE PROCEDURE sp_MarkNotificationAsRead
    @NotificationId INT,
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE Notifications
    SET IsRead = 1,
        ReadAt = GETUTCDATE()
    WHERE NotificationId = @NotificationId
        AND UserId = @UserId;
    
    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('Notification not found or unauthorized', 16, 1);
        RETURN;
    END
    
    SELECT 1 AS Success;
END
GO

-- Mark All as Read
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_MarkAllNotificationsAsRead')
    DROP PROCEDURE sp_MarkAllNotificationsAsRead;
GO

CREATE PROCEDURE sp_MarkAllNotificationsAsRead
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE Notifications
    SET IsRead = 1,
        ReadAt = GETUTCDATE()
    WHERE UserId = @UserId
        AND IsRead = 0;
    
    SELECT @@ROWCOUNT AS UpdatedCount;
END
GO

-- Dismiss Notification
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_DismissNotification')
    DROP PROCEDURE sp_DismissNotification;
GO

CREATE PROCEDURE sp_DismissNotification
    @NotificationId INT,
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE Notifications
    SET IsDismissed = 1,
        DismissedAt = GETUTCDATE()
    WHERE NotificationId = @NotificationId
        AND UserId = @UserId;
    
    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('Notification not found or unauthorized', 16, 1);
        RETURN;
    END
    
    SELECT 1 AS Success;
END
GO

-- Get User Notification Preferences
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetUserNotificationPreferences')
    DROP PROCEDURE sp_GetUserNotificationPreferences;
GO

CREATE PROCEDURE sp_GetUserNotificationPreferences
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        PreferenceId,
        UserId,
        EventType,
        EmailEnabled,
        InAppEnabled,
        SMSEnabled,
        Frequency,
        QuietHoursStart,
        QuietHoursEnd,
        CreatedAt,
        UpdatedAt
    FROM UserNotificationPreferences
    WHERE UserId = @UserId
    ORDER BY EventType;
END
GO

-- Upsert User Notification Preference
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpsertNotificationPreference')
    DROP PROCEDURE sp_UpsertNotificationPreference;
GO

CREATE PROCEDURE sp_UpsertNotificationPreference
    @UserId INT,
    @EventType NVARCHAR(100),
    @EmailEnabled BIT = 1,
    @InAppEnabled BIT = 1,
    @SMSEnabled BIT = 0,
    @Frequency NVARCHAR(50) = 'immediate',
    @QuietHoursStart TIME = NULL,
    @QuietHoursEnd TIME = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF EXISTS (SELECT 1 FROM UserNotificationPreferences WHERE UserId = @UserId AND EventType = @EventType)
    BEGIN
        UPDATE UserNotificationPreferences
        SET 
            EmailEnabled = @EmailEnabled,
            InAppEnabled = @InAppEnabled,
            SMSEnabled = @SMSEnabled,
            Frequency = @Frequency,
            QuietHoursStart = @QuietHoursStart,
            QuietHoursEnd = @QuietHoursEnd,
            UpdatedAt = GETUTCDATE()
        WHERE UserId = @UserId AND EventType = @EventType;
    END
    ELSE
    BEGIN
        INSERT INTO UserNotificationPreferences (
            UserId,
            EventType,
            EmailEnabled,
            InAppEnabled,
            SMSEnabled,
            Frequency,
            QuietHoursStart,
            QuietHoursEnd,
            CreatedAt,
            UpdatedAt
        ) VALUES (
            @UserId,
            @EventType,
            @EmailEnabled,
            @InAppEnabled,
            @SMSEnabled,
            @Frequency,
            @QuietHoursStart,
            @QuietHoursEnd,
            GETUTCDATE(),
            GETUTCDATE()
        );
    END
    
    SELECT * FROM UserNotificationPreferences 
    WHERE UserId = @UserId AND EventType = @EventType;
END
GO

-- Add Ticket Watcher
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_AddTicketWatcher')
    DROP PROCEDURE sp_AddTicketWatcher;
GO

CREATE PROCEDURE sp_AddTicketWatcher
    @TicketId INT,
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM TicketWatchers WHERE TicketId = @TicketId AND UserId = @UserId)
        BEGIN
            SELECT 0 AS Success, 'Already watching this ticket' AS Message;
            RETURN;
        END
        
        INSERT INTO TicketWatchers (TicketId, UserId, WatchedAt)
        VALUES (@TicketId, @UserId, GETUTCDATE());
        
        SELECT 1 AS Success, 'Added as watcher' AS Message;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Remove Ticket Watcher
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_RemoveTicketWatcher')
    DROP PROCEDURE sp_RemoveTicketWatcher;
GO

CREATE PROCEDURE sp_RemoveTicketWatcher
    @TicketId INT,
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM TicketWatchers
    WHERE TicketId = @TicketId AND UserId = @UserId;
    
    IF @@ROWCOUNT = 0
    BEGIN
        SELECT 0 AS Success, 'Not watching this ticket' AS Message;
    END
    ELSE
    BEGIN
        SELECT 1 AS Success, 'Removed as watcher' AS Message;
    END
END
GO

-- Get Ticket Watchers
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetTicketWatchers')
    DROP PROCEDURE sp_GetTicketWatchers;
GO

CREATE PROCEDURE sp_GetTicketWatchers
    @TicketId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        tw.WatcherId,
        tw.TicketId,
        tw.UserId,
        u.Username,
        u.FullName,
        u.Email,
        tw.WatchedAt
    FROM TicketWatchers tw
    INNER JOIN Users u ON tw.UserId = u.UserId
    WHERE tw.TicketId = @TicketId
    ORDER BY tw.WatchedAt DESC;
END
GO

-- Update Delivery Status
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpdateNotificationDeliveryStatus')
    DROP PROCEDURE sp_UpdateNotificationDeliveryStatus;
GO

CREATE PROCEDURE sp_UpdateNotificationDeliveryStatus
    @NotificationId INT,
    @DeliveryStatus NVARCHAR(50),
    @ErrorMessage NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE Notifications
    SET 
        DeliveryStatus = @DeliveryStatus,
        DeliveryAttempts = DeliveryAttempts + 1,
        LastDeliveryAttempt = GETUTCDATE(),
        ErrorMessage = @ErrorMessage
    WHERE NotificationId = @NotificationId;
END
GO

-- Get Notification Statistics
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetNotificationStatistics')
    DROP PROCEDURE sp_GetNotificationStatistics;
GO

CREATE PROCEDURE sp_GetNotificationStatistics
    @UserId INT = NULL,
    @StartDate DATETIME2 = NULL,
    @EndDate DATETIME2 = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @StartDate IS NULL
        SET @StartDate = DATEADD(DAY, -30, GETUTCDATE());
    
    IF @EndDate IS NULL
        SET @EndDate = GETUTCDATE();
    
    SELECT 
        COUNT(*) AS TotalNotifications,
        SUM(CASE WHEN IsRead = 1 THEN 1 ELSE 0 END) AS ReadCount,
        SUM(CASE WHEN IsRead = 0 THEN 1 ELSE 0 END) AS UnreadCount,
        SUM(CASE WHEN IsDismissed = 1 THEN 1 ELSE 0 END) AS DismissedCount,
        COUNT(DISTINCT NotificationType) AS UniqueTypes,
        AVG(CASE WHEN IsRead = 1 THEN DATEDIFF(MINUTE, CreatedAt, ReadAt) END) AS AvgReadTimeMinutes,
        SUM(CASE WHEN DeliveryStatus = 'sent' THEN 1 ELSE 0 END) AS DeliveredCount,
        SUM(CASE WHEN DeliveryStatus = 'failed' THEN 1 ELSE 0 END) AS FailedCount
    FROM Notifications
    WHERE 
        (@UserId IS NULL OR UserId = @UserId)
        AND CreatedAt BETWEEN @StartDate AND @EndDate;
END
GO

-- Get Notifications by Type
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetNotificationsByType')
    DROP PROCEDURE sp_GetNotificationsByType;
GO

CREATE PROCEDURE sp_GetNotificationsByType
    @StartDate DATETIME2 = NULL,
    @EndDate DATETIME2 = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @StartDate IS NULL
        SET @StartDate = DATEADD(DAY, -30, GETUTCDATE());
    
    IF @EndDate IS NULL
        SET @EndDate = GETUTCDATE();
    
    SELECT 
        NotificationType,
        COUNT(*) AS TotalCount,
        SUM(CASE WHEN IsRead = 1 THEN 1 ELSE 0 END) AS ReadCount,
        SUM(CASE WHEN DeliveryStatus = 'sent' THEN 1 ELSE 0 END) AS DeliveredCount,
        AVG(CASE WHEN IsRead = 1 THEN DATEDIFF(MINUTE, CreatedAt, ReadAt) END) AS AvgReadTimeMinutes
    FROM Notifications
    WHERE CreatedAt BETWEEN @StartDate AND @EndDate
    GROUP BY NotificationType
    ORDER BY TotalCount DESC;
END
GO

PRINT 'Phase 8: Notifications & Alerts System - Database setup completed successfully!';
GO
