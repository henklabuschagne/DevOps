using System.Data;
using System.Data.SqlClient;
using Dapper;
using DevOpsTicketSystem.DTOs;
using DevOpsTicketSystem.Models;
using Microsoft.Extensions.Configuration;

namespace DevOpsTicketSystem.Repositories
{
    public class KnowledgeBaseRepository : IKnowledgeBaseRepository
    {
        private readonly string _connectionString;

        public KnowledgeBaseRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new ArgumentNullException("Connection string not found");
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public async Task<List<KBCategory>> GetAllCategoriesAsync(bool includeInactive = false)
        {
            using var connection = CreateConnection();
            var categories = await connection.QueryAsync<KBCategory>(
                "sp_GetAllKBCategories",
                new { IncludeInactive = includeInactive },
                commandType: CommandType.StoredProcedure
            );

            return categories.ToList();
        }

        public async Task<KBCategory?> GetCategoryByIdAsync(int categoryId)
        {
            using var connection = CreateConnection();
            var category = await connection.QueryFirstOrDefaultAsync<KBCategory>(
                "sp_GetKBCategoryById",
                new { CategoryId = categoryId },
                commandType: CommandType.StoredProcedure
            );

            return category;
        }

        public async Task<KBCategory> CreateCategoryAsync(CreateKBCategoryRequestDTO request, int createdByUserId)
        {
            using var connection = CreateConnection();
            
            var parameters = new DynamicParameters();
            parameters.Add("@CategoryName", request.CategoryName);
            parameters.Add("@CategorySlug", request.CategorySlug);
            parameters.Add("@Description", request.Description);
            parameters.Add("@ParentCategoryId", request.ParentCategoryId);
            parameters.Add("@Icon", request.Icon);
            parameters.Add("@Color", request.Color);
            parameters.Add("@DisplayOrder", request.DisplayOrder);
            parameters.Add("@IsActive", request.IsActive);
            parameters.Add("@CreatedByUserId", createdByUserId);
            parameters.Add("@CategoryId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var category = await connection.QueryFirstOrDefaultAsync<KBCategory>(
                "sp_CreateKBCategory",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return category ?? throw new Exception("Failed to create category");
        }

        public async Task<KBCategory> UpdateCategoryAsync(int categoryId, UpdateKBCategoryRequestDTO request)
        {
            using var connection = CreateConnection();
            
            var parameters = new
            {
                CategoryId = categoryId,
                CategoryName = request.CategoryName,
                CategorySlug = request.CategorySlug,
                Description = request.Description,
                ParentCategoryId = request.ParentCategoryId,
                Icon = request.Icon,
                Color = request.Color,
                DisplayOrder = request.DisplayOrder,
                IsActive = request.IsActive
            };

            var category = await connection.QueryFirstOrDefaultAsync<KBCategory>(
                "sp_UpdateKBCategory",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return category ?? throw new Exception("Category not found or update failed");
        }

        public async Task<List<KBArticle>> GetAllArticlesAsync(string? status = null, int? categoryId = null, bool? isFeatured = null)
        {
            using var connection = CreateConnection();
            var articles = await connection.QueryAsync<KBArticle>(
                "sp_GetAllKBArticles",
                new { Status = status, CategoryId = categoryId, IsFeatured = isFeatured },
                commandType: CommandType.StoredProcedure
            );

            return articles.ToList();
        }

        public async Task<KBArticle?> GetArticleByIdAsync(int articleId)
        {
            using var connection = CreateConnection();
            var article = await connection.QueryFirstOrDefaultAsync<KBArticle>(
                "sp_GetKBArticleById",
                new { ArticleId = articleId },
                commandType: CommandType.StoredProcedure
            );

            return article;
        }

        public async Task<KBArticle?> GetArticleBySlugAsync(string slug)
        {
            using var connection = CreateConnection();
            var article = await connection.QueryFirstOrDefaultAsync<KBArticle>(
                "sp_GetKBArticleBySlug",
                new { Slug = slug },
                commandType: CommandType.StoredProcedure
            );

            return article;
        }

        public async Task<KBArticle> CreateArticleAsync(CreateKBArticleRequestDTO request, int authorUserId)
        {
            using var connection = CreateConnection();
            
            var parameters = new DynamicParameters();
            parameters.Add("@Title", request.Title);
            parameters.Add("@Slug", request.Slug);
            parameters.Add("@Content", request.Content);
            parameters.Add("@Summary", request.Summary);
            parameters.Add("@CategoryId", request.CategoryId);
            parameters.Add("@Status", request.Status);
            parameters.Add("@IsFeatured", request.IsFeatured);
            parameters.Add("@Tags", request.Tags);
            parameters.Add("@RelatedArticles", request.RelatedArticles);
            parameters.Add("@Attachments", request.Attachments);
            parameters.Add("@AuthorUserId", authorUserId);
            parameters.Add("@ArticleId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var article = await connection.QueryFirstOrDefaultAsync<KBArticle>(
                "sp_CreateKBArticle",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return article ?? throw new Exception("Failed to create article");
        }

        public async Task<KBArticle> UpdateArticleAsync(int articleId, UpdateKBArticleRequestDTO request, int lastEditedByUserId)
        {
            using var connection = CreateConnection();
            
            var parameters = new
            {
                ArticleId = articleId,
                Title = request.Title,
                Slug = request.Slug,
                Content = request.Content,
                Summary = request.Summary,
                CategoryId = request.CategoryId,
                Status = request.Status,
                IsFeatured = request.IsFeatured,
                Tags = request.Tags,
                RelatedArticles = request.RelatedArticles,
                Attachments = request.Attachments,
                LastEditedByUserId = lastEditedByUserId
            };

            var article = await connection.QueryFirstOrDefaultAsync<KBArticle>(
                "sp_UpdateKBArticle",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return article ?? throw new Exception("Article not found or update failed");
        }

        public async Task<bool> DeleteArticleAsync(int articleId)
        {
            using var connection = CreateConnection();
            
            var result = await connection.QueryFirstOrDefaultAsync<int>(
                "sp_DeleteKBArticle",
                new { ArticleId = articleId },
                commandType: CommandType.StoredProcedure
            );

            return result == 1;
        }

        public async Task<List<KBArticleSummary>> SearchArticlesAsync(SearchKBArticlesRequestDTO request)
        {
            using var connection = CreateConnection();
            var articles = await connection.QueryAsync<KBArticleSummary>(
                "sp_SearchKBArticles",
                new 
                { 
                    SearchQuery = request.SearchQuery, 
                    CategoryId = request.CategoryId,
                    MaxResults = request.MaxResults
                },
                commandType: CommandType.StoredProcedure
            );

            return articles.ToList();
        }

        public async Task<List<KBArticleSummary>> GetPopularArticlesAsync(int topN = 10)
        {
            using var connection = CreateConnection();
            var articles = await connection.QueryAsync<KBArticleSummary>(
                "sp_GetPopularKBArticles",
                new { TopN = topN },
                commandType: CommandType.StoredProcedure
            );

            return articles.ToList();
        }

        public async Task IncrementArticleViewAsync(int articleId, int? userId, string? ipAddress, string? userAgent)
        {
            using var connection = CreateConnection();
            
            await connection.ExecuteAsync(
                "sp_IncrementArticleView",
                new 
                { 
                    ArticleId = articleId, 
                    UserId = userId,
                    IPAddress = ipAddress,
                    UserAgent = userAgent
                },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task SubmitArticleFeedbackAsync(SubmitArticleFeedbackRequestDTO request, int? userId)
        {
            using var connection = CreateConnection();
            
            await connection.ExecuteAsync(
                "sp_SubmitArticleFeedback",
                new 
                { 
                    ArticleId = request.ArticleId,
                    UserId = userId,
                    IsHelpful = request.IsHelpful,
                    Comment = request.Comment
                },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task LogSearchAsync(LogKBSearchRequestDTO request, int? userId)
        {
            using var connection = CreateConnection();
            
            await connection.ExecuteAsync(
                "sp_LogKBSearch",
                new 
                { 
                    SearchQuery = request.SearchQuery,
                    ResultCount = request.ResultCount,
                    UserId = userId,
                    ClickedArticleId = request.ClickedArticleId
                },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<KBStatistics> GetStatisticsAsync()
        {
            using var connection = CreateConnection();
            var statistics = await connection.QueryFirstOrDefaultAsync<KBStatistics>(
                "sp_GetKBStatistics",
                commandType: CommandType.StoredProcedure
            );

            return statistics ?? new KBStatistics();
        }
    }
}
