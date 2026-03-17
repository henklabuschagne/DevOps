using DevOpsTicketSystem.DTOs;
using DevOpsTicketSystem.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DevOpsTicketSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class KnowledgeBaseController : ControllerBase
    {
        private readonly IKnowledgeBaseRepository _kbRepository;
        private readonly IUserRepository _userRepository;

        public KnowledgeBaseController(
            IKnowledgeBaseRepository kbRepository,
            IUserRepository userRepository)
        {
            _kbRepository = kbRepository;
            _userRepository = userRepository;
        }

        // ===== CATEGORIES =====

        // GET: api/knowledgebase/categories
        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories([FromQuery] bool includeInactive = false)
        {
            try
            {
                var categories = await _kbRepository.GetAllCategoriesAsync(includeInactive);

                var categoryDTOs = categories.Select(MapToKBCategoryResponseDTO).ToList();

                return Ok(ApiResponse<List<KBCategoryResponseDTO>>.SuccessResponse(categoryDTOs));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving categories", ex.Message));
            }
        }

        // GET: api/knowledgebase/categories/{id}
        [HttpGet("categories/{id}")]
        public async Task<IActionResult> GetCategory(int id)
        {
            try
            {
                var category = await _kbRepository.GetCategoryByIdAsync(id);
                if (category == null)
                {
                    return NotFound(ApiResponse.ErrorResponse("Category not found"));
                }

                var categoryDTO = MapToKBCategoryResponseDTO(category);
                return Ok(ApiResponse<KBCategoryResponseDTO>.SuccessResponse(categoryDTO));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving category", ex.Message));
            }
        }

        // POST: api/knowledgebase/categories
        [HttpPost("categories")]
        [Authorize(Roles = "admin,devops")]
        public async Task<IActionResult> CreateCategory([FromBody] CreateKBCategoryRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request", 
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            try
            {
                var currentUserId = GetCurrentUserId();
                var category = await _kbRepository.CreateCategoryAsync(request, currentUserId);

                // Create audit log
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _userRepository.CreateAuditLogAsync(
                    currentUserId,
                    "KB_CATEGORY_CREATED",
                    "KBCategory",
                    category.CategoryId.ToString(),
                    null,
                    System.Text.Json.JsonSerializer.Serialize(request),
                    ipAddress
                );

                var categoryDTO = MapToKBCategoryResponseDTO(category);

                return CreatedAtAction(nameof(GetCategory), new { id = category.CategoryId }, 
                    ApiResponse<KBCategoryResponseDTO>.SuccessResponse(categoryDTO, "Category created successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error creating category", ex.Message));
            }
        }

        // PUT: api/knowledgebase/categories/{id}
        [HttpPut("categories/{id}")]
        [Authorize(Roles = "admin,devops")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpdateKBCategoryRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request", 
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            try
            {
                var updatedCategory = await _kbRepository.UpdateCategoryAsync(id, request);

                var currentUserId = GetCurrentUserId();
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _userRepository.CreateAuditLogAsync(
                    currentUserId,
                    "KB_CATEGORY_UPDATED",
                    "KBCategory",
                    id.ToString(),
                    null,
                    System.Text.Json.JsonSerializer.Serialize(request),
                    ipAddress
                );

                var categoryDTO = MapToKBCategoryResponseDTO(updatedCategory);
                return Ok(ApiResponse<KBCategoryResponseDTO>.SuccessResponse(categoryDTO, "Category updated successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error updating category", ex.Message));
            }
        }

        // ===== ARTICLES =====

        // GET: api/knowledgebase/articles
        [HttpGet("articles")]
        public async Task<IActionResult> GetArticles(
            [FromQuery] string? status = null, 
            [FromQuery] int? categoryId = null,
            [FromQuery] bool? isFeatured = null)
        {
            try
            {
                var articles = await _kbRepository.GetAllArticlesAsync(status, categoryId, isFeatured);

                var articleDTOs = articles.Select(MapToKBArticleResponseDTO).ToList();

                return Ok(ApiResponse<List<KBArticleResponseDTO>>.SuccessResponse(articleDTOs));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving articles", ex.Message));
            }
        }

        // GET: api/knowledgebase/articles/{id}
        [HttpGet("articles/{id}")]
        public async Task<IActionResult> GetArticle(int id)
        {
            try
            {
                var article = await _kbRepository.GetArticleByIdAsync(id);
                if (article == null)
                {
                    return NotFound(ApiResponse.ErrorResponse("Article not found"));
                }

                var articleDTO = MapToKBArticleResponseDTO(article);
                return Ok(ApiResponse<KBArticleResponseDTO>.SuccessResponse(articleDTO));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving article", ex.Message));
            }
        }

        // GET: api/knowledgebase/articles/slug/{slug}
        [HttpGet("articles/slug/{slug}")]
        public async Task<IActionResult> GetArticleBySlug(string slug)
        {
            try
            {
                var article = await _kbRepository.GetArticleBySlugAsync(slug);
                if (article == null)
                {
                    return NotFound(ApiResponse.ErrorResponse("Article not found"));
                }

                var articleDTO = MapToKBArticleResponseDTO(article);
                return Ok(ApiResponse<KBArticleResponseDTO>.SuccessResponse(articleDTO));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving article", ex.Message));
            }
        }

        // POST: api/knowledgebase/articles
        [HttpPost("articles")]
        [Authorize(Roles = "admin,devops")]
        public async Task<IActionResult> CreateArticle([FromBody] CreateKBArticleRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request", 
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            try
            {
                var currentUserId = GetCurrentUserId();
                var article = await _kbRepository.CreateArticleAsync(request, currentUserId);

                // Create audit log
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _userRepository.CreateAuditLogAsync(
                    currentUserId,
                    "KB_ARTICLE_CREATED",
                    "KBArticle",
                    article.ArticleId.ToString(),
                    null,
                    System.Text.Json.JsonSerializer.Serialize(request),
                    ipAddress
                );

                var articleDTO = MapToKBArticleResponseDTO(article);

                return CreatedAtAction(nameof(GetArticle), new { id = article.ArticleId }, 
                    ApiResponse<KBArticleResponseDTO>.SuccessResponse(articleDTO, "Article created successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error creating article", ex.Message));
            }
        }

        // PUT: api/knowledgebase/articles/{id}
        [HttpPut("articles/{id}")]
        [Authorize(Roles = "admin,devops")]
        public async Task<IActionResult> UpdateArticle(int id, [FromBody] UpdateKBArticleRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request", 
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            try
            {
                var currentUserId = GetCurrentUserId();
                var updatedArticle = await _kbRepository.UpdateArticleAsync(id, request, currentUserId);

                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _userRepository.CreateAuditLogAsync(
                    currentUserId,
                    "KB_ARTICLE_UPDATED",
                    "KBArticle",
                    id.ToString(),
                    null,
                    System.Text.Json.JsonSerializer.Serialize(request),
                    ipAddress
                );

                var articleDTO = MapToKBArticleResponseDTO(updatedArticle);
                return Ok(ApiResponse<KBArticleResponseDTO>.SuccessResponse(articleDTO, "Article updated successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error updating article", ex.Message));
            }
        }

        // DELETE: api/knowledgebase/articles/{id}
        [HttpDelete("articles/{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> DeleteArticle(int id)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var success = await _kbRepository.DeleteArticleAsync(id);

                if (success)
                {
                    var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                    await _userRepository.CreateAuditLogAsync(
                        currentUserId,
                        "KB_ARTICLE_DELETED",
                        "KBArticle",
                        id.ToString(),
                        null,
                        null,
                        ipAddress
                    );

                    return Ok(ApiResponse<object>.SuccessResponse(null, "Article deleted successfully"));
                }
                else
                {
                    return NotFound(ApiResponse.ErrorResponse("Article not found"));
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error deleting article", ex.Message));
            }
        }

        // ===== SEARCH & DISCOVERY =====

        // POST: api/knowledgebase/search
        [HttpPost("search")]
        public async Task<IActionResult> SearchArticles([FromBody] SearchKBArticlesRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request"));
            }

            try
            {
                var articles = await _kbRepository.SearchArticlesAsync(request);

                // Log the search
                var userId = GetCurrentUserIdOrNull();
                await _kbRepository.LogSearchAsync(new LogKBSearchRequestDTO
                {
                    SearchQuery = request.SearchQuery,
                    ResultCount = articles.Count
                }, userId);

                var articleDTOs = articles.Select(a => new KBArticleSummaryDTO
                {
                    ArticleId = a.ArticleId,
                    Title = a.Title,
                    Slug = a.Slug,
                    Summary = a.Summary,
                    CategoryId = a.CategoryId,
                    CategoryName = a.CategoryName,
                    ViewCount = a.ViewCount,
                    HelpfulCount = a.HelpfulCount,
                    PublishedAt = a.PublishedAt
                }).ToList();

                return Ok(ApiResponse<List<KBArticleSummaryDTO>>.SuccessResponse(articleDTOs));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error searching articles", ex.Message));
            }
        }

        // GET: api/knowledgebase/popular
        [HttpGet("popular")]
        public async Task<IActionResult> GetPopularArticles([FromQuery] int topN = 10)
        {
            try
            {
                var articles = await _kbRepository.GetPopularArticlesAsync(topN);

                var articleDTOs = articles.Select(a => new KBArticleSummaryDTO
                {
                    ArticleId = a.ArticleId,
                    Title = a.Title,
                    Slug = a.Slug,
                    Summary = a.Summary,
                    CategoryId = a.CategoryId,
                    CategoryName = a.CategoryName,
                    ViewCount = a.ViewCount,
                    HelpfulCount = a.HelpfulCount,
                    PublishedAt = a.PublishedAt
                }).ToList();

                return Ok(ApiResponse<List<KBArticleSummaryDTO>>.SuccessResponse(articleDTOs));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving popular articles", ex.Message));
            }
        }

        // ===== ENGAGEMENT =====

        // POST: api/knowledgebase/articles/{id}/view
        [HttpPost("articles/{id}/view")]
        public async Task<IActionResult> IncrementArticleView(int id)
        {
            try
            {
                var userId = GetCurrentUserIdOrNull();
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                var userAgent = Request.Headers["User-Agent"].ToString();

                await _kbRepository.IncrementArticleViewAsync(id, userId, ipAddress, userAgent);

                return Ok(ApiResponse<object>.SuccessResponse(null, "View recorded"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error recording view", ex.Message));
            }
        }

        // POST: api/knowledgebase/articles/feedback
        [HttpPost("articles/feedback")]
        public async Task<IActionResult> SubmitFeedback([FromBody] SubmitArticleFeedbackRequestDTO request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse.ErrorResponse("Invalid request"));
            }

            try
            {
                var userId = GetCurrentUserIdOrNull();
                await _kbRepository.SubmitArticleFeedbackAsync(request, userId);

                return Ok(ApiResponse<object>.SuccessResponse(null, "Feedback submitted successfully"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error submitting feedback", ex.Message));
            }
        }

        // ===== STATISTICS =====

        // GET: api/knowledgebase/statistics
        [HttpGet("statistics")]
        [Authorize(Roles = "admin,devops")]
        public async Task<IActionResult> GetStatistics()
        {
            try
            {
                var statistics = await _kbRepository.GetStatisticsAsync();

                var statsDTO = new KBStatisticsDTO
                {
                    TotalCategories = statistics.TotalCategories,
                    PublishedArticles = statistics.PublishedArticles,
                    DraftArticles = statistics.DraftArticles,
                    TotalViews = statistics.TotalViews,
                    TotalHelpfulVotes = statistics.TotalHelpfulVotes,
                    TotalFeedback = statistics.TotalFeedback,
                    UniqueSearchQueries = statistics.UniqueSearchQueries,
                    TopSearchQuery = statistics.TopSearchQuery
                };

                return Ok(ApiResponse<KBStatisticsDTO>.SuccessResponse(statsDTO));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse.ErrorResponse("Error retrieving statistics", ex.Message));
            }
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");
        }

        private int? GetCurrentUserIdOrNull()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return userIdClaim != null ? int.Parse(userIdClaim) : null;
        }

        private KBCategoryResponseDTO MapToKBCategoryResponseDTO(Models.KBCategory category)
        {
            return new KBCategoryResponseDTO
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                CategorySlug = category.CategorySlug,
                Description = category.Description,
                ParentCategoryId = category.ParentCategoryId,
                ParentCategoryName = category.ParentCategoryName,
                Icon = category.Icon,
                Color = category.Color,
                DisplayOrder = category.DisplayOrder,
                IsActive = category.IsActive,
                CreatedByUserId = category.CreatedByUserId,
                CreatedByUsername = category.CreatedByUsername,
                CreatedByFullName = category.CreatedByFullName,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt,
                ArticleCount = category.ArticleCount
            };
        }

        private KBArticleResponseDTO MapToKBArticleResponseDTO(Models.KBArticle article)
        {
            return new KBArticleResponseDTO
            {
                ArticleId = article.ArticleId,
                Title = article.Title,
                Slug = article.Slug,
                Content = article.Content,
                Summary = article.Summary,
                CategoryId = article.CategoryId,
                CategoryName = article.CategoryName,
                CategorySlug = article.CategorySlug,
                Status = article.Status,
                IsFeatured = article.IsFeatured,
                ViewCount = article.ViewCount,
                HelpfulCount = article.HelpfulCount,
                NotHelpfulCount = article.NotHelpfulCount,
                Tags = article.Tags,
                RelatedArticles = article.RelatedArticles,
                Attachments = article.Attachments,
                PublishedAt = article.PublishedAt,
                AuthorUserId = article.AuthorUserId,
                AuthorUsername = article.AuthorUsername,
                AuthorFullName = article.AuthorFullName,
                LastEditedByUserId = article.LastEditedByUserId,
                LastEditedByUsername = article.LastEditedByUsername,
                CreatedAt = article.CreatedAt,
                UpdatedAt = article.UpdatedAt
            };
        }
    }
}
