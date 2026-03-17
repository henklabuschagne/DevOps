namespace DevOpsTicketSystem.Models
{
    public class KBCategory
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string CategorySlug { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? ParentCategoryId { get; set; }
        public string? ParentCategoryName { get; set; }
        public string? Icon { get; set; }
        public string? Color { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public int? CreatedByUserId { get; set; }
        public string? CreatedByUsername { get; set; }
        public string? CreatedByFullName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int ArticleCount { get; set; }
    }

    public class KBArticle
    {
        public int ArticleId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string? Summary { get; set; }
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public string? CategorySlug { get; set; }
        public string Status { get; set; } = "draft";
        public bool IsFeatured { get; set; }
        public int ViewCount { get; set; }
        public int HelpfulCount { get; set; }
        public int NotHelpfulCount { get; set; }
        public string? Tags { get; set; }
        public string? RelatedArticles { get; set; }
        public string? Attachments { get; set; }
        public DateTime? PublishedAt { get; set; }
        public int AuthorUserId { get; set; }
        public string? AuthorUsername { get; set; }
        public string? AuthorFullName { get; set; }
        public int? LastEditedByUserId { get; set; }
        public string? LastEditedByUsername { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class KBArticleSummary
    {
        public int ArticleId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Summary { get; set; }
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public int ViewCount { get; set; }
        public int HelpfulCount { get; set; }
        public DateTime? PublishedAt { get; set; }
    }

    public class KBArticleFeedback
    {
        public int FeedbackId { get; set; }
        public int ArticleId { get; set; }
        public int? UserId { get; set; }
        public bool IsHelpful { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class KBArticleView
    {
        public int ViewId { get; set; }
        public int ArticleId { get; set; }
        public int? UserId { get; set; }
        public DateTime ViewedAt { get; set; }
        public string? IPAddress { get; set; }
        public string? UserAgent { get; set; }
    }

    public class KBSearchLog
    {
        public int SearchId { get; set; }
        public string SearchQuery { get; set; } = string.Empty;
        public int ResultCount { get; set; }
        public int? UserId { get; set; }
        public int? ClickedArticleId { get; set; }
        public DateTime SearchedAt { get; set; }
    }

    public class KBStatistics
    {
        public int TotalCategories { get; set; }
        public int PublishedArticles { get; set; }
        public int DraftArticles { get; set; }
        public int TotalViews { get; set; }
        public int TotalHelpfulVotes { get; set; }
        public int TotalFeedback { get; set; }
        public int UniqueSearchQueries { get; set; }
        public string? TopSearchQuery { get; set; }
    }
}
