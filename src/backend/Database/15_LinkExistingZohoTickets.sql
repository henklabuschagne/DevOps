-- =============================================
-- Link Existing Zoho Tickets Enhancement
-- Allow users to link existing Zoho tickets when creating new tickets
-- =============================================

USE DevOpsTicketSystem;
GO

PRINT '=============================================';
PRINT 'Adding Existing Zoho Ticket Link Support...';
PRINT '=============================================';
PRINT '';

-- =============================================
-- Step 1: Add ExistingZohoTicketId column to Tickets table
-- =============================================
IF NOT EXISTS (
    SELECT * FROM sys.columns 
    WHERE object_id = OBJECT_ID('Tickets') 
    AND name = 'ExistingZohoTicketId'
)
BEGIN
    ALTER TABLE Tickets
    ADD ExistingZohoTicketId NVARCHAR(50) NULL;
    
    PRINT '✓ Added ExistingZohoTicketId column to Tickets table';
END
ELSE
BEGIN
    PRINT '⚠ ExistingZohoTicketId column already exists in Tickets table';
END
GO

-- =============================================
-- Step 2: Add index for ExistingZohoTicketId lookups
-- =============================================
IF NOT EXISTS (
    SELECT * FROM sys.indexes 
    WHERE name = 'IX_Tickets_ExistingZohoTicketId' 
    AND object_id = OBJECT_ID('Tickets')
)
BEGIN
    CREATE INDEX IX_Tickets_ExistingZohoTicketId 
    ON Tickets(ExistingZohoTicketId);
    
    PRINT '✓ Created index IX_Tickets_ExistingZohoTicketId';
END
ELSE
BEGIN
    PRINT '⚠ Index IX_Tickets_ExistingZohoTicketId already exists';
END
GO

-- =============================================
-- Step 3: Update sp_CreateTicket to accept ExistingZohoTicketId
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_CreateTicket')
    DROP PROCEDURE sp_CreateTicket;
GO

CREATE PROCEDURE sp_CreateTicket
    @Title NVARCHAR(500),
    @Description NVARCHAR(MAX),
    @Priority NVARCHAR(50),
    @ClientId INT = NULL,
    @ClientEmail NVARCHAR(255) = NULL,
    @TicketTypeId INT = NULL,
    @AssignedToUserId INT = NULL,
    @CreatedByUserId INT,
    @ExistingZohoTicketId NVARCHAR(50) = NULL,
    @Status NVARCHAR(50) = 'Open'
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Insert ticket
        INSERT INTO Tickets (
            Title, Description, Status, Priority, ClientId, ClientEmail,
            TicketTypeId, AssignedToUserId, CreatedByUserId, ExistingZohoTicketId,
            CreatedAt, UpdatedAt
        )
        VALUES (
            @Title, @Description, @Status, @Priority, @ClientId, @ClientEmail,
            @TicketTypeId, @AssignedToUserId, @CreatedByUserId, @ExistingZohoTicketId,
            GETUTCDATE(), GETUTCDATE()
        );
        
        DECLARE @TicketId INT = SCOPE_IDENTITY();
        
        -- If ExistingZohoTicketId provided, create link automatically
        IF @ExistingZohoTicketId IS NOT NULL
        BEGIN
            -- Check if link already exists
            IF NOT EXISTS (
                SELECT 1 FROM ZohoTicketLinks 
                WHERE TicketId = @TicketId OR ZohoTicketId = @ExistingZohoTicketId
            )
            BEGIN
                INSERT INTO ZohoTicketLinks (
                    TicketId, ZohoTicketId, SyncStatus, SyncDirection, CreatedAt, UpdatedAt
                )
                VALUES (
                    @TicketId, @ExistingZohoTicketId, 'linked', 'from_zoho', GETUTCDATE(), GETUTCDATE()
                );
            END
        END
        
        COMMIT TRANSACTION;
        
        -- Return the created ticket with full details
        SELECT 
            t.TicketId,
            t.Title,
            t.Description,
            t.Status,
            t.Priority,
            t.ClientId,
            t.ClientEmail,
            c.Name AS ClientName,
            t.TicketTypeId,
            tt.TypeName,
            t.AssignedToUserId,
            u.FullName AS AssignedToName,
            u.Email AS AssignedToEmail,
            t.CreatedByUserId,
            cu.FullName AS CreatedByName,
            t.ExistingZohoTicketId,
            t.CreatedAt,
            t.UpdatedAt,
            t.ResolvedAt,
            t.ClosedAt
        FROM Tickets t
        LEFT JOIN Clients c ON t.ClientId = c.ClientId
        LEFT JOIN TicketTypes tt ON t.TicketTypeId = tt.TicketTypeId
        LEFT JOIN Users u ON t.AssignedToUserId = u.UserId
        LEFT JOIN Users cu ON t.CreatedByUserId = cu.UserId
        WHERE t.TicketId = @TicketId;
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

PRINT '✓ Updated stored procedure: sp_CreateTicket';

-- =============================================
-- Step 4: Create sp_GetTicketByZohoId
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetTicketByZohoId')
    DROP PROCEDURE sp_GetTicketByZohoId;
GO

CREATE PROCEDURE sp_GetTicketByZohoId
    @ZohoTicketId NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        t.TicketId,
        t.Title,
        t.Description,
        t.Status,
        t.Priority,
        t.ClientId,
        t.ClientEmail,
        c.Name AS ClientName,
        t.TicketTypeId,
        tt.TypeName,
        t.AssignedToUserId,
        u.FullName AS AssignedToName,
        u.Email AS AssignedToEmail,
        t.CreatedByUserId,
        cu.FullName AS CreatedByName,
        t.ExistingZohoTicketId,
        t.CreatedAt,
        t.UpdatedAt,
        t.ResolvedAt,
        t.ClosedAt
    FROM Tickets t
    LEFT JOIN Clients c ON t.ClientId = c.ClientId
    LEFT JOIN TicketTypes tt ON t.TicketTypeId = tt.TicketTypeId
    LEFT JOIN Users u ON t.AssignedToUserId = u.UserId
    LEFT JOIN Users cu ON t.CreatedByUserId = cu.UserId
    WHERE t.ExistingZohoTicketId = @ZohoTicketId
       OR EXISTS (
           SELECT 1 FROM ZohoTicketLinks ztl 
           WHERE ztl.TicketId = t.TicketId 
           AND ztl.ZohoTicketId = @ZohoTicketId
       );
END
GO

PRINT '✓ Created stored procedure: sp_GetTicketByZohoId';

-- =============================================
-- Step 5: Create sp_LinkExistingZohoTicket
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_LinkExistingZohoTicket')
    DROP PROCEDURE sp_LinkExistingZohoTicket;
GO

CREATE PROCEDURE sp_LinkExistingZohoTicket
    @TicketId INT,
    @ZohoTicketId NVARCHAR(50),
    @ZohoTicketNumber NVARCHAR(100) = NULL,
    @ZohoSubject NVARCHAR(500) = NULL,
    @ZohoDepartmentId NVARCHAR(50) = NULL,
    @ZohoContactId NVARCHAR(50) = NULL,
    @ZohoUrl NVARCHAR(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Update ticket with Zoho ID
        UPDATE Tickets
        SET ExistingZohoTicketId = @ZohoTicketId,
            UpdatedAt = GETUTCDATE()
        WHERE TicketId = @TicketId;
        
        -- Create or update link
        IF EXISTS (SELECT 1 FROM ZohoTicketLinks WHERE TicketId = @TicketId)
        BEGIN
            UPDATE ZohoTicketLinks
            SET ZohoTicketId = @ZohoTicketId,
                ZohoTicketNumber = @ZohoTicketNumber,
                ZohoSubject = @ZohoSubject,
                ZohoDepartmentId = @ZohoDepartmentId,
                ZohoContactId = @ZohoContactId,
                ZohoUrl = @ZohoUrl,
                SyncStatus = 'linked',
                SyncDirection = 'from_zoho',
                LastSyncedAt = GETUTCDATE(),
                UpdatedAt = GETUTCDATE()
            WHERE TicketId = @TicketId;
        END
        ELSE
        BEGIN
            INSERT INTO ZohoTicketLinks (
                TicketId, ZohoTicketId, ZohoTicketNumber, ZohoSubject,
                ZohoDepartmentId, ZohoContactId, ZohoUrl,
                SyncStatus, SyncDirection, LastSyncedAt, CreatedAt, UpdatedAt
            )
            VALUES (
                @TicketId, @ZohoTicketId, @ZohoTicketNumber, @ZohoSubject,
                @ZohoDepartmentId, @ZohoContactId, @ZohoUrl,
                'linked', 'from_zoho', GETUTCDATE(), GETUTCDATE(), GETUTCDATE()
            );
        END
        
        COMMIT TRANSACTION;
        
        -- Return the link
        SELECT * FROM ZohoTicketLinks WHERE TicketId = @TicketId;
        
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

PRINT '✓ Created stored procedure: sp_LinkExistingZohoTicket';

-- =============================================
-- Step 6: Create sp_ValidateZohoTicketNotLinked
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_ValidateZohoTicketNotLinked')
    DROP PROCEDURE sp_ValidateZohoTicketNotLinked;
GO

CREATE PROCEDURE sp_ValidateZohoTicketNotLinked
    @ZohoTicketId NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Check if Zoho ticket is already linked to another internal ticket
    SELECT 
        t.TicketId,
        t.Title,
        t.Status,
        t.CreatedAt,
        ztl.ZohoTicketNumber,
        ztl.ZohoSubject
    FROM Tickets t
    INNER JOIN ZohoTicketLinks ztl ON t.TicketId = ztl.TicketId
    WHERE ztl.ZohoTicketId = @ZohoTicketId
       OR t.ExistingZohoTicketId = @ZohoTicketId;
END
GO

PRINT '✓ Created stored procedure: sp_ValidateZohoTicketNotLinked';

-- =============================================
-- Step 7: Update sp_GetTicketDetails to include Zoho link info
-- =============================================
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetTicketDetails')
    DROP PROCEDURE sp_GetTicketDetails;
GO

CREATE PROCEDURE sp_GetTicketDetails
    @TicketId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        t.TicketId,
        t.Title,
        t.Description,
        t.Status,
        t.Priority,
        t.ClientId,
        t.ClientEmail,
        c.Name AS ClientName,
        t.TicketTypeId,
        tt.TypeName,
        t.AssignedToUserId,
        u.FullName AS AssignedToName,
        u.Email AS AssignedToEmail,
        t.CreatedByUserId,
        cu.FullName AS CreatedByName,
        t.ExistingZohoTicketId,
        t.CreatedAt,
        t.UpdatedAt,
        t.ResolvedAt,
        t.ClosedAt,
        -- Zoho link info
        ztl.ZohoTicketId,
        ztl.ZohoTicketNumber,
        ztl.ZohoSubject,
        ztl.ZohoUrl,
        ztl.SyncStatus AS ZohoSyncStatus,
        ztl.LastSyncedAt AS ZohoLastSyncedAt,
        -- Azure DevOps link info
        adol.WorkItemId AS AzureDevOpsWorkItemId,
        adol.WorkItemType AS AzureDevOpsWorkItemType,
        adol.WorkItemUrl AS AzureDevOpsWorkItemUrl,
        adol.SyncStatus AS AzureDevOpsSyncStatus,
        adol.LastSyncedAt AS AzureDevOpsLastSyncedAt
    FROM Tickets t
    LEFT JOIN Clients c ON t.ClientId = c.ClientId
    LEFT JOIN TicketTypes tt ON t.TicketTypeId = tt.TicketTypeId
    LEFT JOIN Users u ON t.AssignedToUserId = u.UserId
    LEFT JOIN Users cu ON t.CreatedByUserId = cu.UserId
    LEFT JOIN ZohoTicketLinks ztl ON t.TicketId = ztl.TicketId
    LEFT JOIN AzureDevOpsWorkItemLinks adol ON t.TicketId = adol.TicketId
    WHERE t.TicketId = @TicketId;
END
GO

PRINT '✓ Updated stored procedure: sp_GetTicketDetails';

PRINT '';
PRINT '=============================================';
PRINT 'Existing Zoho Ticket Link Support Added!';
PRINT '=============================================';
PRINT '';
PRINT 'Features Added:';
PRINT '  ✓ ExistingZohoTicketId column in Tickets table';
PRINT '  ✓ Automatic link creation on ticket creation';
PRINT '  ✓ Get ticket by Zoho ID';
PRINT '  ✓ Link existing Zoho tickets to internal tickets';
PRINT '  ✓ Validate Zoho ticket not already linked';
PRINT '  ✓ Enhanced ticket details with link info';
PRINT '';
PRINT '=============================================';

GO
