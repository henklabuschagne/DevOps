-- =============================================
-- Phase 5: Ticket Type Management
-- Database Tables and Stored Procedures
-- =============================================

USE DevOpsTicketSystem;
GO

-- =============================================
-- Table: TicketTypes
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TicketTypes')
BEGIN
    CREATE TABLE TicketTypes (
        TicketTypeId INT PRIMARY KEY IDENTITY(1,1),
        TypeName NVARCHAR(200) NOT NULL,
        TypeCode NVARCHAR(50) UNIQUE NOT NULL,
        Description NVARCHAR(MAX),
        Category NVARCHAR(100), -- incident, request, change, problem
        Icon NVARCHAR(100), -- Icon name for UI
        Color NVARCHAR(50), -- Color code for UI
        IsActive BIT NOT NULL DEFAULT 1,
        RequiresApproval BIT NOT NULL DEFAULT 0,
        DefaultPriority NVARCHAR(20) DEFAULT 'medium',
        DefaultAssignmentMethod NVARCHAR(50) DEFAULT 'round-robin', -- round-robin, specific-user, team-queue
        EstimatedResolutionHours DECIMAL(10,2),
        SLAResponseHours DECIMAL(10,2),
        SLAResolutionHours DECIMAL(10,2),
        CustomFieldsSchema NVARCHAR(MAX), -- JSON schema for custom fields
        WorkflowSteps NVARCHAR(MAX), -- JSON array of workflow steps
        AutoCategorizeKeywords NVARCHAR(MAX), -- JSON array of keywords for AI categorization
        NotificationTemplateId INT,
        DisplayOrder INT NOT NULL DEFAULT 0,
        CreatedByUserId INT,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_TicketTypes_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES Users(UserId)
    );

    CREATE INDEX IX_TicketTypes_TypeCode ON TicketTypes(TypeCode);
    CREATE INDEX IX_TicketTypes_Category ON TicketTypes(Category);
    CREATE INDEX IX_TicketTypes_IsActive ON TicketTypes(IsActive);
    CREATE INDEX IX_TicketTypes_DisplayOrder ON TicketTypes(DisplayOrder);
    
    PRINT 'Table TicketTypes created successfully!';
END
GO

-- Add foreign key to Tickets table
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Tickets_TicketType')
BEGIN
    ALTER TABLE Tickets
    ADD CONSTRAINT FK_Tickets_TicketType FOREIGN KEY (TicketTypeId) REFERENCES TicketTypes(TicketTypeId);
    
    PRINT 'Foreign key FK_Tickets_TicketType added successfully!';
END
GO

-- =============================================
-- Table: TicketTypeFields
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TicketTypeFields')
BEGIN
    CREATE TABLE TicketTypeFields (
        FieldId INT PRIMARY KEY IDENTITY(1,1),
        TicketTypeId INT NOT NULL,
        FieldName NVARCHAR(100) NOT NULL,
        FieldLabel NVARCHAR(200) NOT NULL,
        FieldType NVARCHAR(50) NOT NULL, -- text, textarea, number, date, select, multiselect, checkbox, file
        FieldOptions NVARCHAR(MAX), -- JSON array for select options
        IsRequired BIT NOT NULL DEFAULT 0,
        ValidationRules NVARCHAR(MAX), -- JSON object for validation
        DefaultValue NVARCHAR(MAX),
        Placeholder NVARCHAR(500),
        HelpText NVARCHAR(MAX),
        DisplayOrder INT NOT NULL DEFAULT 0,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_TicketTypeFields_TicketType FOREIGN KEY (TicketTypeId) REFERENCES TicketTypes(TicketTypeId) ON DELETE CASCADE
    );

    CREATE INDEX IX_TicketTypeFields_TicketTypeId ON TicketTypeFields(TicketTypeId);
    CREATE INDEX IX_TicketTypeFields_DisplayOrder ON TicketTypeFields(DisplayOrder);
    
    PRINT 'Table TicketTypeFields created successfully!';
END
GO

-- =============================================
-- Table: TicketCategorizationLog
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'TicketCategorizationLog')
BEGIN
    CREATE TABLE TicketCategorizationLog (
        LogId INT PRIMARY KEY IDENTITY(1,1),
        TicketId INT NOT NULL,
        SuggestedTypeId INT,
        Confidence DECIMAL(5,2), -- 0-100
        CategorizationMethod NVARCHAR(100), -- ai, keyword, manual
        AIModelVersion NVARCHAR(50),
        MatchedKeywords NVARCHAR(MAX),
        IsAccepted BIT,
        AcceptedByUserId INT,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_TicketCategorizationLog_Ticket FOREIGN KEY (TicketId) REFERENCES Tickets(TicketId) ON DELETE CASCADE,
        CONSTRAINT FK_TicketCategorizationLog_TicketType FOREIGN KEY (SuggestedTypeId) REFERENCES TicketTypes(TicketTypeId),
        CONSTRAINT FK_TicketCategorizationLog_User FOREIGN KEY (AcceptedByUserId) REFERENCES Users(UserId)
    );

    CREATE INDEX IX_TicketCategorizationLog_TicketId ON TicketCategorizationLog(TicketId);
    CREATE INDEX IX_TicketCategorizationLog_CreatedAt ON TicketCategorizationLog(CreatedAt DESC);
    
    PRINT 'Table TicketCategorizationLog created successfully!';
END
GO

-- =============================================
-- Stored Procedures
-- =============================================

-- Get All Ticket Types
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetAllTicketTypes')
    DROP PROCEDURE sp_GetAllTicketTypes;
GO

CREATE PROCEDURE sp_GetAllTicketTypes
    @IncludeInactive BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        tt.TicketTypeId,
        tt.TypeName,
        tt.TypeCode,
        tt.Description,
        tt.Category,
        tt.Icon,
        tt.Color,
        tt.IsActive,
        tt.RequiresApproval,
        tt.DefaultPriority,
        tt.DefaultAssignmentMethod,
        tt.EstimatedResolutionHours,
        tt.SLAResponseHours,
        tt.SLAResolutionHours,
        tt.CustomFieldsSchema,
        tt.WorkflowSteps,
        tt.AutoCategorizeKeywords,
        tt.NotificationTemplateId,
        tt.DisplayOrder,
        tt.CreatedByUserId,
        u.Username AS CreatedByUsername,
        u.FullName AS CreatedByFullName,
        tt.CreatedAt,
        tt.UpdatedAt,
        (SELECT COUNT(*) FROM Tickets WHERE TicketTypeId = tt.TicketTypeId) AS TicketCount
    FROM TicketTypes tt
    LEFT JOIN Users u ON tt.CreatedByUserId = u.UserId
    WHERE tt.IsActive = 1 OR @IncludeInactive = 1
    ORDER BY tt.DisplayOrder ASC, tt.TypeName ASC;
END
GO

-- Get Active Ticket Types
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetActiveTicketTypes')
    DROP PROCEDURE sp_GetActiveTicketTypes;
GO

CREATE PROCEDURE sp_GetActiveTicketTypes
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        TicketTypeId,
        TypeName,
        TypeCode,
        Description,
        Category,
        Icon,
        Color,
        DefaultPriority,
        EstimatedResolutionHours,
        DisplayOrder
    FROM TicketTypes
    WHERE IsActive = 1
    ORDER BY DisplayOrder ASC, TypeName ASC;
END
GO

-- Get Ticket Type by ID
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetTicketTypeById')
    DROP PROCEDURE sp_GetTicketTypeById;
GO

CREATE PROCEDURE sp_GetTicketTypeById
    @TicketTypeId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        tt.TicketTypeId,
        tt.TypeName,
        tt.TypeCode,
        tt.Description,
        tt.Category,
        tt.Icon,
        tt.Color,
        tt.IsActive,
        tt.RequiresApproval,
        tt.DefaultPriority,
        tt.DefaultAssignmentMethod,
        tt.EstimatedResolutionHours,
        tt.SLAResponseHours,
        tt.SLAResolutionHours,
        tt.CustomFieldsSchema,
        tt.WorkflowSteps,
        tt.AutoCategorizeKeywords,
        tt.NotificationTemplateId,
        tt.DisplayOrder,
        tt.CreatedByUserId,
        u.Username AS CreatedByUsername,
        u.FullName AS CreatedByFullName,
        tt.CreatedAt,
        tt.UpdatedAt
    FROM TicketTypes tt
    LEFT JOIN Users u ON tt.CreatedByUserId = u.UserId
    WHERE tt.TicketTypeId = @TicketTypeId;
END
GO

-- Check Ticket Type Code Exists
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_CheckTicketTypeCodeExists')
    DROP PROCEDURE sp_CheckTicketTypeCodeExists;
GO

CREATE PROCEDURE sp_CheckTicketTypeCodeExists
    @TypeCode NVARCHAR(50),
    @ExcludeTypeId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    IF EXISTS (SELECT 1 FROM TicketTypes WHERE TypeCode = @TypeCode AND (@ExcludeTypeId IS NULL OR TicketTypeId != @ExcludeTypeId))
        SELECT 1 AS Exists;
    ELSE
        SELECT 0 AS Exists;
END
GO

-- Create Ticket Type
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_CreateTicketType')
    DROP PROCEDURE sp_CreateTicketType;
GO

CREATE PROCEDURE sp_CreateTicketType
    @TypeName NVARCHAR(200),
    @TypeCode NVARCHAR(50),
    @Description NVARCHAR(MAX) = NULL,
    @Category NVARCHAR(100) = NULL,
    @Icon NVARCHAR(100) = NULL,
    @Color NVARCHAR(50) = NULL,
    @IsActive BIT = 1,
    @RequiresApproval BIT = 0,
    @DefaultPriority NVARCHAR(20) = 'medium',
    @DefaultAssignmentMethod NVARCHAR(50) = 'round-robin',
    @EstimatedResolutionHours DECIMAL(10,2) = NULL,
    @SLAResponseHours DECIMAL(10,2) = NULL,
    @SLAResolutionHours DECIMAL(10,2) = NULL,
    @CustomFieldsSchema NVARCHAR(MAX) = NULL,
    @WorkflowSteps NVARCHAR(MAX) = NULL,
    @AutoCategorizeKeywords NVARCHAR(MAX) = NULL,
    @NotificationTemplateId INT = NULL,
    @DisplayOrder INT = 0,
    @CreatedByUserId INT,
    @TicketTypeId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Check if type code already exists
        IF EXISTS (SELECT 1 FROM TicketTypes WHERE TypeCode = @TypeCode)
        BEGIN
            RAISERROR('Ticket type code already exists', 16, 1);
            RETURN;
        END
        
        INSERT INTO TicketTypes (
            TypeName,
            TypeCode,
            Description,
            Category,
            Icon,
            Color,
            IsActive,
            RequiresApproval,
            DefaultPriority,
            DefaultAssignmentMethod,
            EstimatedResolutionHours,
            SLAResponseHours,
            SLAResolutionHours,
            CustomFieldsSchema,
            WorkflowSteps,
            AutoCategorizeKeywords,
            NotificationTemplateId,
            DisplayOrder,
            CreatedByUserId,
            CreatedAt,
            UpdatedAt
        ) VALUES (
            @TypeName,
            @TypeCode,
            @Description,
            @Category,
            @Icon,
            @Color,
            @IsActive,
            @RequiresApproval,
            @DefaultPriority,
            @DefaultAssignmentMethod,
            @EstimatedResolutionHours,
            @SLAResponseHours,
            @SLAResolutionHours,
            @CustomFieldsSchema,
            @WorkflowSteps,
            @AutoCategorizeKeywords,
            @NotificationTemplateId,
            @DisplayOrder,
            @CreatedByUserId,
            GETUTCDATE(),
            GETUTCDATE()
        );
        
        SET @TicketTypeId = SCOPE_IDENTITY();
        
        -- Return the created ticket type
        EXEC sp_GetTicketTypeById @TicketTypeId;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Update Ticket Type
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpdateTicketType')
    DROP PROCEDURE sp_UpdateTicketType;
GO

CREATE PROCEDURE sp_UpdateTicketType
    @TicketTypeId INT,
    @TypeName NVARCHAR(200) = NULL,
    @TypeCode NVARCHAR(50) = NULL,
    @Description NVARCHAR(MAX) = NULL,
    @Category NVARCHAR(100) = NULL,
    @Icon NVARCHAR(100) = NULL,
    @Color NVARCHAR(50) = NULL,
    @IsActive BIT = NULL,
    @RequiresApproval BIT = NULL,
    @DefaultPriority NVARCHAR(20) = NULL,
    @DefaultAssignmentMethod NVARCHAR(50) = NULL,
    @EstimatedResolutionHours DECIMAL(10,2) = NULL,
    @SLAResponseHours DECIMAL(10,2) = NULL,
    @SLAResolutionHours DECIMAL(10,2) = NULL,
    @CustomFieldsSchema NVARCHAR(MAX) = NULL,
    @WorkflowSteps NVARCHAR(MAX) = NULL,
    @AutoCategorizeKeywords NVARCHAR(MAX) = NULL,
    @NotificationTemplateId INT = NULL,
    @DisplayOrder INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Check if type code already exists (excluding current record)
        IF @TypeCode IS NOT NULL AND EXISTS (SELECT 1 FROM TicketTypes WHERE TypeCode = @TypeCode AND TicketTypeId != @TicketTypeId)
        BEGIN
            RAISERROR('Ticket type code already exists', 16, 1);
            RETURN;
        END
        
        UPDATE TicketTypes
        SET 
            TypeName = COALESCE(@TypeName, TypeName),
            TypeCode = COALESCE(@TypeCode, TypeCode),
            Description = CASE WHEN @Description IS NOT NULL THEN @Description ELSE Description END,
            Category = CASE WHEN @Category IS NOT NULL THEN @Category ELSE Category END,
            Icon = CASE WHEN @Icon IS NOT NULL THEN @Icon ELSE Icon END,
            Color = CASE WHEN @Color IS NOT NULL THEN @Color ELSE Color END,
            IsActive = COALESCE(@IsActive, IsActive),
            RequiresApproval = COALESCE(@RequiresApproval, RequiresApproval),
            DefaultPriority = COALESCE(@DefaultPriority, DefaultPriority),
            DefaultAssignmentMethod = COALESCE(@DefaultAssignmentMethod, DefaultAssignmentMethod),
            EstimatedResolutionHours = CASE WHEN @EstimatedResolutionHours IS NOT NULL THEN @EstimatedResolutionHours ELSE EstimatedResolutionHours END,
            SLAResponseHours = CASE WHEN @SLAResponseHours IS NOT NULL THEN @SLAResponseHours ELSE SLAResponseHours END,
            SLAResolutionHours = CASE WHEN @SLAResolutionHours IS NOT NULL THEN @SLAResolutionHours ELSE SLAResolutionHours END,
            CustomFieldsSchema = CASE WHEN @CustomFieldsSchema IS NOT NULL THEN @CustomFieldsSchema ELSE CustomFieldsSchema END,
            WorkflowSteps = CASE WHEN @WorkflowSteps IS NOT NULL THEN @WorkflowSteps ELSE WorkflowSteps END,
            AutoCategorizeKeywords = CASE WHEN @AutoCategorizeKeywords IS NOT NULL THEN @AutoCategorizeKeywords ELSE AutoCategorizeKeywords END,
            NotificationTemplateId = CASE WHEN @NotificationTemplateId IS NOT NULL THEN @NotificationTemplateId ELSE NotificationTemplateId END,
            DisplayOrder = COALESCE(@DisplayOrder, DisplayOrder),
            UpdatedAt = GETUTCDATE()
        WHERE TicketTypeId = @TicketTypeId;
        
        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR('Ticket type not found', 16, 1);
            RETURN;
        END
        
        -- Return the updated ticket type
        EXEC sp_GetTicketTypeById @TicketTypeId;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Delete Ticket Type
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_DeleteTicketType')
    DROP PROCEDURE sp_DeleteTicketType;
GO

CREATE PROCEDURE sp_DeleteTicketType
    @TicketTypeId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        -- Check if type is used by any tickets
        IF EXISTS (SELECT 1 FROM Tickets WHERE TicketTypeId = @TicketTypeId)
        BEGIN
            RAISERROR('Cannot delete ticket type that is associated with existing tickets', 16, 1);
            RETURN;
        END
        
        DELETE FROM TicketTypes WHERE TicketTypeId = @TicketTypeId;
        
        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR('Ticket type not found', 16, 1);
            RETURN;
        END
        
        SELECT 1 AS Success;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Get Ticket Type Fields
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetTicketTypeFields')
    DROP PROCEDURE sp_GetTicketTypeFields;
GO

CREATE PROCEDURE sp_GetTicketTypeFields
    @TicketTypeId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        FieldId,
        TicketTypeId,
        FieldName,
        FieldLabel,
        FieldType,
        FieldOptions,
        IsRequired,
        ValidationRules,
        DefaultValue,
        Placeholder,
        HelpText,
        DisplayOrder,
        IsActive,
        CreatedAt
    FROM TicketTypeFields
    WHERE TicketTypeId = @TicketTypeId AND IsActive = 1
    ORDER BY DisplayOrder ASC, FieldLabel ASC;
END
GO

-- Add Ticket Type Field
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_AddTicketTypeField')
    DROP PROCEDURE sp_AddTicketTypeField;
GO

CREATE PROCEDURE sp_AddTicketTypeField
    @TicketTypeId INT,
    @FieldName NVARCHAR(100),
    @FieldLabel NVARCHAR(200),
    @FieldType NVARCHAR(50),
    @FieldOptions NVARCHAR(MAX) = NULL,
    @IsRequired BIT = 0,
    @ValidationRules NVARCHAR(MAX) = NULL,
    @DefaultValue NVARCHAR(MAX) = NULL,
    @Placeholder NVARCHAR(500) = NULL,
    @HelpText NVARCHAR(MAX) = NULL,
    @DisplayOrder INT = 0,
    @FieldId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO TicketTypeFields (
        TicketTypeId,
        FieldName,
        FieldLabel,
        FieldType,
        FieldOptions,
        IsRequired,
        ValidationRules,
        DefaultValue,
        Placeholder,
        HelpText,
        DisplayOrder,
        IsActive,
        CreatedAt
    ) VALUES (
        @TicketTypeId,
        @FieldName,
        @FieldLabel,
        @FieldType,
        @FieldOptions,
        @IsRequired,
        @ValidationRules,
        @DefaultValue,
        @Placeholder,
        @HelpText,
        @DisplayOrder,
        1,
        GETUTCDATE()
    );
    
    SET @FieldId = SCOPE_IDENTITY();
    
    SELECT * FROM TicketTypeFields WHERE FieldId = @FieldId;
END
GO

-- Categorize Ticket (Suggest Type)
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_SuggestTicketType')
    DROP PROCEDURE sp_SuggestTicketType;
GO

CREATE PROCEDURE sp_SuggestTicketType
    @TicketTitle NVARCHAR(500),
    @TicketDescription NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @SearchText NVARCHAR(MAX) = LOWER(@TicketTitle + ' ' + @TicketDescription);
    
    -- Simple keyword matching (can be enhanced with ML)
    SELECT TOP 3
        tt.TicketTypeId,
        tt.TypeName,
        tt.TypeCode,
        tt.Category,
        tt.Icon,
        tt.Color,
        -- Calculate confidence based on keyword matches
        CASE 
            WHEN tt.AutoCategorizeKeywords IS NULL THEN 0
            ELSE 50 -- Default confidence for keyword match
        END AS Confidence
    FROM TicketTypes tt
    WHERE tt.IsActive = 1
        AND tt.AutoCategorizeKeywords IS NOT NULL
        AND (
            @SearchText LIKE '%' + LOWER(tt.TypeName) + '%'
            -- Additional keyword matching logic can be added here
        )
    ORDER BY Confidence DESC;
    
    -- If no matches, return top 3 most common types
    IF @@ROWCOUNT = 0
    BEGIN
        SELECT TOP 3
            tt.TicketTypeId,
            tt.TypeName,
            tt.TypeCode,
            tt.Category,
            tt.Icon,
            tt.Color,
            25 AS Confidence
        FROM TicketTypes tt
        LEFT JOIN Tickets t ON tt.TicketTypeId = t.TicketTypeId
        WHERE tt.IsActive = 1
        GROUP BY tt.TicketTypeId, tt.TypeName, tt.TypeCode, tt.Category, tt.Icon, tt.Color
        ORDER BY COUNT(t.TicketId) DESC;
    END
END
GO

-- Log Ticket Categorization
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_LogTicketCategorization')
    DROP PROCEDURE sp_LogTicketCategorization;
GO

CREATE PROCEDURE sp_LogTicketCategorization
    @TicketId INT,
    @SuggestedTypeId INT,
    @Confidence DECIMAL(5,2),
    @CategorizationMethod NVARCHAR(100),
    @AIModelVersion NVARCHAR(50) = NULL,
    @MatchedKeywords NVARCHAR(MAX) = NULL,
    @IsAccepted BIT = NULL,
    @AcceptedByUserId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO TicketCategorizationLog (
        TicketId,
        SuggestedTypeId,
        Confidence,
        CategorizationMethod,
        AIModelVersion,
        MatchedKeywords,
        IsAccepted,
        AcceptedByUserId,
        CreatedAt
    ) VALUES (
        @TicketId,
        @SuggestedTypeId,
        @Confidence,
        @CategorizationMethod,
        @AIModelVersion,
        @MatchedKeywords,
        @IsAccepted,
        @AcceptedByUserId,
        GETUTCDATE()
    );
END
GO

-- Get Ticket Type Statistics
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetTicketTypeStatistics')
    DROP PROCEDURE sp_GetTicketTypeStatistics;
GO

CREATE PROCEDURE sp_GetTicketTypeStatistics
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        tt.TicketTypeId,
        tt.TypeName,
        tt.TypeCode,
        tt.Category,
        tt.Color,
        COUNT(t.TicketId) AS TotalTickets,
        SUM(CASE WHEN t.Status IN ('open', 'assigned', 'in-progress', 'pending') THEN 1 ELSE 0 END) AS ActiveTickets,
        SUM(CASE WHEN t.Status = 'resolved' THEN 1 ELSE 0 END) AS ResolvedTickets,
        SUM(CASE WHEN t.Status = 'closed' THEN 1 ELSE 0 END) AS ClosedTickets,
        AVG(DATEDIFF(HOUR, t.CreatedAt, COALESCE(t.ResolvedAt, GETUTCDATE()))) AS AvgResolutionHours
    FROM TicketTypes tt
    LEFT JOIN Tickets t ON tt.TicketTypeId = t.TicketTypeId
    WHERE tt.IsActive = 1
    GROUP BY tt.TicketTypeId, tt.TypeName, tt.TypeCode, tt.Category, tt.Color
    ORDER BY COUNT(t.TicketId) DESC;
END
GO

PRINT 'Phase 5: Ticket Type Management - Database setup completed successfully!';
GO
