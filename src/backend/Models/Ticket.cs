namespace DevOpsTicketSystem.Models
{
    public class Ticket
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

    public class TicketComment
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

    public class TicketHistory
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

    public class TicketAttachment
    {
        public int AttachmentId { get; set; }
        public int TicketId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string? FileType { get; set; }
        public string FileUrl { get; set; } = string.Empty;
        public int UploadedByUserId { get; set; }
        public DateTime UploadedAt { get; set; }
    }
}
