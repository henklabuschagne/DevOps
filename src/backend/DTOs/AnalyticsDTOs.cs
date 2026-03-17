using System.ComponentModel.DataAnnotations;

namespace DevOpsTicketSystem.DTOs
{
    // Dashboard Overview DTO
    public class DashboardOverviewDTO
    {
        public int TotalTickets { get; set; }
        public int OpenTickets { get; set; }
        public int InProgressTickets { get; set; }
        public int ResolvedTickets { get; set; }
        public int ClosedTickets { get; set; }
        public int OverdueTickets { get; set; }
        public decimal? AvgResolutionTimeHours { get; set; }
        public List<TicketTrendDTO>? Trends { get; set; }
        public List<PriorityDistributionDTO>? PriorityDistribution { get; set; }
    }

    public class TicketTrendDTO
    {
        public DateTime Date { get; set; }
        public int CreatedCount { get; set; }
        public int ResolvedCount { get; set; }
    }

    public class PriorityDistributionDTO
    {
        public string Priority { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    // Ticket Stats by Status DTO
    public class TicketStatsByStatusDTO
    {
        public string Status { get; set; } = string.Empty;
        public int Count { get; set; }
        public decimal? AvgAgeHours { get; set; }
        public int CriticalCount { get; set; }
        public int HighCount { get; set; }
        public int MediumCount { get; set; }
        public int LowCount { get; set; }
    }

    // Team Performance Metrics DTO
    public class TeamPerformanceMetricsDTO
    {
        public int MemberId { get; set; }
        public int UserId { get; set; }
        public string? Username { get; set; }
        public string? FullName { get; set; }
        public int CurrentCapacity { get; set; }
        public int MaxCapacity { get; set; }
        public int TotalAssignedTickets { get; set; }
        public int CompletedTicketsCount { get; set; }
        public decimal? CompletionRate { get; set; }
        public decimal? AvgResolutionTimeHours { get; set; }
        public int CurrentActiveTickets { get; set; }
        public int CriticalTickets { get; set; }
        public decimal? PeriodAvgResolutionHours { get; set; }
    }

    // Client Activity Summary DTO
    public class ClientActivitySummaryDTO
    {
        public int ClientId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int TotalTickets { get; set; }
        public int OpenTickets { get; set; }
        public int ResolvedTickets { get; set; }
        public decimal? AvgResolutionHours { get; set; }
        public DateTime? LastTicketDate { get; set; }
    }

    // Ticket Type Distribution DTO
    public class TicketTypeDistributionDTO
    {
        public int TypeId { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public string? Category { get; set; }
        public int TotalTickets { get; set; }
        public decimal? AvgResolutionHours { get; set; }
        public int ResolvedCount { get; set; }
        public decimal? ResolutionRate { get; set; }
    }

    // SLA Compliance Report DTO
    public class SLAComplianceReportDTO
    {
        public string Priority { get; set; } = string.Empty;
        public int TotalTickets { get; set; }
        public int OnTimeResolutions { get; set; }
        public int LateResolutions { get; set; }
        public int CurrentlyOverdue { get; set; }
        public decimal? ComplianceRate { get; set; }
    }

    // Time Based Analytics DTO
    public class TimeBasedAnalyticsDTO
    {
        public DateTime? Period { get; set; }
        public int? Year { get; set; }
        public int? Week { get; set; }
        public int? Month { get; set; }
        public int TicketsCreated { get; set; }
        public int TicketsResolved { get; set; }
        public decimal CriticalPercentage { get; set; }
    }

    // User Activity Analytics DTO
    public class UserActivityAnalyticsDTO
    {
        public int UserId { get; set; }
        public string? Username { get; set; }
        public string? FullName { get; set; }
        public string? Role { get; set; }
        public int TicketsHandled { get; set; }
        public int TicketsCreated { get; set; }
        public int TicketsAssigned { get; set; }
        public int CommentsAdded { get; set; }
        public int AuditActions { get; set; }
        public DateTime? LastActivityDate { get; set; }
    }

    // Dashboard Widget DTO
    public class DashboardWidgetDTO
    {
        public int WidgetId { get; set; }
        public int UserId { get; set; }
        public string WidgetType { get; set; } = string.Empty;
        public string WidgetTitle { get; set; } = string.Empty;
        public string? Configuration { get; set; }
        public int Position { get; set; }
        public string Size { get; set; } = "medium";
        public bool IsVisible { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    // Create Dashboard Widget Request
    public class CreateDashboardWidgetRequestDTO
    {
        [Required]
        [StringLength(100)]
        public string WidgetType { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string WidgetTitle { get; set; } = string.Empty;

        public string? Configuration { get; set; }

        public int Position { get; set; } = 0;

        [RegularExpression("^(small|medium|large)$")]
        public string Size { get; set; } = "medium";

        public bool IsVisible { get; set; } = true;
    }

    // Update Dashboard Widget Request
    public class UpdateDashboardWidgetRequestDTO
    {
        [StringLength(200)]
        public string? WidgetTitle { get; set; }

        public string? Configuration { get; set; }

        public int? Position { get; set; }

        [RegularExpression("^(small|medium|large)$")]
        public string? Size { get; set; }

        public bool? IsVisible { get; set; }
    }

    // Analytics Query Parameters
    public class AnalyticsQueryDTO
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class ClientAnalyticsQueryDTO : AnalyticsQueryDTO
    {
        public int? ClientId { get; set; }
    }

    public class TimeBasedAnalyticsQueryDTO : AnalyticsQueryDTO
    {
        [RegularExpression("^(day|week|month)$")]
        public string Granularity { get; set; } = "day";
    }

    public class UserActivityQueryDTO : AnalyticsQueryDTO
    {
        public int? UserId { get; set; }
    }

    public class ClientActivityQueryDTO : AnalyticsQueryDTO
    {
        [Range(1, 100)]
        public int TopN { get; set; } = 10;
    }
}
