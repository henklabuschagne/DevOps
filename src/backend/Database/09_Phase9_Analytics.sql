-- =============================================
-- Phase 9: Dashboard & Analytics System
-- Database Tables and Stored Procedures
-- =============================================

USE DevOpsTicketSystem;
GO

-- =============================================
-- Table: DashboardWidgets
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'DashboardWidgets')
BEGIN
    CREATE TABLE DashboardWidgets (
        WidgetId INT PRIMARY KEY IDENTITY(1,1),
        UserId INT NOT NULL,
        WidgetType NVARCHAR(100) NOT NULL, -- ticket_stats, team_performance, recent_activity, etc.
        WidgetTitle NVARCHAR(200) NOT NULL,
        Configuration NVARCHAR(MAX), -- JSON configuration
        Position INT NOT NULL DEFAULT 0,
        Size NVARCHAR(50) DEFAULT 'medium', -- small, medium, large
        IsVisible BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_DashboardWidgets_User FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE
    );

    CREATE INDEX IX_DashboardWidgets_UserId ON DashboardWidgets(UserId);
    CREATE INDEX IX_DashboardWidgets_Position ON DashboardWidgets(Position);
    
    PRINT 'Table DashboardWidgets created successfully!';
END
GO

-- =============================================
-- Table: Reports
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Reports')
BEGIN
    CREATE TABLE Reports (
        ReportId INT PRIMARY KEY IDENTITY(1,1),
        ReportName NVARCHAR(200) NOT NULL,
        ReportType NVARCHAR(100) NOT NULL, -- ticket_summary, team_performance, client_report, etc.
        Description NVARCHAR(MAX),
        Parameters NVARCHAR(MAX), -- JSON parameters
        Schedule NVARCHAR(50), -- once, daily, weekly, monthly
        ScheduleConfig NVARCHAR(MAX), -- JSON schedule configuration
        Recipients NVARCHAR(MAX), -- JSON array of user IDs or emails
        Format NVARCHAR(50) DEFAULT 'pdf', -- pdf, excel, json
        IsActive BIT NOT NULL DEFAULT 1,
        LastRunAt DATETIME2,
        NextRunAt DATETIME2,
        CreatedByUserId INT,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_Reports_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES Users(UserId)
    );

    CREATE INDEX IX_Reports_ReportType ON Reports(ReportType);
    CREATE INDEX IX_Reports_IsActive ON Reports(IsActive);
    CREATE INDEX IX_Reports_NextRunAt ON Reports(NextRunAt);
    
    PRINT 'Table Reports created successfully!';
END
GO

-- =============================================
-- Table: ReportExecutions
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ReportExecutions')
BEGIN
    CREATE TABLE ReportExecutions (
        ExecutionId INT PRIMARY KEY IDENTITY(1,1),
        ReportId INT NOT NULL,
        ExecutedByUserId INT,
        Status NVARCHAR(50) NOT NULL DEFAULT 'running', -- running, completed, failed
        StartedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CompletedAt DATETIME2,
        ExecutionTime INT, -- milliseconds
        ResultData NVARCHAR(MAX), -- JSON result data
        FilePath NVARCHAR(500),
        ErrorMessage NVARCHAR(MAX),
        CONSTRAINT FK_ReportExecutions_Report FOREIGN KEY (ReportId) REFERENCES Reports(ReportId) ON DELETE CASCADE,
        CONSTRAINT FK_ReportExecutions_User FOREIGN KEY (ExecutedByUserId) REFERENCES Users(UserId)
    );

    CREATE INDEX IX_ReportExecutions_ReportId ON ReportExecutions(ReportId);
    CREATE INDEX IX_ReportExecutions_Status ON ReportExecutions(Status);
    CREATE INDEX IX_ReportExecutions_StartedAt ON ReportExecutions(StartedAt DESC);
    
    PRINT 'Table ReportExecutions created successfully!';
END
GO

-- =============================================
-- Stored Procedures - Dashboard Analytics
-- =============================================

-- Get Dashboard Overview
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetDashboardOverview')
    DROP PROCEDURE sp_GetDashboardOverview;
GO

CREATE PROCEDURE sp_GetDashboardOverview
    @UserId INT,
    @UserRole NVARCHAR(50),
    @StartDate DATETIME2 = NULL,
    @EndDate DATETIME2 = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @StartDate IS NULL
        SET @StartDate = DATEADD(DAY, -30, GETUTCDATE());
    
    IF @EndDate IS NULL
        SET @EndDate = GETUTCDATE();
    
    -- Total Tickets
    DECLARE @TotalTickets INT;
    DECLARE @OpenTickets INT;
    DECLARE @InProgressTickets INT;
    DECLARE @ResolvedTickets INT;
    DECLARE @ClosedTickets INT;
    DECLARE @OverdueTickets INT;
    
    SELECT 
        @TotalTickets = COUNT(*),
        @OpenTickets = SUM(CASE WHEN Status = 'open' THEN 1 ELSE 0 END),
        @InProgressTickets = SUM(CASE WHEN Status = 'in_progress' THEN 1 ELSE 0 END),
        @ResolvedTickets = SUM(CASE WHEN Status = 'resolved' THEN 1 ELSE 0 END),
        @ClosedTickets = SUM(CASE WHEN Status = 'closed' THEN 1 ELSE 0 END),
        @OverdueTickets = SUM(CASE WHEN DueDate < GETUTCDATE() AND Status NOT IN ('resolved', 'closed') THEN 1 ELSE 0 END)
    FROM Tickets
    WHERE 
        CreatedAt BETWEEN @StartDate AND @EndDate
        AND (@UserRole = 'admin' OR AssignedToUserId = @UserId OR CreatedByUserId = @UserId);
    
    -- Avg Resolution Time
    DECLARE @AvgResolutionTimeHours DECIMAL(10,2);
    SELECT @AvgResolutionTimeHours = AVG(DATEDIFF(HOUR, CreatedAt, ResolvedAt))
    FROM Tickets
    WHERE 
        ResolvedAt IS NOT NULL
        AND CreatedAt BETWEEN @StartDate AND @EndDate
        AND (@UserRole = 'admin' OR AssignedToUserId = @UserId OR CreatedByUserId = @UserId);
    
    -- Ticket Trends (last 7 days)
    DECLARE @TicketTrends TABLE (Date DATE, CreatedCount INT, ResolvedCount INT);
    INSERT INTO @TicketTrends
    SELECT 
        CAST(CreatedAt AS DATE) AS Date,
        COUNT(*) AS CreatedCount,
        SUM(CASE WHEN ResolvedAt IS NOT NULL AND CAST(ResolvedAt AS DATE) = CAST(CreatedAt AS DATE) THEN 1 ELSE 0 END) AS ResolvedCount
    FROM Tickets
    WHERE 
        CreatedAt >= DATEADD(DAY, -7, GETUTCDATE())
        AND (@UserRole = 'admin' OR AssignedToUserId = @UserId OR CreatedByUserId = @UserId)
    GROUP BY CAST(CreatedAt AS DATE)
    ORDER BY Date DESC;
    
    -- Priority Distribution
    DECLARE @PriorityDistribution TABLE (Priority NVARCHAR(20), Count INT);
    INSERT INTO @PriorityDistribution
    SELECT Priority, COUNT(*) AS Count
    FROM Tickets
    WHERE 
        CreatedAt BETWEEN @StartDate AND @EndDate
        AND (@UserRole = 'admin' OR AssignedToUserId = @UserId OR CreatedByUserId = @UserId)
    GROUP BY Priority;
    
    -- Return results
    SELECT 
        @TotalTickets AS TotalTickets,
        @OpenTickets AS OpenTickets,
        @InProgressTickets AS InProgressTickets,
        @ResolvedTickets AS ResolvedTickets,
        @ClosedTickets AS ClosedTickets,
        @OverdueTickets AS OverdueTickets,
        @AvgResolutionTimeHours AS AvgResolutionTimeHours;
    
    -- Return trends
    SELECT * FROM @TicketTrends;
    
    -- Return priority distribution
    SELECT * FROM @PriorityDistribution;
END
GO

-- Get Ticket Statistics by Status
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetTicketStatsByStatus')
    DROP PROCEDURE sp_GetTicketStatsByStatus;
GO

CREATE PROCEDURE sp_GetTicketStatsByStatus
    @StartDate DATETIME2 = NULL,
    @EndDate DATETIME2 = NULL,
    @ClientId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @StartDate IS NULL
        SET @StartDate = DATEADD(DAY, -30, GETUTCDATE());
    
    IF @EndDate IS NULL
        SET @EndDate = GETUTCDATE();
    
    SELECT 
        Status,
        COUNT(*) AS Count,
        AVG(DATEDIFF(HOUR, CreatedAt, COALESCE(ResolvedAt, GETUTCDATE()))) AS AvgAgeHours,
        SUM(CASE WHEN Priority = 'critical' THEN 1 ELSE 0 END) AS CriticalCount,
        SUM(CASE WHEN Priority = 'high' THEN 1 ELSE 0 END) AS HighCount,
        SUM(CASE WHEN Priority = 'medium' THEN 1 ELSE 0 END) AS MediumCount,
        SUM(CASE WHEN Priority = 'low' THEN 1 ELSE 0 END) AS LowCount
    FROM Tickets
    WHERE 
        CreatedAt BETWEEN @StartDate AND @EndDate
        AND (@ClientId IS NULL OR ClientId = @ClientId)
    GROUP BY Status
    ORDER BY 
        CASE Status
            WHEN 'open' THEN 1
            WHEN 'in_progress' THEN 2
            WHEN 'resolved' THEN 3
            WHEN 'closed' THEN 4
            ELSE 5
        END;
END
GO

-- Get Team Performance Metrics
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetTeamPerformanceMetrics')
    DROP PROCEDURE sp_GetTeamPerformanceMetrics;
GO

CREATE PROCEDURE sp_GetTeamPerformanceMetrics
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
        tm.MemberId,
        u.UserId,
        u.Username,
        u.FullName,
        tm.CurrentCapacity,
        tm.MaxCapacity,
        tm.TotalAssignedTickets,
        tm.CompletedTicketsCount,
        CAST(ROUND(CAST(tm.CompletedTicketsCount AS FLOAT) / NULLIF(tm.TotalAssignedTickets, 0) * 100, 2) AS DECIMAL(5,2)) AS CompletionRate,
        tm.AvgResolutionTimeHours,
        COUNT(DISTINCT t.TicketId) AS CurrentActiveTickets,
        SUM(CASE WHEN t.Priority = 'critical' THEN 1 ELSE 0 END) AS CriticalTickets,
        AVG(CASE WHEN t.ResolvedAt IS NOT NULL THEN DATEDIFF(HOUR, t.CreatedAt, t.ResolvedAt) END) AS PeriodAvgResolutionHours
    FROM TeamMembers tm
    INNER JOIN Users u ON tm.UserId = u.UserId
    LEFT JOIN Tickets t ON t.AssignedToUserId = u.UserId 
        AND t.CreatedAt BETWEEN @StartDate AND @EndDate
    WHERE tm.IsActive = 1
    GROUP BY 
        tm.MemberId, u.UserId, u.Username, u.FullName,
        tm.CurrentCapacity, tm.MaxCapacity, tm.TotalAssignedTickets,
        tm.CompletedTicketsCount, tm.AvgResolutionTimeHours
    ORDER BY tm.CompletedTicketsCount DESC;
END
GO

-- Get Client Activity Summary
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetClientActivitySummary')
    DROP PROCEDURE sp_GetClientActivitySummary;
GO

CREATE PROCEDURE sp_GetClientActivitySummary
    @StartDate DATETIME2 = NULL,
    @EndDate DATETIME2 = NULL,
    @TopN INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @StartDate IS NULL
        SET @StartDate = DATEADD(DAY, -30, GETUTCDATE());
    
    IF @EndDate IS NULL
        SET @EndDate = GETUTCDATE();
    
    SELECT TOP (@TopN)
        c.ClientId,
        c.ClientName,
        c.IsActive,
        COUNT(t.TicketId) AS TotalTickets,
        SUM(CASE WHEN t.Status = 'open' THEN 1 ELSE 0 END) AS OpenTickets,
        SUM(CASE WHEN t.Status IN ('resolved', 'closed') THEN 1 ELSE 0 END) AS ResolvedTickets,
        AVG(CASE WHEN t.ResolvedAt IS NOT NULL THEN DATEDIFF(HOUR, t.CreatedAt, t.ResolvedAt) END) AS AvgResolutionHours,
        MAX(t.CreatedAt) AS LastTicketDate
    FROM Clients c
    LEFT JOIN Tickets t ON c.ClientId = t.ClientId
        AND t.CreatedAt BETWEEN @StartDate AND @EndDate
    WHERE c.IsActive = 1
    GROUP BY c.ClientId, c.ClientName, c.IsActive
    ORDER BY TotalTickets DESC;
END
GO

-- Get Ticket Type Distribution
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetTicketTypeDistribution')
    DROP PROCEDURE sp_GetTicketTypeDistribution;
GO

CREATE PROCEDURE sp_GetTicketTypeDistribution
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
        tt.TypeId,
        tt.TypeName,
        tt.Category,
        COUNT(t.TicketId) AS TotalTickets,
        AVG(CASE WHEN t.ResolvedAt IS NOT NULL THEN DATEDIFF(HOUR, t.CreatedAt, t.ResolvedAt) END) AS AvgResolutionHours,
        SUM(CASE WHEN t.Status IN ('resolved', 'closed') THEN 1 ELSE 0 END) AS ResolvedCount,
        CAST(ROUND(
            CAST(SUM(CASE WHEN t.Status IN ('resolved', 'closed') THEN 1 ELSE 0 END) AS FLOAT) 
            / NULLIF(COUNT(t.TicketId), 0) * 100, 2
        ) AS DECIMAL(5,2)) AS ResolutionRate
    FROM TicketTypes tt
    LEFT JOIN Tickets t ON tt.TypeId = t.TypeId
        AND t.CreatedAt BETWEEN @StartDate AND @EndDate
    WHERE tt.IsActive = 1
    GROUP BY tt.TypeId, tt.TypeName, tt.Category
    ORDER BY TotalTickets DESC;
END
GO

-- Get SLA Compliance Report
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetSLAComplianceReport')
    DROP PROCEDURE sp_GetSLAComplianceReport;
GO

CREATE PROCEDURE sp_GetSLAComplianceReport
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
        t.Priority,
        COUNT(*) AS TotalTickets,
        SUM(CASE WHEN t.DueDate IS NOT NULL AND t.ResolvedAt IS NOT NULL AND t.ResolvedAt <= t.DueDate THEN 1 ELSE 0 END) AS OnTimeResolutions,
        SUM(CASE WHEN t.DueDate IS NOT NULL AND t.ResolvedAt IS NOT NULL AND t.ResolvedAt > t.DueDate THEN 1 ELSE 0 END) AS LateResolutions,
        SUM(CASE WHEN t.DueDate IS NOT NULL AND t.DueDate < GETUTCDATE() AND t.Status NOT IN ('resolved', 'closed') THEN 1 ELSE 0 END) AS CurrentlyOverdue,
        CAST(ROUND(
            CAST(SUM(CASE WHEN t.DueDate IS NOT NULL AND t.ResolvedAt IS NOT NULL AND t.ResolvedAt <= t.DueDate THEN 1 ELSE 0 END) AS FLOAT)
            / NULLIF(SUM(CASE WHEN t.DueDate IS NOT NULL AND t.ResolvedAt IS NOT NULL THEN 1 ELSE 0 END), 0) * 100, 2
        ) AS DECIMAL(5,2)) AS ComplianceRate
    FROM Tickets t
    WHERE t.CreatedAt BETWEEN @StartDate AND @EndDate
    GROUP BY t.Priority
    ORDER BY 
        CASE t.Priority
            WHEN 'critical' THEN 1
            WHEN 'high' THEN 2
            WHEN 'medium' THEN 3
            WHEN 'low' THEN 4
        END;
END
GO

-- Get Time-Based Analytics
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetTimeBasedAnalytics')
    DROP PROCEDURE sp_GetTimeBasedAnalytics;
GO

CREATE PROCEDURE sp_GetTimeBasedAnalytics
    @StartDate DATETIME2 = NULL,
    @EndDate DATETIME2 = NULL,
    @Granularity NVARCHAR(20) = 'day' -- day, week, month
AS
BEGIN
    SET NOCOUNT ON;
    
    IF @StartDate IS NULL
        SET @StartDate = DATEADD(DAY, -30, GETUTCDATE());
    
    IF @EndDate IS NULL
        SET @EndDate = GETUTCDATE();
    
    IF @Granularity = 'day'
    BEGIN
        SELECT 
            CAST(CreatedAt AS DATE) AS Period,
            COUNT(*) AS TicketsCreated,
            SUM(CASE WHEN ResolvedAt IS NOT NULL AND CAST(ResolvedAt AS DATE) = CAST(CreatedAt AS DATE) THEN 1 ELSE 0 END) AS TicketsResolved,
            AVG(CASE WHEN Priority = 'critical' THEN 1.0 ELSE 0.0 END) * 100 AS CriticalPercentage
        FROM Tickets
        WHERE CreatedAt BETWEEN @StartDate AND @EndDate
        GROUP BY CAST(CreatedAt AS DATE)
        ORDER BY Period;
    END
    ELSE IF @Granularity = 'week'
    BEGIN
        SELECT 
            DATEPART(YEAR, CreatedAt) AS Year,
            DATEPART(WEEK, CreatedAt) AS Week,
            COUNT(*) AS TicketsCreated,
            SUM(CASE WHEN ResolvedAt IS NOT NULL THEN 1 ELSE 0 END) AS TicketsResolved,
            AVG(CASE WHEN Priority = 'critical' THEN 1.0 ELSE 0.0 END) * 100 AS CriticalPercentage
        FROM Tickets
        WHERE CreatedAt BETWEEN @StartDate AND @EndDate
        GROUP BY DATEPART(YEAR, CreatedAt), DATEPART(WEEK, CreatedAt)
        ORDER BY Year, Week;
    END
    ELSE IF @Granularity = 'month'
    BEGIN
        SELECT 
            DATEPART(YEAR, CreatedAt) AS Year,
            DATEPART(MONTH, CreatedAt) AS Month,
            COUNT(*) AS TicketsCreated,
            SUM(CASE WHEN ResolvedAt IS NOT NULL THEN 1 ELSE 0 END) AS TicketsResolved,
            AVG(CASE WHEN Priority = 'critical' THEN 1.0 ELSE 0.0 END) * 100 AS CriticalPercentage
        FROM Tickets
        WHERE CreatedAt BETWEEN @StartDate AND @EndDate
        GROUP BY DATEPART(YEAR, CreatedAt), DATEPART(MONTH, CreatedAt)
        ORDER BY Year, Month;
    END
END
GO

-- Get User Activity Analytics
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetUserActivityAnalytics')
    DROP PROCEDURE sp_GetUserActivityAnalytics;
GO

CREATE PROCEDURE sp_GetUserActivityAnalytics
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
        u.UserId,
        u.Username,
        u.FullName,
        u.Role,
        COUNT(DISTINCT t.TicketId) AS TicketsHandled,
        COUNT(DISTINCT CASE WHEN t.CreatedByUserId = u.UserId THEN t.TicketId END) AS TicketsCreated,
        COUNT(DISTINCT CASE WHEN t.AssignedToUserId = u.UserId THEN t.TicketId END) AS TicketsAssigned,
        COUNT(DISTINCT tc.CommentId) AS CommentsAdded,
        COUNT(DISTINCT al.LogId) AS AuditActions,
        MAX(COALESCE(t.UpdatedAt, al.CreatedAt)) AS LastActivityDate
    FROM Users u
    LEFT JOIN Tickets t ON (u.UserId = t.CreatedByUserId OR u.UserId = t.AssignedToUserId)
        AND t.CreatedAt BETWEEN @StartDate AND @EndDate
    LEFT JOIN TicketComments tc ON u.UserId = tc.UserId
        AND tc.CreatedAt BETWEEN @StartDate AND @EndDate
    LEFT JOIN AuditLogs al ON u.UserId = al.UserId
        AND al.CreatedAt BETWEEN @StartDate AND @EndDate
    WHERE 
        u.IsActive = 1
        AND (@UserId IS NULL OR u.UserId = @UserId)
    GROUP BY u.UserId, u.Username, u.FullName, u.Role
    ORDER BY TicketsHandled DESC;
END
GO

-- =============================================
-- Dashboard Widgets Management
-- =============================================

-- Get User Widgets
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetUserDashboardWidgets')
    DROP PROCEDURE sp_GetUserDashboardWidgets;
GO

CREATE PROCEDURE sp_GetUserDashboardWidgets
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        WidgetId,
        UserId,
        WidgetType,
        WidgetTitle,
        Configuration,
        Position,
        Size,
        IsVisible,
        CreatedAt,
        UpdatedAt
    FROM DashboardWidgets
    WHERE UserId = @UserId
    ORDER BY Position;
END
GO

-- Create Widget
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_CreateDashboardWidget')
    DROP PROCEDURE sp_CreateDashboardWidget;
GO

CREATE PROCEDURE sp_CreateDashboardWidget
    @UserId INT,
    @WidgetType NVARCHAR(100),
    @WidgetTitle NVARCHAR(200),
    @Configuration NVARCHAR(MAX) = NULL,
    @Position INT = 0,
    @Size NVARCHAR(50) = 'medium',
    @IsVisible BIT = 1,
    @WidgetId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO DashboardWidgets (
        UserId,
        WidgetType,
        WidgetTitle,
        Configuration,
        Position,
        Size,
        IsVisible,
        CreatedAt,
        UpdatedAt
    ) VALUES (
        @UserId,
        @WidgetType,
        @WidgetTitle,
        @Configuration,
        @Position,
        @Size,
        @IsVisible,
        GETUTCDATE(),
        GETUTCDATE()
    );
    
    SET @WidgetId = SCOPE_IDENTITY();
    
    SELECT * FROM DashboardWidgets WHERE WidgetId = @WidgetId;
END
GO

-- Update Widget
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpdateDashboardWidget')
    DROP PROCEDURE sp_UpdateDashboardWidget;
GO

CREATE PROCEDURE sp_UpdateDashboardWidget
    @WidgetId INT,
    @UserId INT,
    @WidgetTitle NVARCHAR(200) = NULL,
    @Configuration NVARCHAR(MAX) = NULL,
    @Position INT = NULL,
    @Size NVARCHAR(50) = NULL,
    @IsVisible BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE DashboardWidgets
    SET 
        WidgetTitle = COALESCE(@WidgetTitle, WidgetTitle),
        Configuration = CASE WHEN @Configuration IS NOT NULL THEN @Configuration ELSE Configuration END,
        Position = COALESCE(@Position, Position),
        Size = COALESCE(@Size, Size),
        IsVisible = COALESCE(@IsVisible, IsVisible),
        UpdatedAt = GETUTCDATE()
    WHERE WidgetId = @WidgetId AND UserId = @UserId;
    
    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('Widget not found or unauthorized', 16, 1);
        RETURN;
    END
    
    SELECT * FROM DashboardWidgets WHERE WidgetId = @WidgetId;
END
GO

-- Delete Widget
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_DeleteDashboardWidget')
    DROP PROCEDURE sp_DeleteDashboardWidget;
GO

CREATE PROCEDURE sp_DeleteDashboardWidget
    @WidgetId INT,
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM DashboardWidgets
    WHERE WidgetId = @WidgetId AND UserId = @UserId;
    
    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('Widget not found or unauthorized', 16, 1);
        RETURN;
    END
    
    SELECT 1 AS Success;
END
GO

PRINT 'Phase 9: Dashboard & Analytics System - Database setup completed successfully!';
GO
