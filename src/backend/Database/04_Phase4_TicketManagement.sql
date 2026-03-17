-- =============================================
-- Phase 4: Ticket Management
-- Database Tables and Stored Procedures
-- =============================================

USE DevOpsTicketSystem;
GO

-- =============================================
-- Table: Tickets
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Tickets')
BEGIN
    CREATE TABLE Tickets (
        TicketId INT PRIMARY KEY IDENTITY(1,1),
        TicketNumber NVARCHAR(50) UNIQUE NOT NULL,
        Title NVARCHAR(500) NOT NULL,
        Description NVARCHAR(MAX) NOT NULL,
        TicketTypeId INT,
        ClientId INT,
        Priority NVARCHAR(20) NOT NULL DEFAULT 'medium', -- low, medium, high, critical
        Status NVARCHAR(50) NOT NULL DEFAULT 'open', -- open, assigned, in-progress, pending, resolved, closed, cancelled
        AssignedToUserId INT,
        CreatedByUserId INT NOT NULL,
        ZohoDeskTicketId NVARCHAR(100),
        CustomFields NVARCHAR(MAX), -- JSON string for dynamic fields
        EstimatedHours DECIMAL(10,2),
        ActualHours DECIMAL(10,2),
        DueDate DATETIME2,
        ResolvedAt DATETIME2,
        ClosedAt DATETIME2,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_Tickets_Client FOREIGN KEY (ClientId) REFERENCES Clients(ClientId),
        CONSTRAINT FK_Tickets_AssignedTo FOREIGN KEY (AssignedToUserId) REFERENCES Users(UserId),
        CONSTRAINT FK_Tickets_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES Users(UserId)
    );

    CREATE INDEX IX_Tickets_TicketNumber ON Tickets(TicketNumber);
    CREATE INDEX IX_Tickets_Status ON Tickets(Status);
    CREATE INDEX IX_Tickets_Priority ON Tickets(Priority);
    CREATE INDEX IX_Tickets_AssignedTo ON Tickets(AssignedToUserId);
    CREATE INDEX IX_Tickets_CreatedBy ON Tickets(CreatedByUserId);
    CREATE INDEX IX_Tickets_ClientId ON Tickets(ClientId);
    CREATE INDEX IX_Tickets_CreatedAt ON Tickets(CreatedAt DESC);
    
    PRINT 'Table Tickets created successfully!';
END
GO

-- =============================================
-- Table: TicketComments
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TicketComments')
BEGIN
    CREATE TABLE TicketComments (
        CommentId INT PRIMARY KEY IDENTITY(1,1),
        TicketId INT NOT NULL,
        UserId INT NOT NULL,
        Comment NVARCHAR(MAX) NOT NULL,
        IsInternal BIT NOT NULL DEFAULT 0, -- Internal notes vs customer-visible
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_TicketComments_Ticket FOREIGN KEY (TicketId) REFERENCES Tickets(TicketId) ON DELETE CASCADE,
        CONSTRAINT FK_TicketComments_User FOREIGN KEY (UserId) REFERENCES Users(UserId)
    );

    CREATE INDEX IX_TicketComments_TicketId ON TicketComments(TicketId);
    CREATE INDEX IX_TicketComments_CreatedAt ON TicketComments(CreatedAt DESC);
    
    PRINT 'Table TicketComments created successfully!';
END
GO

-- =============================================
-- Table: TicketHistory
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TicketHistory')
BEGIN
    CREATE TABLE TicketHistory (
        HistoryId INT PRIMARY KEY IDENTITY(1,1),
        TicketId INT NOT NULL,
        UserId INT NOT NULL,
        Action NVARCHAR(100) NOT NULL, -- created, status_changed, assigned, updated, etc.
        FieldName NVARCHAR(100),
        OldValue NVARCHAR(MAX),
        NewValue NVARCHAR(MAX),
        Notes NVARCHAR(MAX),
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_TicketHistory_Ticket FOREIGN KEY (TicketId) REFERENCES Tickets(TicketId) ON DELETE CASCADE,
        CONSTRAINT FK_TicketHistory_User FOREIGN KEY (UserId) REFERENCES Users(UserId)
    );

    CREATE INDEX IX_TicketHistory_TicketId ON TicketHistory(TicketId);
    CREATE INDEX IX_TicketHistory_CreatedAt ON TicketHistory(CreatedAt DESC);
    
    PRINT 'Table TicketHistory created successfully!';
END
GO

-- =============================================
-- Table: TicketAttachments
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TicketAttachments')
BEGIN
    CREATE TABLE TicketAttachments (
        AttachmentId INT PRIMARY KEY IDENTITY(1,1),
        TicketId INT NOT NULL,
        FileName NVARCHAR(500) NOT NULL,
        FileSize BIGINT NOT NULL,
        FileType NVARCHAR(100),
        FileUrl NVARCHAR(MAX) NOT NULL, -- Storage URL or path
        UploadedByUserId INT NOT NULL,
        UploadedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_TicketAttachments_Ticket FOREIGN KEY (TicketId) REFERENCES Tickets(TicketId) ON DELETE CASCADE,
        CONSTRAINT FK_TicketAttachments_User FOREIGN KEY (UploadedByUserId) REFERENCES Users(UserId)
    );

    CREATE INDEX IX_TicketAttachments_TicketId ON TicketAttachments(TicketId);
    
    PRINT 'Table TicketAttachments created successfully!';
END
GO

-- =============================================
-- Stored Procedures
-- =============================================

-- Get All Tickets (with pagination and filtering)
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetAllTickets')
    DROP PROCEDURE sp_GetAllTickets;
GO

CREATE PROCEDURE sp_GetAllTickets
    @PageNumber INT = 1,
    @PageSize INT = 50,
    @SearchTerm NVARCHAR(255) = NULL,
    @Status NVARCHAR(50) = NULL,
    @Priority NVARCHAR(20) = NULL,
    @AssignedToUserId INT = NULL,
    @CreatedByUserId INT = NULL,
    @ClientId INT = NULL,
    @FromDate DATETIME2 = NULL,
    @ToDate DATETIME2 = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;
    
    SELECT 
        t.TicketId,
        t.TicketNumber,
        t.Title,
        t.Description,
        t.TicketTypeId,
        t.ClientId,
        c.ClientName,
        c.ClientCode,
        t.Priority,
        t.Status,
        t.AssignedToUserId,
        assignedUser.Username AS AssignedToUsername,
        assignedUser.FullName AS AssignedToFullName,
        t.CreatedByUserId,
        createdUser.Username AS CreatedByUsername,
        createdUser.FullName AS CreatedByFullName,
        t.ZohoDeskTicketId,
        t.CustomFields,
        t.EstimatedHours,
        t.ActualHours,
        t.DueDate,
        t.ResolvedAt,
        t.ClosedAt,
        t.CreatedAt,
        t.UpdatedAt,
        (SELECT COUNT(*) FROM TicketComments WHERE TicketId = t.TicketId) AS CommentCount,
        (SELECT COUNT(*) FROM TicketAttachments WHERE TicketId = t.TicketId) AS AttachmentCount
    FROM Tickets t
    LEFT JOIN Clients c ON t.ClientId = c.ClientId
    LEFT JOIN Users assignedUser ON t.AssignedToUserId = assignedUser.UserId
    LEFT JOIN Users createdUser ON t.CreatedByUserId = createdUser.UserId
    WHERE 
        (@Status IS NULL OR t.Status = @Status)
        AND (@Priority IS NULL OR t.Priority = @Priority)
        AND (@AssignedToUserId IS NULL OR t.AssignedToUserId = @AssignedToUserId)
        AND (@CreatedByUserId IS NULL OR t.CreatedByUserId = @CreatedByUserId)
        AND (@ClientId IS NULL OR t.ClientId = @ClientId)
        AND (@FromDate IS NULL OR t.CreatedAt >= @FromDate)
        AND (@ToDate IS NULL OR t.CreatedAt <= @ToDate)
        AND (
            @SearchTerm IS NULL 
            OR t.TicketNumber LIKE '%' + @SearchTerm + '%'
            OR t.Title LIKE '%' + @SearchTerm + '%'
            OR t.Description LIKE '%' + @SearchTerm + '%'
        )
    ORDER BY t.CreatedAt DESC
    OFFSET @Offset ROWS
    FETCH NEXT @PageSize ROWS ONLY;
    
    -- Return total count
    SELECT COUNT(*) AS TotalCount
    FROM Tickets t
    WHERE 
        (@Status IS NULL OR t.Status = @Status)
        AND (@Priority IS NULL OR t.Priority = @Priority)
        AND (@AssignedToUserId IS NULL OR t.AssignedToUserId = @AssignedToUserId)
        AND (@CreatedByUserId IS NULL OR t.CreatedByUserId = @CreatedByUserId)
        AND (@ClientId IS NULL OR t.ClientId = @ClientId)
        AND (@FromDate IS NULL OR t.CreatedAt >= @FromDate)
        AND (@ToDate IS NULL OR t.CreatedAt <= @ToDate)
        AND (
            @SearchTerm IS NULL 
            OR t.TicketNumber LIKE '%' + @SearchTerm + '%'
            OR t.Title LIKE '%' + @SearchTerm + '%'
            OR t.Description LIKE '%' + @SearchTerm + '%'
        );
END
GO

-- Get Ticket by ID
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetTicketById')
    DROP PROCEDURE sp_GetTicketById;
GO

CREATE PROCEDURE sp_GetTicketById
    @TicketId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        t.TicketId,
        t.TicketNumber,
        t.Title,
        t.Description,
        t.TicketTypeId,
        t.ClientId,
        c.ClientName,
        c.ClientCode,
        t.Priority,
        t.Status,
        t.AssignedToUserId,
        assignedUser.Username AS AssignedToUsername,
        assignedUser.FullName AS AssignedToFullName,
        assignedUser.Email AS AssignedToEmail,
        t.CreatedByUserId,
        createdUser.Username AS CreatedByUsername,
        createdUser.FullName AS CreatedByFullName,
        createdUser.Email AS CreatedByEmail,
        t.ZohoDeskTicketId,
        t.CustomFields,
        t.EstimatedHours,
        t.ActualHours,
        t.DueDate,
        t.ResolvedAt,
        t.ClosedAt,
        t.CreatedAt,
        t.UpdatedAt
    FROM Tickets t
    LEFT JOIN Clients c ON t.ClientId = c.ClientId
    LEFT JOIN Users assignedUser ON t.AssignedToUserId = assignedUser.UserId
    LEFT JOIN Users createdUser ON t.CreatedByUserId = createdUser.UserId
    WHERE t.TicketId = @TicketId;
END
GO

-- Get Ticket by Number
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetTicketByNumber')
    DROP PROCEDURE sp_GetTicketByNumber;
GO

CREATE PROCEDURE sp_GetTicketByNumber
    @TicketNumber NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        t.TicketId,
        t.TicketNumber,
        t.Title,
        t.Description,
        t.TicketTypeId,
        t.ClientId,
        c.ClientName,
        c.ClientCode,
        t.Priority,
        t.Status,
        t.AssignedToUserId,
        assignedUser.Username AS AssignedToUsername,
        assignedUser.FullName AS AssignedToFullName,
        t.CreatedByUserId,
        createdUser.Username AS CreatedByUsername,
        createdUser.FullName AS CreatedByFullName,
        t.ZohoDeskTicketId,
        t.CustomFields,
        t.EstimatedHours,
        t.ActualHours,
        t.DueDate,
        t.ResolvedAt,
        t.ClosedAt,
        t.CreatedAt,
        t.UpdatedAt
    FROM Tickets t
    LEFT JOIN Clients c ON t.ClientId = c.ClientId
    LEFT JOIN Users assignedUser ON t.AssignedToUserId = assignedUser.UserId
    LEFT JOIN Users createdUser ON t.CreatedByUserId = createdUser.UserId
    WHERE t.TicketNumber = @TicketNumber;
END
GO

-- Generate Ticket Number
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GenerateTicketNumber')
    DROP PROCEDURE sp_GenerateTicketNumber;
GO

CREATE PROCEDURE sp_GenerateTicketNumber
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @Year NVARCHAR(4) = CAST(YEAR(GETUTCDATE()) AS NVARCHAR(4));
    DECLARE @Month NVARCHAR(2) = RIGHT('0' + CAST(MONTH(GETUTCDATE()) AS NVARCHAR(2)), 2);
    DECLARE @Prefix NVARCHAR(10) = 'TKT-' + @Year + @Month + '-';
    
    DECLARE @LastNumber INT;
    
    SELECT @LastNumber = ISNULL(MAX(CAST(RIGHT(TicketNumber, 4) AS INT)), 0)
    FROM Tickets
    WHERE TicketNumber LIKE @Prefix + '%';
    
    DECLARE @NewNumber NVARCHAR(4) = RIGHT('0000' + CAST(@LastNumber + 1 AS NVARCHAR(4)), 4);
    DECLARE @TicketNumber NVARCHAR(50) = @Prefix + @NewNumber;
    
    SELECT @TicketNumber AS TicketNumber;
END
GO

-- Create Ticket
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_CreateTicket')
    DROP PROCEDURE sp_CreateTicket;
GO

CREATE PROCEDURE sp_CreateTicket
    @Title NVARCHAR(500),
    @Description NVARCHAR(MAX),
    @TicketTypeId INT = NULL,
    @ClientId INT = NULL,
    @Priority NVARCHAR(20) = 'medium',
    @AssignedToUserId INT = NULL,
    @CreatedByUserId INT,
    @CustomFields NVARCHAR(MAX) = NULL,
    @EstimatedHours DECIMAL(10,2) = NULL,
    @DueDate DATETIME2 = NULL,
    @TicketId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Generate ticket number
        DECLARE @TicketNumber NVARCHAR(50);
        EXEC sp_GenerateTicketNumber;
        SELECT @TicketNumber = TicketNumber FROM (
            EXEC sp_GenerateTicketNumber
        ) AS temp;
        
        -- Create the temp table to store the result
        CREATE TABLE #TempTicketNumber (TicketNumber NVARCHAR(50));
        INSERT INTO #TempTicketNumber EXEC sp_GenerateTicketNumber;
        SELECT @TicketNumber = TicketNumber FROM #TempTicketNumber;
        DROP TABLE #TempTicketNumber;
        
        -- Set initial status
        DECLARE @Status NVARCHAR(50) = CASE 
            WHEN @AssignedToUserId IS NOT NULL THEN 'assigned'
            ELSE 'open'
        END;
        
        INSERT INTO Tickets (
            TicketNumber,
            Title,
            Description,
            TicketTypeId,
            ClientId,
            Priority,
            Status,
            AssignedToUserId,
            CreatedByUserId,
            CustomFields,
            EstimatedHours,
            DueDate,
            CreatedAt,
            UpdatedAt
        ) VALUES (
            @TicketNumber,
            @Title,
            @Description,
            @TicketTypeId,
            @ClientId,
            @Priority,
            @Status,
            @AssignedToUserId,
            @CreatedByUserId,
            @CustomFields,
            @EstimatedHours,
            @DueDate,
            GETUTCDATE(),
            GETUTCDATE()
        );
        
        SET @TicketId = SCOPE_IDENTITY();
        
        -- Create history entry
        INSERT INTO TicketHistory (TicketId, UserId, Action, Notes, CreatedAt)
        VALUES (@TicketId, @CreatedByUserId, 'created', 'Ticket created', GETUTCDATE());
        
        IF @AssignedToUserId IS NOT NULL
        BEGIN
            INSERT INTO TicketHistory (TicketId, UserId, Action, FieldName, NewValue, CreatedAt)
            VALUES (@TicketId, @CreatedByUserId, 'assigned', 'AssignedToUserId', CAST(@AssignedToUserId AS NVARCHAR), GETUTCDATE());
        END
        
        COMMIT TRANSACTION;
        
        -- Return the created ticket
        EXEC sp_GetTicketById @TicketId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- Update Ticket
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpdateTicket')
    DROP PROCEDURE sp_UpdateTicket;
GO

CREATE PROCEDURE sp_UpdateTicket
    @TicketId INT,
    @Title NVARCHAR(500) = NULL,
    @Description NVARCHAR(MAX) = NULL,
    @TicketTypeId INT = NULL,
    @ClientId INT = NULL,
    @Priority NVARCHAR(20) = NULL,
    @Status NVARCHAR(50) = NULL,
    @AssignedToUserId INT = NULL,
    @CustomFields NVARCHAR(MAX) = NULL,
    @EstimatedHours DECIMAL(10,2) = NULL,
    @ActualHours DECIMAL(10,2) = NULL,
    @DueDate DATETIME2 = NULL,
    @ZohoDeskTicketId NVARCHAR(100) = NULL,
    @UpdatedByUserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Get old values for history
        DECLARE @OldStatus NVARCHAR(50);
        DECLARE @OldAssignedTo INT;
        DECLARE @OldPriority NVARCHAR(20);
        
        SELECT 
            @OldStatus = Status,
            @OldAssignedTo = AssignedToUserId,
            @OldPriority = Priority
        FROM Tickets
        WHERE TicketId = @TicketId;
        
        -- Update ticket
        UPDATE Tickets
        SET 
            Title = COALESCE(@Title, Title),
            Description = COALESCE(@Description, Description),
            TicketTypeId = COALESCE(@TicketTypeId, TicketTypeId),
            ClientId = COALESCE(@ClientId, ClientId),
            Priority = COALESCE(@Priority, Priority),
            Status = COALESCE(@Status, Status),
            AssignedToUserId = CASE WHEN @AssignedToUserId = -1 THEN NULL ELSE COALESCE(@AssignedToUserId, AssignedToUserId) END,
            CustomFields = COALESCE(@CustomFields, CustomFields),
            EstimatedHours = COALESCE(@EstimatedHours, EstimatedHours),
            ActualHours = COALESCE(@ActualHours, ActualHours),
            DueDate = COALESCE(@DueDate, DueDate),
            ZohoDeskTicketId = COALESCE(@ZohoDeskTicketId, ZohoDeskTicketId),
            ResolvedAt = CASE WHEN @Status = 'resolved' AND Status != 'resolved' THEN GETUTCDATE() ELSE ResolvedAt END,
            ClosedAt = CASE WHEN @Status = 'closed' AND Status != 'closed' THEN GETUTCDATE() ELSE ClosedAt END,
            UpdatedAt = GETUTCDATE()
        WHERE TicketId = @TicketId;
        
        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR('Ticket not found', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Create history entries for changes
        IF @Status IS NOT NULL AND @Status != @OldStatus
        BEGIN
            INSERT INTO TicketHistory (TicketId, UserId, Action, FieldName, OldValue, NewValue, CreatedAt)
            VALUES (@TicketId, @UpdatedByUserId, 'status_changed', 'Status', @OldStatus, @Status, GETUTCDATE());
        END
        
        IF @AssignedToUserId IS NOT NULL AND @AssignedToUserId != ISNULL(@OldAssignedTo, 0)
        BEGIN
            INSERT INTO TicketHistory (TicketId, UserId, Action, FieldName, OldValue, NewValue, CreatedAt)
            VALUES (@TicketId, @UpdatedByUserId, 'assigned', 'AssignedToUserId', 
                    CAST(@OldAssignedTo AS NVARCHAR), CAST(@AssignedToUserId AS NVARCHAR), GETUTCDATE());
        END
        
        IF @Priority IS NOT NULL AND @Priority != @OldPriority
        BEGIN
            INSERT INTO TicketHistory (TicketId, UserId, Action, FieldName, OldValue, NewValue, CreatedAt)
            VALUES (@TicketId, @UpdatedByUserId, 'priority_changed', 'Priority', @OldPriority, @Priority, GETUTCDATE());
        END
        
        COMMIT TRANSACTION;
        
        -- Return updated ticket
        EXEC sp_GetTicketById @TicketId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- Get Ticket Comments
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetTicketComments')
    DROP PROCEDURE sp_GetTicketComments;
GO

CREATE PROCEDURE sp_GetTicketComments
    @TicketId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        tc.CommentId,
        tc.TicketId,
        tc.UserId,
        u.Username,
        u.FullName,
        tc.Comment,
        tc.IsInternal,
        tc.CreatedAt,
        tc.UpdatedAt
    FROM TicketComments tc
    LEFT JOIN Users u ON tc.UserId = u.UserId
    WHERE tc.TicketId = @TicketId
    ORDER BY tc.CreatedAt ASC;
END
GO

-- Add Ticket Comment
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_AddTicketComment')
    DROP PROCEDURE sp_AddTicketComment;
GO

CREATE PROCEDURE sp_AddTicketComment
    @TicketId INT,
    @UserId INT,
    @Comment NVARCHAR(MAX),
    @IsInternal BIT = 0,
    @CommentId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        INSERT INTO TicketComments (TicketId, UserId, Comment, IsInternal, CreatedAt, UpdatedAt)
        VALUES (@TicketId, @UserId, @Comment, @IsInternal, GETUTCDATE(), GETUTCDATE());
        
        SET @CommentId = SCOPE_IDENTITY();
        
        -- Create history entry
        INSERT INTO TicketHistory (TicketId, UserId, Action, Notes, CreatedAt)
        VALUES (@TicketId, @UserId, 'comment_added', 
                CASE WHEN @IsInternal = 1 THEN 'Internal note added' ELSE 'Comment added' END, 
                GETUTCDATE());
        
        -- Update ticket updated time
        UPDATE Tickets SET UpdatedAt = GETUTCDATE() WHERE TicketId = @TicketId;
        
        -- Return the created comment
        SELECT 
            tc.CommentId,
            tc.TicketId,
            tc.UserId,
            u.Username,
            u.FullName,
            tc.Comment,
            tc.IsInternal,
            tc.CreatedAt,
            tc.UpdatedAt
        FROM TicketComments tc
        LEFT JOIN Users u ON tc.UserId = u.UserId
        WHERE tc.CommentId = @CommentId;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Get Ticket History
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetTicketHistory')
    DROP PROCEDURE sp_GetTicketHistory;
GO

CREATE PROCEDURE sp_GetTicketHistory
    @TicketId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        th.HistoryId,
        th.TicketId,
        th.UserId,
        u.Username,
        u.FullName,
        th.Action,
        th.FieldName,
        th.OldValue,
        th.NewValue,
        th.Notes,
        th.CreatedAt
    FROM TicketHistory th
    LEFT JOIN Users u ON th.UserId = u.UserId
    WHERE th.TicketId = @TicketId
    ORDER BY th.CreatedAt DESC;
END
GO

-- Get Ticket Statistics
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetTicketStatistics')
    DROP PROCEDURE sp_GetTicketStatistics;
GO

CREATE PROCEDURE sp_GetTicketStatistics
    @UserId INT = NULL,
    @UserRole NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        COUNT(*) AS TotalTickets,
        SUM(CASE WHEN Status = 'open' THEN 1 ELSE 0 END) AS OpenTickets,
        SUM(CASE WHEN Status = 'assigned' THEN 1 ELSE 0 END) AS AssignedTickets,
        SUM(CASE WHEN Status = 'in-progress' THEN 1 ELSE 0 END) AS InProgressTickets,
        SUM(CASE WHEN Status = 'pending' THEN 1 ELSE 0 END) AS PendingTickets,
        SUM(CASE WHEN Status = 'resolved' THEN 1 ELSE 0 END) AS ResolvedTickets,
        SUM(CASE WHEN Status = 'closed' THEN 1 ELSE 0 END) AS ClosedTickets,
        SUM(CASE WHEN Priority = 'critical' THEN 1 ELSE 0 END) AS CriticalTickets,
        SUM(CASE WHEN Priority = 'high' THEN 1 ELSE 0 END) AS HighPriorityTickets
    FROM Tickets
    WHERE 
        (@UserId IS NULL OR 
         (@UserRole = 'delivery' AND CreatedByUserId = @UserId) OR
         (@UserRole = 'devops' AND AssignedToUserId = @UserId) OR
         @UserRole = 'admin');
END
GO

-- Get Next DevOps User for Assignment (Round Robin)
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetNextDevOpsUser')
    DROP PROCEDURE sp_GetNextDevOpsUser;
GO

CREATE PROCEDURE sp_GetNextDevOpsUser
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Get DevOps users with their ticket counts
    SELECT TOP 1
        u.UserId,
        u.Username,
        u.FullName,
        COUNT(t.TicketId) AS AssignedTicketCount
    FROM Users u
    LEFT JOIN Tickets t ON u.UserId = t.AssignedToUserId 
        AND t.Status NOT IN ('closed', 'resolved', 'cancelled')
    WHERE u.Role = 'devops' AND u.IsActive = 1
    GROUP BY u.UserId, u.Username, u.FullName
    ORDER BY COUNT(t.TicketId) ASC, u.UserId ASC;
END
GO

-- Bulk Update Ticket Status
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_BulkUpdateTicketStatus')
    DROP PROCEDURE sp_BulkUpdateTicketStatus;
GO

CREATE PROCEDURE sp_BulkUpdateTicketStatus
    @TicketIds NVARCHAR(MAX),
    @Status NVARCHAR(50),
    @UpdatedByUserId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        DECLARE @TicketIdTable TABLE (TicketId INT);
        
        INSERT INTO @TicketIdTable (TicketId)
        SELECT CAST(value AS INT)
        FROM STRING_SPLIT(@TicketIds, ',');
        
        UPDATE Tickets
        SET Status = @Status,
            ResolvedAt = CASE WHEN @Status = 'resolved' THEN GETUTCDATE() ELSE ResolvedAt END,
            ClosedAt = CASE WHEN @Status = 'closed' THEN GETUTCDATE() ELSE ClosedAt END,
            UpdatedAt = GETUTCDATE()
        WHERE TicketId IN (SELECT TicketId FROM @TicketIdTable);
        
        -- Create history entries
        INSERT INTO TicketHistory (TicketId, UserId, Action, FieldName, NewValue, CreatedAt)
        SELECT TicketId, @UpdatedByUserId, 'bulk_status_update', 'Status', @Status, GETUTCDATE()
        FROM @TicketIdTable;
        
        SELECT @@ROWCOUNT AS UpdatedCount;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

PRINT 'Phase 4: Ticket Management - Database setup completed successfully!';
GO
