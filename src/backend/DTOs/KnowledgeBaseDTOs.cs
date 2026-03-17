using System.ComponentModel.DataAnnotations;

namespace DevOpsTicketSystem.DTOs
{
    // KB Category Response DTO
    public class KBCategoryResponseDTO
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

    // Create KB Category Request
    public class CreateKBCategoryRequestDTO
    {
        [Required]
        [StringLength(200, MinimumLength = 2)]
        public string CategoryName { get; set; } = string.Empty;

        [Required]
        [StringLength(200, MinimumLength = 2)]
        [RegularExpression(@"^[a-z0-9-]+$", ErrorMessage = "Slug can only contain lowercase letters, numbers, and hyphens")]
        public string CategorySlug { get; set; } = string.Empty;

        [StringLength(int.MaxValue)]
        public string? Description { get; set; }

        public int? ParentCategoryId { get; set; }

        [StringLength(100)]
        public string? Icon { get; set; }

        [StringLength(50)]
        public string? Color { get; set; }

        public int DisplayOrder { get; set; } = 0;

        public bool IsActive { get; set; } = true;
    }

    // Update KB Category Request
    public class UpdateKBCategoryRequestDTO
    {
        [StringLength(200, MinimumLength = 2)]
        public string? CategoryName { get; set; }

        [StringLength(200, MinimumLength = 2)]
        [RegularExpression(@"^[a-z0-9-]+$", ErrorMessage = "Slug can only contain lowercase letters, numbers, and hyphens")]
        public string? CategorySlug { get; set; }

        [StringLength(int.MaxValue)]
        public string? Description { get; set; }

        public int? ParentCategoryId { get; set; }

        [StringLength(100)]
        public string? Icon { get; set; }

        [StringLength(50)]
        public string? Color { get; set; }

        public int? DisplayOrder { get; set; }

        public bool? IsActive { get; set; }
    }

    // KB Article Response DTO
    public class KBArticleResponseDTO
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

    // KB Article Summary DTO
    public class KBArticleSummaryDTO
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

    // Create KB Article Request
    public class CreateKBArticleRequestDTO
    {
        [Required]
        [StringLength(500, MinimumLength = 5)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(500, MinimumLength = 5)]
        [RegularExpression(@"^[a-z0-9-]+$", ErrorMessage = "Slug can only contain lowercase letters, numbers, and hyphens")]
        public string Slug { get; set; } = string.Empty;

        [Required]
        [StringLength(int.MaxValue, MinimumLength = 10)]
        public string Content { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Summary { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [RegularExpression("^(draft|published|archived)$")]
        public string Status { get; set; } = "draft";

        public bool IsFeatured { get; set; } = false;

        public string? Tags { get; set; }

        public string? RelatedArticles { get; set; }

        public string? Attachments { get; set; }
    }

    // Update KB Article Request
    public class UpdateKBArticleRequestDTO
    {
        [StringLength(500, MinimumLength = 5)]
        public string? Title { get; set; }

        [StringLength(500, MinimumLength = 5)]
        [RegularExpression(@"^[a-z0-9-]+$", ErrorMessage = "Slug can only contain lowercase letters, numbers, and hyphens")]
        public string? Slug { get; set; }

        [StringLength(int.MaxValue, MinimumLength = 10)]
        public string? Content { get; set; }

        [StringLength(1000)]
        public string? Summary { get; set; }

        public int? CategoryId { get; set; }

        [RegularExpression("^(draft|published|archived)$")]
        public string? Status { get; set; }

        public bool? IsFeatured { get; set; }

        public string? Tags { get; set; }

        public string? RelatedArticles { get; set; }

        public string? Attachments { get; set; }
    }

    // Search KB Articles Request
    public class SearchKBArticlesRequestDTO
    {
        [Required]
        [StringLength(500, MinimumLength = 2)]
        public string SearchQuery { get; set; } = string.Empty;

        public int? CategoryId { get; set; }

        [Range(1, 100)]
        public int MaxResults { get; set; } = 20;
    }

    // Submit Article Feedback Request
    public class SubmitArticleFeedbackRequestDTO
    {
        [Required]
        public int ArticleId { get; set; }

        [Required]
        public bool IsHelpful { get; set; }

        [StringLength(int.MaxValue)]
        public string? Comment { get; set; }
    }

    // Increment Article View Request
    public class IncrementArticleViewRequestDTO
    {
        [Required]
        public int ArticleId { get; set; }
    }

    // Log KB Search Request
    public class LogKBSearchRequestDTO
    {
        [Required]
        public string SearchQuery { get; set; } = string.Empty;

        [Required]
        public int ResultCount { get; set; }

        public int? ClickedArticleId { get; set; }
    }

    // KB Statistics DTO
    public class KBStatisticsDTO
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
