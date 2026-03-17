using DevOpsTicketSystem.DTOs;
using DevOpsTicketSystem.Models;

namespace DevOpsTicketSystem.Repositories
{
    public interface IKnowledgeBaseRepository
    {
        // Categories
        Task<List<KBCategory>> GetAllCategoriesAsync(bool includeInactive = false);
        Task<KBCategory?> GetCategoryByIdAsync(int categoryId);
        Task<KBCategory> CreateCategoryAsync(CreateKBCategoryRequestDTO request, int createdByUserId);
        Task<KBCategory> UpdateCategoryAsync(int categoryId, UpdateKBCategoryRequestDTO request);
        
        // Articles
        Task<List<KBArticle>> GetAllArticlesAsync(string? status = null, int? categoryId = null, bool? isFeatured = null);
        Task<KBArticle?> GetArticleByIdAsync(int articleId);
        Task<KBArticle?> GetArticleBySlugAsync(string slug);
        Task<KBArticle> CreateArticleAsync(CreateKBArticleRequestDTO request, int authorUserId);
        Task<KBArticle> UpdateArticleAsync(int articleId, UpdateKBArticleRequestDTO request, int lastEditedByUserId);
        Task<bool> DeleteArticleAsync(int articleId);
        
        // Search & Discovery
        Task<List<KBArticleSummary>> SearchArticlesAsync(SearchKBArticlesRequestDTO request);
        Task<List<KBArticleSummary>> GetPopularArticlesAsync(int topN = 10);
        
        // Engagement
        Task IncrementArticleViewAsync(int articleId, int? userId, string? ipAddress, string? userAgent);
        Task SubmitArticleFeedbackAsync(SubmitArticleFeedbackRequestDTO request, int? userId);
        Task LogSearchAsync(LogKBSearchRequestDTO request, int? userId);
        
        // Statistics
        Task<KBStatistics> GetStatisticsAsync();
    }
}
