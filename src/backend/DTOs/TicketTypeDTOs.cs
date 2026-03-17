using System.ComponentModel.DataAnnotations;

namespace DevOpsTicketSystem.DTOs
{
    // Ticket Type Response DTO
    public class TicketTypeResponseDTO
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

    // Active Ticket Type DTO
    public class ActiveTicketTypeDTO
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

    // Create Ticket Type Request
    public class CreateTicketTypeRequestDTO
    {
        [Required]
        [StringLength(200, MinimumLength = 2)]
        public string TypeName { get; set; } = string.Empty;

        [Required]
        [StringLength(50, MinimumLength = 2)]
        [RegularExpression(@"^[a-zA-Z0-9_-]+$", ErrorMessage = "Type code can only contain letters, numbers, hyphens and underscores")]
        public string TypeCode { get; set; } = string.Empty;

        [StringLength(int.MaxValue)]
        public string? Description { get; set; }

        [StringLength(100)]
        public string? Category { get; set; }

        [StringLength(100)]
        public string? Icon { get; set; }

        [StringLength(50)]
        public string? Color { get; set; }

        public bool IsActive { get; set; } = true;

        public bool RequiresApproval { get; set; } = false;

        [RegularExpression("^(low|medium|high|critical)$")]
        public string DefaultPriority { get; set; } = "medium";

        [StringLength(50)]
        public string DefaultAssignmentMethod { get; set; } = "round-robin";

        [Range(0, 1000)]
        public decimal? EstimatedResolutionHours { get; set; }

        [Range(0, 1000)]
        public decimal? SLAResponseHours { get; set; }

        [Range(0, 1000)]
        public decimal? SLAResolutionHours { get; set; }

        public string? CustomFieldsSchema { get; set; }

        public string? WorkflowSteps { get; set; }

        public string? AutoCategorizeKeywords { get; set; }

        public int? NotificationTemplateId { get; set; }

        public int DisplayOrder { get; set; } = 0;
    }

    // Update Ticket Type Request
    public class UpdateTicketTypeRequestDTO
    {
        [StringLength(200, MinimumLength = 2)]
        public string? TypeName { get; set; }

        [StringLength(50, MinimumLength = 2)]
        [RegularExpression(@"^[a-zA-Z0-9_-]+$", ErrorMessage = "Type code can only contain letters, numbers, hyphens and underscores")]
        public string? TypeCode { get; set; }

        [StringLength(int.MaxValue)]
        public string? Description { get; set; }

        [StringLength(100)]
        public string? Category { get; set; }

        [StringLength(100)]
        public string? Icon { get; set; }

        [StringLength(50)]
        public string? Color { get; set; }

        public bool? IsActive { get; set; }

        public bool? RequiresApproval { get; set; }

        [RegularExpression("^(low|medium|high|critical)$")]
        public string? DefaultPriority { get; set; }

        [StringLength(50)]
        public string? DefaultAssignmentMethod { get; set; }

        [Range(0, 1000)]
        public decimal? EstimatedResolutionHours { get; set; }

        [Range(0, 1000)]
        public decimal? SLAResponseHours { get; set; }

        [Range(0, 1000)]
        public decimal? SLAResolutionHours { get; set; }

        public string? CustomFieldsSchema { get; set; }

        public string? WorkflowSteps { get; set; }

        public string? AutoCategorizeKeywords { get; set; }

        public int? NotificationTemplateId { get; set; }

        public int? DisplayOrder { get; set; }
    }

    // Check Type Code Request
    public class CheckTypeCodeRequestDTO
    {
        [Required]
        public string TypeCode { get; set; } = string.Empty;

        public int? ExcludeTypeId { get; set; }
    }

    // Ticket Type Field DTO
    public class TicketTypeFieldDTO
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

    // Add Ticket Type Field Request
    public class AddTicketTypeFieldRequestDTO
    {
        [Required]
        [StringLength(100)]
        public string FieldName { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string FieldLabel { get; set; } = string.Empty;

        [Required]
        [RegularExpression("^(text|textarea|number|date|datetime|select|multiselect|checkbox|radio|file)$")]
        public string FieldType { get; set; } = string.Empty;

        public string? FieldOptions { get; set; }

        public bool IsRequired { get; set; } = false;

        public string? ValidationRules { get; set; }

        public string? DefaultValue { get; set; }

        [StringLength(500)]
        public string? Placeholder { get; set; }

        public string? HelpText { get; set; }

        public int DisplayOrder { get; set; } = 0;
    }

    // Ticket Type Suggestion DTO
    public class TicketTypeSuggestionDTO
    {
        public int TicketTypeId { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public string TypeCode { get; set; } = string.Empty;
        public string? Category { get; set; }
        public string? Icon { get; set; }
        public string? Color { get; set; }
        public decimal Confidence { get; set; }
    }

    // Suggest Ticket Type Request
    public class SuggestTicketTypeRequestDTO
    {
        [Required]
        public string TicketTitle { get; set; } = string.Empty;

        [Required]
        public string TicketDescription { get; set; } = string.Empty;
    }

    // Log Categorization Request
    public class LogCategorizationRequestDTO
    {
        [Required]
        public int TicketId { get; set; }

        [Required]
        public int SuggestedTypeId { get; set; }

        [Range(0, 100)]
        public decimal Confidence { get; set; }

        [Required]
        public string CategorizationMethod { get; set; } = string.Empty;

        public string? AIModelVersion { get; set; }

        public string? MatchedKeywords { get; set; }

        public bool? IsAccepted { get; set; }

        public int? AcceptedByUserId { get; set; }
    }

    // Ticket Type Statistics DTO
    public class TicketTypeStatisticsDTO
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
