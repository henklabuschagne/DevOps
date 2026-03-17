-- =============================================
-- Phase 6: Team Assignment & Rotation System
-- Database Tables and Stored Procedures
-- =============================================

USE DevOpsTicketSystem;
GO

-- =============================================
-- Table: Teams
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Teams')
BEGIN
    CREATE TABLE Teams (
        TeamId INT PRIMARY KEY IDENTITY(1,1),
        TeamName NVARCHAR(200) NOT NULL,
        TeamCode NVARCHAR(50) UNIQUE NOT NULL,
        Description NVARCHAR(MAX),
        TeamLeadUserId INT,
        IsActive BIT NOT NULL DEFAULT 1,
        MaxConcurrentTickets INT DEFAULT 10,
        WorkingHoursStart TIME,
        WorkingHoursEnd TIME,
        TimeZone NVARCHAR(100),
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_Teams_TeamLead FOREIGN KEY (TeamLeadUserId) REFERENCES Users(UserId)
    );

    CREATE INDEX IX_Teams_TeamCode ON Teams(TeamCode);
    CREATE INDEX IX_Teams_IsActive ON Teams(IsActive);
    
    PRINT 'Table Teams created successfully!';
END
GO

-- =============================================
-- Table: TeamMembers
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TeamMembers')
BEGIN
    CREATE TABLE TeamMembers (
        TeamMemberId INT PRIMARY KEY IDENTITY(1,1),
        TeamId INT NOT NULL,
        UserId INT NOT NULL,
        Role NVARCHAR(50) DEFAULT 'member', -- lead, member, backup
        JoinedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        LeftAt DATETIME2,
        IsActive BIT NOT NULL DEFAULT 1,
        MaxConcurrentTickets INT DEFAULT 5,
        SkillLevel NVARCHAR(50), -- junior, mid, senior, expert
        Specializations NVARCHAR(MAX), -- JSON array of specialization areas
        CONSTRAINT FK_TeamMembers_Team FOREIGN KEY (TeamId) REFERENCES Teams(TeamId) ON DELETE CASCADE,
        CONSTRAINT FK_TeamMembers_User FOREIGN KEY (UserId) REFERENCES Users(UserId),
        CONSTRAINT UQ_TeamMembers_TeamUser UNIQUE (TeamId, UserId)
    );

    CREATE INDEX IX_TeamMembers_TeamId ON TeamMembers(TeamId);
    CREATE INDEX IX_TeamMembers_UserId ON TeamMembers(UserId);
    CREATE INDEX IX_TeamMembers_IsActive ON TeamMembers(IsActive);
    
    PRINT 'Table TeamMembers created successfully!';
END
GO

-- =============================================
-- Table: RotationSchedules
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'RotationSchedules')
BEGIN
    CREATE TABLE RotationSchedules (
        ScheduleId INT PRIMARY KEY IDENTITY(1,1),
        TeamId INT NOT NULL,
        ScheduleName NVARCHAR(200) NOT NULL,
        RotationType NVARCHAR(50) NOT NULL, -- daily, weekly, monthly, custom
        StartDate DATE NOT NULL,
        EndDate DATE,
        RotationOrder NVARCHAR(MAX), -- JSON array of user IDs in rotation order
        CurrentRotationIndex INT DEFAULT 0,
        IsActive BIT NOT NULL DEFAULT 1,
        AutoAdvance BIT NOT NULL DEFAULT 1, -- Automatically advance to next person
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_RotationSchedules_Team FOREIGN KEY (TeamId) REFERENCES Teams(TeamId) ON DELETE CASCADE
    );

    CREATE INDEX IX_RotationSchedules_TeamId ON RotationSchedules(TeamId);
    CREATE INDEX IX_RotationSchedules_IsActive ON RotationSchedules(IsActive);
    
    PRINT 'Table RotationSchedules created successfully!';
END
GO

-- =============================================
-- Table: UserAvailability
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'UserAvailability')
BEGIN
    CREATE TABLE UserAvailability (
        AvailabilityId INT PRIMARY KEY IDENTITY(1,1),
        UserId INT NOT NULL,
        AvailabilityType NVARCHAR(50) NOT NULL, -- available, busy, pto, sick, training
        StartDateTime DATETIME2 NOT NULL,
        EndDateTime DATETIME2 NOT NULL,
        Reason NVARCHAR(500),
        IsRecurring BIT NOT NULL DEFAULT 0,
        RecurrencePattern NVARCHAR(MAX), -- JSON for recurring patterns
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_UserAvailability_User FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE
    );

    CREATE INDEX IX_UserAvailability_UserId ON UserAvailability(UserId);
    CREATE INDEX IX_UserAvailability_StartDateTime ON UserAvailability(StartDateTime);
    CREATE INDEX IX_UserAvailability_EndDateTime ON UserAvailability(EndDateTime);
    
    PRINT 'Table UserAvailability created successfully!';
END
GO

-- =============================================
-- Table: AssignmentRules
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AssignmentRules')
BEGIN
    CREATE TABLE AssignmentRules (
        RuleId INT PRIMARY KEY IDENTITY(1,1),
        RuleName NVARCHAR(200) NOT NULL,
        TeamId INT,
        TicketTypeId INT,
        Priority NVARCHAR(20),
        AssignmentMethod NVARCHAR(50) NOT NULL, -- round-robin, load-balanced, skill-based, rotation
        SkillRequirements NVARCHAR(MAX), -- JSON array of required skills
        ScheduleId INT,
        IsActive BIT NOT NULL DEFAULT 1,
        RuleOrder INT NOT NULL DEFAULT 0,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_AssignmentRules_Team FOREIGN KEY (TeamId) REFERENCES Teams(TeamId),
        CONSTRAINT FK_AssignmentRules_TicketType FOREIGN KEY (TicketTypeId) REFERENCES TicketTypes(TicketTypeId),
        CONSTRAINT FK_AssignmentRules_Schedule FOREIGN KEY (ScheduleId) REFERENCES RotationSchedules(ScheduleId)
    );

    CREATE INDEX IX_AssignmentRules_TeamId ON AssignmentRules(TeamId);
    CREATE INDEX IX_AssignmentRules_IsActive ON AssignmentRules(IsActive);
    CREATE INDEX IX_AssignmentRules_RuleOrder ON AssignmentRules(RuleOrder);
    
    PRINT 'Table AssignmentRules created successfully!';
END
GO

-- =============================================
-- Table: AssignmentHistory
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'AssignmentHistory')
BEGIN
    CREATE TABLE AssignmentHistory (
        HistoryId INT PRIMARY KEY IDENTITY(1,1),
        TicketId INT NOT NULL,
        FromUserId INT,
        ToUserId INT NOT NULL,
        AssignmentMethod NVARCHAR(100),
        RuleId INT,
        AssignedByUserId INT NOT NULL,
        Reason NVARCHAR(500),
        AssignedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_AssignmentHistory_Ticket FOREIGN KEY (TicketId) REFERENCES Tickets(TicketId) ON DELETE CASCADE,
        CONSTRAINT FK_AssignmentHistory_FromUser FOREIGN KEY (FromUserId) REFERENCES Users(UserId),
        CONSTRAINT FK_AssignmentHistory_ToUser FOREIGN KEY (ToUserId) REFERENCES Users(UserId),
        CONSTRAINT FK_AssignmentHistory_Rule FOREIGN KEY (RuleId) REFERENCES AssignmentRules(RuleId),
        CONSTRAINT FK_AssignmentHistory_AssignedBy FOREIGN KEY (AssignedByUserId) REFERENCES Users(UserId)
    );

    CREATE INDEX IX_AssignmentHistory_TicketId ON AssignmentHistory(TicketId);
    CREATE INDEX IX_AssignmentHistory_ToUserId ON AssignmentHistory(ToUserId);
    CREATE INDEX IX_AssignmentHistory_AssignedAt ON AssignmentHistory(AssignedAt DESC);
    
    PRINT 'Table AssignmentHistory created successfully!';
END
GO

-- =============================================
-- Stored Procedures
-- =============================================

-- Get All Teams
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetAllTeams')
    DROP PROCEDURE sp_GetAllTeams;
GO

CREATE PROCEDURE sp_GetAllTeams
    @IncludeInactive BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        t.TeamId,
        t.TeamName,
        t.TeamCode,
        t.Description,
        t.TeamLeadUserId,
        lead.Username AS TeamLeadUsername,
        lead.FullName AS TeamLeadFullName,
        t.IsActive,
        t.MaxConcurrentTickets,
        t.WorkingHoursStart,
        t.WorkingHoursEnd,
        t.TimeZone,
        t.CreatedAt,
        t.UpdatedAt,
        (SELECT COUNT(*) FROM TeamMembers WHERE TeamId = t.TeamId AND IsActive = 1) AS MemberCount,
        (SELECT COUNT(*) FROM Tickets WHERE AssignedToUserId IN 
            (SELECT UserId FROM TeamMembers WHERE TeamId = t.TeamId AND IsActive = 1)
            AND Status NOT IN ('closed', 'resolved', 'cancelled')) AS ActiveTicketCount
    FROM Teams t
    LEFT JOIN Users lead ON t.TeamLeadUserId = lead.UserId
    WHERE t.IsActive = 1 OR @IncludeInactive = 1
    ORDER BY t.TeamName;
END
GO

-- Get Team by ID
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetTeamById')
    DROP PROCEDURE sp_GetTeamById;
GO

CREATE PROCEDURE sp_GetTeamById
    @TeamId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        t.TeamId,
        t.TeamName,
        t.TeamCode,
        t.Description,
        t.TeamLeadUserId,
        lead.Username AS TeamLeadUsername,
        lead.FullName AS TeamLeadFullName,
        t.IsActive,
        t.MaxConcurrentTickets,
        t.WorkingHoursStart,
        t.WorkingHoursEnd,
        t.TimeZone,
        t.CreatedAt,
        t.UpdatedAt
    FROM Teams t
    LEFT JOIN Users lead ON t.TeamLeadUserId = lead.UserId
    WHERE t.TeamId = @TeamId;
END
GO

-- Create Team
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_CreateTeam')
    DROP PROCEDURE sp_CreateTeam;
GO

CREATE PROCEDURE sp_CreateTeam
    @TeamName NVARCHAR(200),
    @TeamCode NVARCHAR(50),
    @Description NVARCHAR(MAX) = NULL,
    @TeamLeadUserId INT = NULL,
    @IsActive BIT = 1,
    @MaxConcurrentTickets INT = 10,
    @WorkingHoursStart TIME = NULL,
    @WorkingHoursEnd TIME = NULL,
    @TimeZone NVARCHAR(100) = NULL,
    @TeamId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM Teams WHERE TeamCode = @TeamCode)
        BEGIN
            RAISERROR('Team code already exists', 16, 1);
            RETURN;
        END
        
        INSERT INTO Teams (
            TeamName,
            TeamCode,
            Description,
            TeamLeadUserId,
            IsActive,
            MaxConcurrentTickets,
            WorkingHoursStart,
            WorkingHoursEnd,
            TimeZone,
            CreatedAt,
            UpdatedAt
        ) VALUES (
            @TeamName,
            @TeamCode,
            @Description,
            @TeamLeadUserId,
            @IsActive,
            @MaxConcurrentTickets,
            @WorkingHoursStart,
            @WorkingHoursEnd,
            @TimeZone,
            GETUTCDATE(),
            GETUTCDATE()
        );
        
        SET @TeamId = SCOPE_IDENTITY();
        
        EXEC sp_GetTeamById @TeamId;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Update Team
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpdateTeam')
    DROP PROCEDURE sp_UpdateTeam;
GO

CREATE PROCEDURE sp_UpdateTeam
    @TeamId INT,
    @TeamName NVARCHAR(200) = NULL,
    @TeamCode NVARCHAR(50) = NULL,
    @Description NVARCHAR(MAX) = NULL,
    @TeamLeadUserId INT = NULL,
    @IsActive BIT = NULL,
    @MaxConcurrentTickets INT = NULL,
    @WorkingHoursStart TIME = NULL,
    @WorkingHoursEnd TIME = NULL,
    @TimeZone NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        IF @TeamCode IS NOT NULL AND EXISTS (SELECT 1 FROM Teams WHERE TeamCode = @TeamCode AND TeamId != @TeamId)
        BEGIN
            RAISERROR('Team code already exists', 16, 1);
            RETURN;
        END
        
        UPDATE Teams
        SET 
            TeamName = COALESCE(@TeamName, TeamName),
            TeamCode = COALESCE(@TeamCode, TeamCode),
            Description = CASE WHEN @Description IS NOT NULL THEN @Description ELSE Description END,
            TeamLeadUserId = CASE WHEN @TeamLeadUserId IS NOT NULL THEN @TeamLeadUserId ELSE TeamLeadUserId END,
            IsActive = COALESCE(@IsActive, IsActive),
            MaxConcurrentTickets = COALESCE(@MaxConcurrentTickets, MaxConcurrentTickets),
            WorkingHoursStart = CASE WHEN @WorkingHoursStart IS NOT NULL THEN @WorkingHoursStart ELSE WorkingHoursStart END,
            WorkingHoursEnd = CASE WHEN @WorkingHoursEnd IS NOT NULL THEN @WorkingHoursEnd ELSE WorkingHoursEnd END,
            TimeZone = CASE WHEN @TimeZone IS NOT NULL THEN @TimeZone ELSE TimeZone END,
            UpdatedAt = GETUTCDATE()
        WHERE TeamId = @TeamId;
        
        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR('Team not found', 16, 1);
            RETURN;
        END
        
        EXEC sp_GetTeamById @TeamId;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Get Team Members
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetTeamMembers')
    DROP PROCEDURE sp_GetTeamMembers;
GO

CREATE PROCEDURE sp_GetTeamMembers
    @TeamId INT,
    @IncludeInactive BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        tm.TeamMemberId,
        tm.TeamId,
        tm.UserId,
        u.Username,
        u.FullName,
        u.Email,
        tm.Role,
        tm.JoinedAt,
        tm.LeftAt,
        tm.IsActive,
        tm.MaxConcurrentTickets,
        tm.SkillLevel,
        tm.Specializations,
        (SELECT COUNT(*) FROM Tickets WHERE AssignedToUserId = tm.UserId 
            AND Status NOT IN ('closed', 'resolved', 'cancelled')) AS CurrentTicketCount
    FROM TeamMembers tm
    INNER JOIN Users u ON tm.UserId = u.UserId
    WHERE tm.TeamId = @TeamId
        AND (tm.IsActive = 1 OR @IncludeInactive = 1)
    ORDER BY tm.Role DESC, u.FullName;
END
GO

-- Add Team Member
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_AddTeamMember')
    DROP PROCEDURE sp_AddTeamMember;
GO

CREATE PROCEDURE sp_AddTeamMember
    @TeamId INT,
    @UserId INT,
    @Role NVARCHAR(50) = 'member',
    @MaxConcurrentTickets INT = 5,
    @SkillLevel NVARCHAR(50) = NULL,
    @Specializations NVARCHAR(MAX) = NULL,
    @TeamMemberId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM TeamMembers WHERE TeamId = @TeamId AND UserId = @UserId AND IsActive = 1)
        BEGIN
            RAISERROR('User is already a member of this team', 16, 1);
            RETURN;
        END
        
        INSERT INTO TeamMembers (
            TeamId,
            UserId,
            Role,
            JoinedAt,
            IsActive,
            MaxConcurrentTickets,
            SkillLevel,
            Specializations
        ) VALUES (
            @TeamId,
            @UserId,
            @Role,
            GETUTCDATE(),
            1,
            @MaxConcurrentTickets,
            @SkillLevel,
            @Specializations
        );
        
        SET @TeamMemberId = SCOPE_IDENTITY();
        
        SELECT 
            tm.TeamMemberId,
            tm.TeamId,
            tm.UserId,
            u.Username,
            u.FullName,
            u.Email,
            tm.Role,
            tm.JoinedAt,
            tm.LeftAt,
            tm.IsActive,
            tm.MaxConcurrentTickets,
            tm.SkillLevel,
            tm.Specializations
        FROM TeamMembers tm
        INNER JOIN Users u ON tm.UserId = u.UserId
        WHERE tm.TeamMemberId = @TeamMemberId;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Remove Team Member
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_RemoveTeamMember')
    DROP PROCEDURE sp_RemoveTeamMember;
GO

CREATE PROCEDURE sp_RemoveTeamMember
    @TeamMemberId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE TeamMembers
    SET IsActive = 0,
        LeftAt = GETUTCDATE()
    WHERE TeamMemberId = @TeamMemberId;
    
    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('Team member not found', 16, 1);
        RETURN;
    END
    
    SELECT 1 AS Success;
END
GO

-- Get Best Available User for Assignment
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetBestAvailableUser')
    DROP PROCEDURE sp_GetBestAvailableUser;
GO

CREATE PROCEDURE sp_GetBestAvailableUser
    @TeamId INT = NULL,
    @TicketTypeId INT = NULL,
    @Priority NVARCHAR(20) = NULL,
    @RequiredSkills NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @Now DATETIME2 = GETUTCDATE();
    
    -- Get available users with their current load
    SELECT TOP 1
        u.UserId,
        u.Username,
        u.FullName,
        tm.MaxConcurrentTickets,
        COUNT(t.TicketId) AS CurrentTicketCount,
        tm.SkillLevel,
        -- Calculate availability score (lower is better)
        (CAST(COUNT(t.TicketId) AS FLOAT) / NULLIF(tm.MaxConcurrentTickets, 0)) AS LoadPercentage
    FROM Users u
    INNER JOIN TeamMembers tm ON u.UserId = tm.UserId
    LEFT JOIN Tickets t ON u.UserId = t.AssignedToUserId 
        AND t.Status NOT IN ('closed', 'resolved', 'cancelled')
    LEFT JOIN UserAvailability ua ON u.UserId = ua.UserId 
        AND ua.AvailabilityType != 'available'
        AND @Now BETWEEN ua.StartDateTime AND ua.EndDateTime
    WHERE 
        u.IsActive = 1
        AND tm.IsActive = 1
        AND (@TeamId IS NULL OR tm.TeamId = @TeamId)
        AND ua.AvailabilityId IS NULL -- User is available
        AND COUNT(t.TicketId) < tm.MaxConcurrentTickets -- Not at max capacity
    GROUP BY 
        u.UserId, 
        u.Username, 
        u.FullName, 
        tm.MaxConcurrentTickets,
        tm.SkillLevel
    ORDER BY 
        -- Prioritize by load percentage (ascending)
        (CAST(COUNT(t.TicketId) AS FLOAT) / NULLIF(tm.MaxConcurrentTickets, 0)) ASC,
        -- Then by skill level for high priority tickets
        CASE WHEN @Priority = 'critical' THEN 
            CASE tm.SkillLevel 
                WHEN 'expert' THEN 1 
                WHEN 'senior' THEN 2 
                WHEN 'mid' THEN 3 
                ELSE 4 
            END
        ELSE 5
        END,
        -- Finally by user ID for consistency
        u.UserId ASC;
END
GO

-- Get User Availability
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetUserAvailability')
    DROP PROCEDURE sp_GetUserAvailability;
GO

CREATE PROCEDURE sp_GetUserAvailability
    @UserId INT,
    @StartDate DATETIME2,
    @EndDate DATETIME2
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        AvailabilityId,
        UserId,
        AvailabilityType,
        StartDateTime,
        EndDateTime,
        Reason,
        IsRecurring,
        RecurrencePattern,
        CreatedAt
    FROM UserAvailability
    WHERE UserId = @UserId
        AND (
            (StartDateTime BETWEEN @StartDate AND @EndDate)
            OR (EndDateTime BETWEEN @StartDate AND @EndDate)
            OR (StartDateTime <= @StartDate AND EndDateTime >= @EndDate)
        )
    ORDER BY StartDateTime;
END
GO

-- Set User Availability
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_SetUserAvailability')
    DROP PROCEDURE sp_SetUserAvailability;
GO

CREATE PROCEDURE sp_SetUserAvailability
    @UserId INT,
    @AvailabilityType NVARCHAR(50),
    @StartDateTime DATETIME2,
    @EndDateTime DATETIME2,
    @Reason NVARCHAR(500) = NULL,
    @IsRecurring BIT = 0,
    @RecurrencePattern NVARCHAR(MAX) = NULL,
    @AvailabilityId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO UserAvailability (
        UserId,
        AvailabilityType,
        StartDateTime,
        EndDateTime,
        Reason,
        IsRecurring,
        RecurrencePattern,
        CreatedAt
    ) VALUES (
        @UserId,
        @AvailabilityType,
        @StartDateTime,
        @EndDateTime,
        @Reason,
        @IsRecurring,
        @RecurrencePattern,
        GETUTCDATE()
    );
    
    SET @AvailabilityId = SCOPE_IDENTITY();
    
    SELECT * FROM UserAvailability WHERE AvailabilityId = @AvailabilityId;
END
GO

-- Log Assignment
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_LogAssignment')
    DROP PROCEDURE sp_LogAssignment;
GO

CREATE PROCEDURE sp_LogAssignment
    @TicketId INT,
    @FromUserId INT = NULL,
    @ToUserId INT,
    @AssignmentMethod NVARCHAR(100),
    @RuleId INT = NULL,
    @AssignedByUserId INT,
    @Reason NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO AssignmentHistory (
        TicketId,
        FromUserId,
        ToUserId,
        AssignmentMethod,
        RuleId,
        AssignedByUserId,
        Reason,
        AssignedAt
    ) VALUES (
        @TicketId,
        @FromUserId,
        @ToUserId,
        @AssignmentMethod,
        @RuleId,
        @AssignedByUserId,
        @Reason,
        GETUTCDATE()
    );
END
GO

-- Get Team Statistics
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetTeamStatistics')
    DROP PROCEDURE sp_GetTeamStatistics;
GO

CREATE PROCEDURE sp_GetTeamStatistics
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        t.TeamId,
        t.TeamName,
        t.TeamCode,
        COUNT(DISTINCT tm.UserId) AS MemberCount,
        COUNT(DISTINCT CASE WHEN tk.Status NOT IN ('closed', 'resolved', 'cancelled') THEN tk.TicketId END) AS ActiveTickets,
        COUNT(DISTINCT CASE WHEN tk.Status = 'resolved' THEN tk.TicketId END) AS ResolvedTickets,
        AVG(CASE WHEN tk.ResolvedAt IS NOT NULL 
            THEN DATEDIFF(HOUR, tk.CreatedAt, tk.ResolvedAt) 
            END) AS AvgResolutionHours,
        SUM(tm.MaxConcurrentTickets) AS TotalCapacity,
        COUNT(DISTINCT CASE WHEN tk.Status NOT IN ('closed', 'resolved', 'cancelled') THEN tk.TicketId END) * 100.0 / 
            NULLIF(SUM(tm.MaxConcurrentTickets), 0) AS CapacityUtilization
    FROM Teams t
    LEFT JOIN TeamMembers tm ON t.TeamId = tm.TeamId AND tm.IsActive = 1
    LEFT JOIN Tickets tk ON tm.UserId = tk.AssignedToUserId
    WHERE t.IsActive = 1
    GROUP BY t.TeamId, t.TeamName, t.TeamCode
    ORDER BY t.TeamName;
END
GO

PRINT 'Phase 6: Team Assignment & Rotation System - Database setup completed successfully!';
GO
