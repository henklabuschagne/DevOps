namespace DevOpsTicketSystem.Models
{
    public class TicketType
    {
        public int TicketTypeId { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public string TypeCode { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Category { get; set; }
        public string? Icon { get; set; }
        public string? Color { get; set; }
        public bool IsActive { get; set; }
        public bool RequiresApproval { get; set; }
        public string DefaultPriority { get; set; } = "medium";
        public string DefaultAssignmentMethod { get; set; } = "round-robin";
        public decimal? EstimatedResolutionHours { get; set; }
        public decimal? SLAResponseHours { get; set; }
        public decimal? SLAResolutionHours { get; set; }
        public string? CustomFieldsSchema { get; set; }
        public string? WorkflowSteps { get; set; }
        public string? AutoCategorizeKeywords { get; set; }
        public int? NotificationTemplateId { get; set; }
        public int DisplayOrder { get; set; }
        public int? CreatedByUserId { get; set; }
        public string? CreatedByUsername { get; set; }
        public string? CreatedByFullName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int TicketCount { get; set; }
    }

    public class ActiveTicketType
    {
        public int TicketTypeId { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public string TypeCode { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Category { get; set; }
        public string? Icon { get; set; }
        public string? Color { get; set; }
        public string DefaultPriority { get; set; } = "medium";
        public decimal? EstimatedResolutionHours { get; set; }
        public int DisplayOrder { get; set; }
    }

    public class TicketTypeField
    {
        public int FieldId { get; set; }
        public int TicketTypeId { get; set; }
        public string FieldName { get; set; } = string.Empty;
        public string FieldLabel { get; set; } = string.Empty;
        public string FieldType { get; set; } = string.Empty;
        public string? FieldOptions { get; set; }
        public bool IsRequired { get; set; }
        public string? ValidationRules { get; set; }
        public string? DefaultValue { get; set; }
        public string? Placeholder { get; set; }
        public string? HelpText { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class TicketTypeSuggestion
    {
        public int TicketTypeId { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public string TypeCode { get; set; } = string.Empty;
        public string? Category { get; set; }
        public string? Icon { get; set; }
        public string? Color { get; set; }
        public decimal Confidence { get; set; }
    }

    public class TicketCategorizationLog
    {
        public int LogId { get; set; }
        public int TicketId { get; set; }
        public int? SuggestedTypeId { get; set; }
        public decimal? Confidence { get; set; }
        public string CategorizationMethod { get; set; } = string.Empty;
        public string? AIModelVersion { get; set; }
        public string? MatchedKeywords { get; set; }
        public bool? IsAccepted { get; set; }
        public int? AcceptedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class TicketTypeStatistics
    {
        public int TicketTypeId { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public string TypeCode { get; set; } = string.Empty;
        public string? Category { get; set; }
        public string? Color { get; set; }
        public int TotalTickets { get; set; }
        public int ActiveTickets { get; set; }
        public int ResolvedTickets { get; set; }
        public int ClosedTickets { get; set; }
        public decimal? AvgResolutionHours { get; set; }
    }
}
