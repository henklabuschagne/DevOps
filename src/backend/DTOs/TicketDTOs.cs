using System.ComponentModel.DataAnnotations;

namespace DevOpsTicketSystem.DTOs
{
    // Get Tickets Request (Pagination and Filtering)
    public class GetTicketsRequestDTO
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 50;
        public string? SearchTerm { get; set; }
        public string? Status { get; set; }
        public string? Priority { get; set; }
        public int? AssignedToUserId { get; set; }
        public int? CreatedByUserId { get; set; }
        public int? ClientId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    // Ticket Response DTO
    public class TicketResponseDTO
    {
        public int TicketId { get; set; }
        public string TicketNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int? TicketTypeId { get; set; }
        public int? ClientId { get; set; }
        public string? ClientName { get; set; }
        public string? ClientCode { get; set; }
        public string Priority { get; set; } = "medium";
        public string Status { get; set; } = "open";
        public int? AssignedToUserId { get; set; }
        public string? AssignedToUsername { get; set; }
        public string? AssignedToFullName { get; set; }
        public string? AssignedToEmail { get; set; }
        public int CreatedByUserId { get; set; }
        public string? CreatedByUsername { get; set; }
        public string? CreatedByFullName { get; set; }
        public string? CreatedByEmail { get; set; }
        public string? ZohoDeskTicketId { get; set; }
        public string? CustomFields { get; set; }
        public decimal? EstimatedHours { get; set; }
        public decimal? ActualHours { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public DateTime? ClosedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int CommentCount { get; set; }
        public int AttachmentCount { get; set; }
    }

    // Paginated Tickets Response
    public class PaginatedTicketsResponseDTO
    {
        public List<TicketResponseDTO> Tickets { get; set; } = new List<TicketResponseDTO>();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }

    // Create Ticket Request
    public class CreateTicketRequestDTO
    {
        [Required]
        [StringLength(500, MinimumLength = 5)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(int.MaxValue, MinimumLength = 10)]
        public string Description { get; set; } = string.Empty;

        public int? TicketTypeId { get; set; }

        public int? ClientId { get; set; }

        [Required]
        [RegularExpression("^(low|medium|high|critical)$")]
        public string Priority { get; set; } = "medium";

        public int? AssignedToUserId { get; set; }

        public string? CustomFields { get; set; }

        [Range(0, 1000)]
        public decimal? EstimatedHours { get; set; }

        public DateTime? DueDate { get; set; }

        public bool AutoAssign { get; set; } = false;
    }

    // Update Ticket Request
    public class UpdateTicketRequestDTO
    {
        [StringLength(500, MinimumLength = 5)]
        public string? Title { get; set; }

        [StringLength(int.MaxValue, MinimumLength = 10)]
        public string? Description { get; set; }

        public int? TicketTypeId { get; set; }

        public int? ClientId { get; set; }

        [RegularExpression("^(low|medium|high|critical)$")]
        public string? Priority { get; set; }

        [RegularExpression("^(open|assigned|in-progress|pending|resolved|closed|cancelled)$")]
        public string? Status { get; set; }

        public int? AssignedToUserId { get; set; }

        public string? CustomFields { get; set; }

        [Range(0, 1000)]
        public decimal? EstimatedHours { get; set; }

        [Range(0, 10000)]
        public decimal? ActualHours { get; set; }

        public DateTime? DueDate { get; set; }

        public string? ZohoDeskTicketId { get; set; }
    }

    // Ticket Comment DTOs
    public class TicketCommentDTO
    {
        public int CommentId { get; set; }
        public int TicketId { get; set; }
        public int UserId { get; set; }
        public string? Username { get; set; }
        public string? FullName { get; set; }
        public string Comment { get; set; } = string.Empty;
        public bool IsInternal { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class AddTicketCommentRequestDTO
    {
        [Required]
        [StringLength(int.MaxValue, MinimumLength = 1)]
        public string Comment { get; set; } = string.Empty;

        public bool IsInternal { get; set; } = false;
    }

    // Ticket History DTO
    public class TicketHistoryDTO
    {
        public int HistoryId { get; set; }
        public int TicketId { get; set; }
        public int UserId { get; set; }
        public string? Username { get; set; }
        public string? FullName { get; set; }
        public string Action { get; set; } = string.Empty;
        public string? FieldName { get; set; }
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    // Ticket Statistics
    public class TicketStatisticsDTO
    {
        public int TotalTickets { get; set; }
        public int OpenTickets { get; set; }
        public int AssignedTickets { get; set; }
        public int InProgressTickets { get; set; }
        public int PendingTickets { get; set; }
        public int ResolvedTickets { get; set; }
        public int ClosedTickets { get; set; }
        public int CriticalTickets { get; set; }
        public int HighPriorityTickets { get; set; }
    }

    // Bulk Update Ticket Status Request
    public class BulkUpdateTicketStatusRequestDTO
    {
        [Required]
        public List<int> TicketIds { get; set; } = new List<int>();

        [Required]
        [RegularExpression("^(open|assigned|in-progress|pending|resolved|closed|cancelled)$")]
        public string Status { get; set; } = string.Empty;
    }

    // Next DevOps User DTO
    public class NextDevOpsUserDTO
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int AssignedTicketCount { get; set; }
    }

    // Assign Ticket Request
    public class AssignTicketRequestDTO
    {
        public int? UserId { get; set; }
        public bool AutoAssign { get; set; } = false;
    }
}
