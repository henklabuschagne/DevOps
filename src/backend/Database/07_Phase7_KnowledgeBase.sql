-- =============================================
-- Phase 7: Knowledge Base System
-- Database Tables and Stored Procedures
-- =============================================

USE DevOpsTicketSystem;
GO

-- =============================================
-- Table: KBCategories
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'KBCategories')
BEGIN
    CREATE TABLE KBCategories (
        CategoryId INT PRIMARY KEY IDENTITY(1,1),
        CategoryName NVARCHAR(200) NOT NULL,
        CategorySlug NVARCHAR(200) UNIQUE NOT NULL,
        Description NVARCHAR(MAX),
        ParentCategoryId INT,
        Icon NVARCHAR(100),
        Color NVARCHAR(50),
        DisplayOrder INT NOT NULL DEFAULT 0,
        IsActive BIT NOT NULL DEFAULT 1,
        CreatedByUserId INT,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_KBCategories_Parent FOREIGN KEY (ParentCategoryId) REFERENCES KBCategories(CategoryId),
        CONSTRAINT FK_KBCategories_CreatedBy FOREIGN KEY (CreatedByUserId) REFERENCES Users(UserId)
    );

    CREATE INDEX IX_KBCategories_ParentId ON KBCategories(ParentCategoryId);
    CREATE INDEX IX_KBCategories_Slug ON KBCategories(CategorySlug);
    CREATE INDEX IX_KBCategories_IsActive ON KBCategories(IsActive);
    
    PRINT 'Table KBCategories created successfully!';
END
GO

-- =============================================
-- Table: KBArticles
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'KBArticles')
BEGIN
    CREATE TABLE KBArticles (
        ArticleId INT PRIMARY KEY IDENTITY(1,1),
        Title NVARCHAR(500) NOT NULL,
        Slug NVARCHAR(500) UNIQUE NOT NULL,
        Content NVARCHAR(MAX) NOT NULL,
        Summary NVARCHAR(1000),
        CategoryId INT NOT NULL,
        Status NVARCHAR(50) NOT NULL DEFAULT 'draft', -- draft, published, archived
        IsFeatured BIT NOT NULL DEFAULT 0,
        ViewCount INT NOT NULL DEFAULT 0,
        HelpfulCount INT NOT NULL DEFAULT 0,
        NotHelpfulCount INT NOT NULL DEFAULT 0,
        Tags NVARCHAR(MAX), -- JSON array of tags
        RelatedArticles NVARCHAR(MAX), -- JSON array of article IDs
        Attachments NVARCHAR(MAX), -- JSON array of attachments
        PublishedAt DATETIME2,
        AuthorUserId INT NOT NULL,
        LastEditedByUserId INT,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_KBArticles_Category FOREIGN KEY (CategoryId) REFERENCES KBCategories(CategoryId),
        CONSTRAINT FK_KBArticles_Author FOREIGN KEY (AuthorUserId) REFERENCES Users(UserId),
        CONSTRAINT FK_KBArticles_LastEditedBy FOREIGN KEY (LastEditedByUserId) REFERENCES Users(UserId)
    );

    CREATE INDEX IX_KBArticles_CategoryId ON KBArticles(CategoryId);
    CREATE INDEX IX_KBArticles_Slug ON KBArticles(Slug);
    CREATE INDEX IX_KBArticles_Status ON KBArticles(Status);
    CREATE INDEX IX_KBArticles_AuthorUserId ON KBArticles(AuthorUserId);
    CREATE INDEX IX_KBArticles_IsFeatured ON KBArticles(IsFeatured);
    CREATE INDEX IX_KBArticles_PublishedAt ON KBArticles(PublishedAt DESC);
    
    PRINT 'Table KBArticles created successfully!';
END
GO

-- =============================================
-- Table: KBArticleFeedback
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'KBArticleFeedback')
BEGIN
    CREATE TABLE KBArticleFeedback (
        FeedbackId INT PRIMARY KEY IDENTITY(1,1),
        ArticleId INT NOT NULL,
        UserId INT,
        IsHelpful BIT NOT NULL,
        Comment NVARCHAR(MAX),
        CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_KBArticleFeedback_Article FOREIGN KEY (ArticleId) REFERENCES KBArticles(ArticleId) ON DELETE CASCADE,
        CONSTRAINT FK_KBArticleFeedback_User FOREIGN KEY (UserId) REFERENCES Users(UserId)
    );

    CREATE INDEX IX_KBArticleFeedback_ArticleId ON KBArticleFeedback(ArticleId);
    CREATE INDEX IX_KBArticleFeedback_UserId ON KBArticleFeedback(UserId);
    
    PRINT 'Table KBArticleFeedback created successfully!';
END
GO

-- =============================================
-- Table: KBArticleViews
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'KBArticleViews')
BEGIN
    CREATE TABLE KBArticleViews (
        ViewId INT PRIMARY KEY IDENTITY(1,1),
        ArticleId INT NOT NULL,
        UserId INT,
        ViewedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        IPAddress NVARCHAR(50),
        UserAgent NVARCHAR(500),
        CONSTRAINT FK_KBArticleViews_Article FOREIGN KEY (ArticleId) REFERENCES KBArticles(ArticleId) ON DELETE CASCADE,
        CONSTRAINT FK_KBArticleViews_User FOREIGN KEY (UserId) REFERENCES Users(UserId)
    );

    CREATE INDEX IX_KBArticleViews_ArticleId ON KBArticleViews(ArticleId);
    CREATE INDEX IX_KBArticleViews_ViewedAt ON KBArticleViews(ViewedAt DESC);
    
    PRINT 'Table KBArticleViews created successfully!';
END
GO

-- =============================================
-- Table: KBSearchLog
-- =============================================

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'KBSearchLog')
BEGIN
    CREATE TABLE KBSearchLog (
        SearchId INT PRIMARY KEY IDENTITY(1,1),
        SearchQuery NVARCHAR(500) NOT NULL,
        ResultCount INT NOT NULL DEFAULT 0,
        UserId INT,
        ClickedArticleId INT,
        SearchedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_KBSearchLog_User FOREIGN KEY (UserId) REFERENCES Users(UserId),
        CONSTRAINT FK_KBSearchLog_Article FOREIGN KEY (ClickedArticleId) REFERENCES KBArticles(ArticleId)
    );

    CREATE INDEX IX_KBSearchLog_SearchQuery ON KBSearchLog(SearchQuery);
    CREATE INDEX IX_KBSearchLog_SearchedAt ON KBSearchLog(SearchedAt DESC);
    
    PRINT 'Table KBSearchLog created successfully!';
END
GO

-- =============================================
-- Stored Procedures
-- =============================================

-- Get All Categories
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetAllKBCategories')
    DROP PROCEDURE sp_GetAllKBCategories;
GO

CREATE PROCEDURE sp_GetAllKBCategories
    @IncludeInactive BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        c.CategoryId,
        c.CategoryName,
        c.CategorySlug,
        c.Description,
        c.ParentCategoryId,
        pc.CategoryName AS ParentCategoryName,
        c.Icon,
        c.Color,
        c.DisplayOrder,
        c.IsActive,
        c.CreatedByUserId,
        u.Username AS CreatedByUsername,
        u.FullName AS CreatedByFullName,
        c.CreatedAt,
        c.UpdatedAt,
        (SELECT COUNT(*) FROM KBArticles WHERE CategoryId = c.CategoryId AND Status = 'published') AS ArticleCount
    FROM KBCategories c
    LEFT JOIN Users u ON c.CreatedByUserId = u.UserId
    LEFT JOIN KBCategories pc ON c.ParentCategoryId = pc.CategoryId
    WHERE c.IsActive = 1 OR @IncludeInactive = 1
    ORDER BY c.DisplayOrder ASC, c.CategoryName ASC;
END
GO

-- Get Category by ID
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetKBCategoryById')
    DROP PROCEDURE sp_GetKBCategoryById;
GO

CREATE PROCEDURE sp_GetKBCategoryById
    @CategoryId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        c.CategoryId,
        c.CategoryName,
        c.CategorySlug,
        c.Description,
        c.ParentCategoryId,
        pc.CategoryName AS ParentCategoryName,
        c.Icon,
        c.Color,
        c.DisplayOrder,
        c.IsActive,
        c.CreatedByUserId,
        u.Username AS CreatedByUsername,
        u.FullName AS CreatedByFullName,
        c.CreatedAt,
        c.UpdatedAt
    FROM KBCategories c
    LEFT JOIN Users u ON c.CreatedByUserId = u.UserId
    LEFT JOIN KBCategories pc ON c.ParentCategoryId = pc.CategoryId
    WHERE c.CategoryId = @CategoryId;
END
GO

-- Create Category
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_CreateKBCategory')
    DROP PROCEDURE sp_CreateKBCategory;
GO

CREATE PROCEDURE sp_CreateKBCategory
    @CategoryName NVARCHAR(200),
    @CategorySlug NVARCHAR(200),
    @Description NVARCHAR(MAX) = NULL,
    @ParentCategoryId INT = NULL,
    @Icon NVARCHAR(100) = NULL,
    @Color NVARCHAR(50) = NULL,
    @DisplayOrder INT = 0,
    @IsActive BIT = 1,
    @CreatedByUserId INT,
    @CategoryId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM KBCategories WHERE CategorySlug = @CategorySlug)
        BEGIN
            RAISERROR('Category slug already exists', 16, 1);
            RETURN;
        END
        
        INSERT INTO KBCategories (
            CategoryName,
            CategorySlug,
            Description,
            ParentCategoryId,
            Icon,
            Color,
            DisplayOrder,
            IsActive,
            CreatedByUserId,
            CreatedAt,
            UpdatedAt
        ) VALUES (
            @CategoryName,
            @CategorySlug,
            @Description,
            @ParentCategoryId,
            @Icon,
            @Color,
            @DisplayOrder,
            @IsActive,
            @CreatedByUserId,
            GETUTCDATE(),
            GETUTCDATE()
        );
        
        SET @CategoryId = SCOPE_IDENTITY();
        
        EXEC sp_GetKBCategoryById @CategoryId;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Update Category
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpdateKBCategory')
    DROP PROCEDURE sp_UpdateKBCategory;
GO

CREATE PROCEDURE sp_UpdateKBCategory
    @CategoryId INT,
    @CategoryName NVARCHAR(200) = NULL,
    @CategorySlug NVARCHAR(200) = NULL,
    @Description NVARCHAR(MAX) = NULL,
    @ParentCategoryId INT = NULL,
    @Icon NVARCHAR(100) = NULL,
    @Color NVARCHAR(50) = NULL,
    @DisplayOrder INT = NULL,
    @IsActive BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        IF @CategorySlug IS NOT NULL AND EXISTS (SELECT 1 FROM KBCategories WHERE CategorySlug = @CategorySlug AND CategoryId != @CategoryId)
        BEGIN
            RAISERROR('Category slug already exists', 16, 1);
            RETURN;
        END
        
        UPDATE KBCategories
        SET 
            CategoryName = COALESCE(@CategoryName, CategoryName),
            CategorySlug = COALESCE(@CategorySlug, CategorySlug),
            Description = CASE WHEN @Description IS NOT NULL THEN @Description ELSE Description END,
            ParentCategoryId = CASE WHEN @ParentCategoryId IS NOT NULL THEN @ParentCategoryId ELSE ParentCategoryId END,
            Icon = CASE WHEN @Icon IS NOT NULL THEN @Icon ELSE Icon END,
            Color = CASE WHEN @Color IS NOT NULL THEN @Color ELSE Color END,
            DisplayOrder = COALESCE(@DisplayOrder, DisplayOrder),
            IsActive = COALESCE(@IsActive, IsActive),
            UpdatedAt = GETUTCDATE()
        WHERE CategoryId = @CategoryId;
        
        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR('Category not found', 16, 1);
            RETURN;
        END
        
        EXEC sp_GetKBCategoryById @CategoryId;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Get All Articles
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetAllKBArticles')
    DROP PROCEDURE sp_GetAllKBArticles;
GO

CREATE PROCEDURE sp_GetAllKBArticles
    @Status NVARCHAR(50) = NULL,
    @CategoryId INT = NULL,
    @IsFeatured BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        a.ArticleId,
        a.Title,
        a.Slug,
        a.Content,
        a.Summary,
        a.CategoryId,
        c.CategoryName,
        c.CategorySlug,
        a.Status,
        a.IsFeatured,
        a.ViewCount,
        a.HelpfulCount,
        a.NotHelpfulCount,
        a.Tags,
        a.RelatedArticles,
        a.Attachments,
        a.PublishedAt,
        a.AuthorUserId,
        author.Username AS AuthorUsername,
        author.FullName AS AuthorFullName,
        a.LastEditedByUserId,
        editor.Username AS LastEditedByUsername,
        a.CreatedAt,
        a.UpdatedAt
    FROM KBArticles a
    INNER JOIN KBCategories c ON a.CategoryId = c.CategoryId
    LEFT JOIN Users author ON a.AuthorUserId = author.UserId
    LEFT JOIN Users editor ON a.LastEditedByUserId = editor.UserId
    WHERE 
        (@Status IS NULL OR a.Status = @Status)
        AND (@CategoryId IS NULL OR a.CategoryId = @CategoryId)
        AND (@IsFeatured IS NULL OR a.IsFeatured = @IsFeatured)
    ORDER BY 
        CASE WHEN a.IsFeatured = 1 THEN 0 ELSE 1 END,
        a.PublishedAt DESC,
        a.CreatedAt DESC;
END
GO

-- Get Article by ID
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetKBArticleById')
    DROP PROCEDURE sp_GetKBArticleById;
GO

CREATE PROCEDURE sp_GetKBArticleById
    @ArticleId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        a.ArticleId,
        a.Title,
        a.Slug,
        a.Content,
        a.Summary,
        a.CategoryId,
        c.CategoryName,
        c.CategorySlug,
        a.Status,
        a.IsFeatured,
        a.ViewCount,
        a.HelpfulCount,
        a.NotHelpfulCount,
        a.Tags,
        a.RelatedArticles,
        a.Attachments,
        a.PublishedAt,
        a.AuthorUserId,
        author.Username AS AuthorUsername,
        author.FullName AS AuthorFullName,
        a.LastEditedByUserId,
        editor.Username AS LastEditedByUsername,
        a.CreatedAt,
        a.UpdatedAt
    FROM KBArticles a
    INNER JOIN KBCategories c ON a.CategoryId = c.CategoryId
    LEFT JOIN Users author ON a.AuthorUserId = author.UserId
    LEFT JOIN Users editor ON a.LastEditedByUserId = editor.UserId
    WHERE a.ArticleId = @ArticleId;
END
GO

-- Get Article by Slug
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetKBArticleBySlug')
    DROP PROCEDURE sp_GetKBArticleBySlug;
GO

CREATE PROCEDURE sp_GetKBArticleBySlug
    @Slug NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        a.ArticleId,
        a.Title,
        a.Slug,
        a.Content,
        a.Summary,
        a.CategoryId,
        c.CategoryName,
        c.CategorySlug,
        a.Status,
        a.IsFeatured,
        a.ViewCount,
        a.HelpfulCount,
        a.NotHelpfulCount,
        a.Tags,
        a.RelatedArticles,
        a.Attachments,
        a.PublishedAt,
        a.AuthorUserId,
        author.Username AS AuthorUsername,
        author.FullName AS AuthorFullName,
        a.LastEditedByUserId,
        editor.Username AS LastEditedByUsername,
        a.CreatedAt,
        a.UpdatedAt
    FROM KBArticles a
    INNER JOIN KBCategories c ON a.CategoryId = c.CategoryId
    LEFT JOIN Users author ON a.AuthorUserId = author.UserId
    LEFT JOIN Users editor ON a.LastEditedByUserId = editor.UserId
    WHERE a.Slug = @Slug;
END
GO

-- Create Article
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_CreateKBArticle')
    DROP PROCEDURE sp_CreateKBArticle;
GO

CREATE PROCEDURE sp_CreateKBArticle
    @Title NVARCHAR(500),
    @Slug NVARCHAR(500),
    @Content NVARCHAR(MAX),
    @Summary NVARCHAR(1000) = NULL,
    @CategoryId INT,
    @Status NVARCHAR(50) = 'draft',
    @IsFeatured BIT = 0,
    @Tags NVARCHAR(MAX) = NULL,
    @RelatedArticles NVARCHAR(MAX) = NULL,
    @Attachments NVARCHAR(MAX) = NULL,
    @AuthorUserId INT,
    @ArticleId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        IF EXISTS (SELECT 1 FROM KBArticles WHERE Slug = @Slug)
        BEGIN
            RAISERROR('Article slug already exists', 16, 1);
            RETURN;
        END
        
        DECLARE @PublishedAt DATETIME2 = NULL;
        IF @Status = 'published'
            SET @PublishedAt = GETUTCDATE();
        
        INSERT INTO KBArticles (
            Title,
            Slug,
            Content,
            Summary,
            CategoryId,
            Status,
            IsFeatured,
            ViewCount,
            HelpfulCount,
            NotHelpfulCount,
            Tags,
            RelatedArticles,
            Attachments,
            PublishedAt,
            AuthorUserId,
            CreatedAt,
            UpdatedAt
        ) VALUES (
            @Title,
            @Slug,
            @Content,
            @Summary,
            @CategoryId,
            @Status,
            @IsFeatured,
            0,
            0,
            0,
            @Tags,
            @RelatedArticles,
            @Attachments,
            @PublishedAt,
            @AuthorUserId,
            GETUTCDATE(),
            GETUTCDATE()
        );
        
        SET @ArticleId = SCOPE_IDENTITY();
        
        EXEC sp_GetKBArticleById @ArticleId;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Update Article
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpdateKBArticle')
    DROP PROCEDURE sp_UpdateKBArticle;
GO

CREATE PROCEDURE sp_UpdateKBArticle
    @ArticleId INT,
    @Title NVARCHAR(500) = NULL,
    @Slug NVARCHAR(500) = NULL,
    @Content NVARCHAR(MAX) = NULL,
    @Summary NVARCHAR(1000) = NULL,
    @CategoryId INT = NULL,
    @Status NVARCHAR(50) = NULL,
    @IsFeatured BIT = NULL,
    @Tags NVARCHAR(MAX) = NULL,
    @RelatedArticles NVARCHAR(MAX) = NULL,
    @Attachments NVARCHAR(MAX) = NULL,
    @LastEditedByUserId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        IF @Slug IS NOT NULL AND EXISTS (SELECT 1 FROM KBArticles WHERE Slug = @Slug AND ArticleId != @ArticleId)
        BEGIN
            RAISERROR('Article slug already exists', 16, 1);
            RETURN;
        END
        
        DECLARE @CurrentStatus NVARCHAR(50);
        SELECT @CurrentStatus = Status FROM KBArticles WHERE ArticleId = @ArticleId;
        
        DECLARE @PublishedAt DATETIME2 = NULL;
        IF @Status = 'published' AND @CurrentStatus != 'published'
            SET @PublishedAt = GETUTCDATE();
        
        UPDATE KBArticles
        SET 
            Title = COALESCE(@Title, Title),
            Slug = COALESCE(@Slug, Slug),
            Content = COALESCE(@Content, Content),
            Summary = CASE WHEN @Summary IS NOT NULL THEN @Summary ELSE Summary END,
            CategoryId = COALESCE(@CategoryId, CategoryId),
            Status = COALESCE(@Status, Status),
            IsFeatured = COALESCE(@IsFeatured, IsFeatured),
            Tags = CASE WHEN @Tags IS NOT NULL THEN @Tags ELSE Tags END,
            RelatedArticles = CASE WHEN @RelatedArticles IS NOT NULL THEN @RelatedArticles ELSE RelatedArticles END,
            Attachments = CASE WHEN @Attachments IS NOT NULL THEN @Attachments ELSE Attachments END,
            PublishedAt = COALESCE(@PublishedAt, PublishedAt),
            LastEditedByUserId = COALESCE(@LastEditedByUserId, LastEditedByUserId),
            UpdatedAt = GETUTCDATE()
        WHERE ArticleId = @ArticleId;
        
        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR('Article not found', 16, 1);
            RETURN;
        END
        
        EXEC sp_GetKBArticleById @ArticleId;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Delete Article
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_DeleteKBArticle')
    DROP PROCEDURE sp_DeleteKBArticle;
GO

CREATE PROCEDURE sp_DeleteKBArticle
    @ArticleId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM KBArticles WHERE ArticleId = @ArticleId;
    
    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('Article not found', 16, 1);
        RETURN;
    END
    
    SELECT 1 AS Success;
END
GO

-- Search Articles
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_SearchKBArticles')
    DROP PROCEDURE sp_SearchKBArticles;
GO

CREATE PROCEDURE sp_SearchKBArticles
    @SearchQuery NVARCHAR(500),
    @CategoryId INT = NULL,
    @MaxResults INT = 20
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT TOP (@MaxResults)
        a.ArticleId,
        a.Title,
        a.Slug,
        a.Summary,
        a.CategoryId,
        c.CategoryName,
        a.ViewCount,
        a.HelpfulCount,
        a.PublishedAt
    FROM KBArticles a
    INNER JOIN KBCategories c ON a.CategoryId = c.CategoryId
    WHERE 
        a.Status = 'published'
        AND (@CategoryId IS NULL OR a.CategoryId = @CategoryId)
        AND (
            a.Title LIKE '%' + @SearchQuery + '%'
            OR a.Content LIKE '%' + @SearchQuery + '%'
            OR a.Summary LIKE '%' + @SearchQuery + '%'
            OR a.Tags LIKE '%' + @SearchQuery + '%'
        )
    ORDER BY 
        CASE WHEN a.Title LIKE '%' + @SearchQuery + '%' THEN 0 ELSE 1 END,
        a.ViewCount DESC,
        a.HelpfulCount DESC;
END
GO

-- Increment View Count
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_IncrementArticleView')
    DROP PROCEDURE sp_IncrementArticleView;
GO

CREATE PROCEDURE sp_IncrementArticleView
    @ArticleId INT,
    @UserId INT = NULL,
    @IPAddress NVARCHAR(50) = NULL,
    @UserAgent NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE KBArticles
    SET ViewCount = ViewCount + 1
    WHERE ArticleId = @ArticleId;
    
    INSERT INTO KBArticleViews (ArticleId, UserId, ViewedAt, IPAddress, UserAgent)
    VALUES (@ArticleId, @UserId, GETUTCDATE(), @IPAddress, @UserAgent);
END
GO

-- Submit Article Feedback
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_SubmitArticleFeedback')
    DROP PROCEDURE sp_SubmitArticleFeedback;
GO

CREATE PROCEDURE sp_SubmitArticleFeedback
    @ArticleId INT,
    @UserId INT = NULL,
    @IsHelpful BIT,
    @Comment NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        INSERT INTO KBArticleFeedback (ArticleId, UserId, IsHelpful, Comment, CreatedAt)
        VALUES (@ArticleId, @UserId, @IsHelpful, @Comment, GETUTCDATE());
        
        IF @IsHelpful = 1
            UPDATE KBArticles SET HelpfulCount = HelpfulCount + 1 WHERE ArticleId = @ArticleId;
        ELSE
            UPDATE KBArticles SET NotHelpfulCount = NotHelpfulCount + 1 WHERE ArticleId = @ArticleId;
        
        SELECT 1 AS Success;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- Log Search
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_LogKBSearch')
    DROP PROCEDURE sp_LogKBSearch;
GO

CREATE PROCEDURE sp_LogKBSearch
    @SearchQuery NVARCHAR(500),
    @ResultCount INT,
    @UserId INT = NULL,
    @ClickedArticleId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO KBSearchLog (SearchQuery, ResultCount, UserId, ClickedArticleId, SearchedAt)
    VALUES (@SearchQuery, @ResultCount, @UserId, @ClickedArticleId, GETUTCDATE());
END
GO

-- Get Popular Articles
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetPopularKBArticles')
    DROP PROCEDURE sp_GetPopularKBArticles;
GO

CREATE PROCEDURE sp_GetPopularKBArticles
    @TopN INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT TOP (@TopN)
        a.ArticleId,
        a.Title,
        a.Slug,
        a.Summary,
        a.CategoryId,
        c.CategoryName,
        a.ViewCount,
        a.HelpfulCount,
        a.PublishedAt
    FROM KBArticles a
    INNER JOIN KBCategories c ON a.CategoryId = c.CategoryId
    WHERE a.Status = 'published'
    ORDER BY a.ViewCount DESC, a.HelpfulCount DESC;
END
GO

-- Get KB Statistics
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetKBStatistics')
    DROP PROCEDURE sp_GetKBStatistics;
GO

CREATE PROCEDURE sp_GetKBStatistics
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        (SELECT COUNT(*) FROM KBCategories WHERE IsActive = 1) AS TotalCategories,
        (SELECT COUNT(*) FROM KBArticles WHERE Status = 'published') AS PublishedArticles,
        (SELECT COUNT(*) FROM KBArticles WHERE Status = 'draft') AS DraftArticles,
        (SELECT SUM(ViewCount) FROM KBArticles) AS TotalViews,
        (SELECT SUM(HelpfulCount) FROM KBArticles) AS TotalHelpfulVotes,
        (SELECT COUNT(*) FROM KBArticleFeedback) AS TotalFeedback,
        (SELECT COUNT(DISTINCT SearchQuery) FROM KBSearchLog) AS UniqueSearchQueries,
        (SELECT TOP 1 SearchQuery FROM KBSearchLog GROUP BY SearchQuery ORDER BY COUNT(*) DESC) AS TopSearchQuery;
END
GO

PRINT 'Phase 7: Knowledge Base System - Database setup completed successfully!';
GO
