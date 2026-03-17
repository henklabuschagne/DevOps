namespace DevOpsTicketSystem.Models
{
    public class DashboardOverview
    {
        public int TotalTickets { get; set; }
        public int OpenTickets { get; set; }
        public int InProgressTickets { get; set; }
        public int ResolvedTickets { get; set; }
        public int ClosedTickets { get; set; }
        public int OverdueTickets { get; set; }
        public decimal? AvgResolutionTimeHours { get; set; }
        public List<TicketTrend>? Trends { get; set; }
        public List<PriorityDistribution>? PriorityDistribution { get; set; }
    }

    public class TicketTrend
    {
        public DateTime Date { get; set; }
        public int CreatedCount { get; set; }
        public int ResolvedCount { get; set; }
    }

    public class PriorityDistribution
    {
        public string Priority { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class TicketStatsByStatus
    {
        public string Status { get; set; } = string.Empty;
        public int Count { get; set; }
        public decimal? AvgAgeHours { get; set; }
        public int CriticalCount { get; set; }
        public int HighCount { get; set; }
        public int MediumCount { get; set; }
        public int LowCount { get; set; }
    }

    public class TeamPerformanceMetrics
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

    public class ClientActivitySummary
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

    public class TicketTypeDistribution
    {
        public int TypeId { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public string? Category { get; set; }
        public int TotalTickets { get; set; }
        public decimal? AvgResolutionHours { get; set; }
        public int ResolvedCount { get; set; }
        public decimal? ResolutionRate { get; set; }
    }

    public class SLAComplianceReport
    {
        public string Priority { get; set; } = string.Empty;
        public int TotalTickets { get; set; }
        public int OnTimeResolutions { get; set; }
        public int LateResolutions { get; set; }
        public int CurrentlyOverdue { get; set; }
        public decimal? ComplianceRate { get; set; }
    }

    public class TimeBasedAnalytics
    {
        public DateTime? Period { get; set; }
        public int? Year { get; set; }
        public int? Week { get; set; }
        public int? Month { get; set; }
        public int TicketsCreated { get; set; }
        public int TicketsResolved { get; set; }
        public decimal CriticalPercentage { get; set; }
    }

    public class UserActivityAnalytics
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

    public class DashboardWidget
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

    public class Report
    {
        public int ReportId { get; set; }
        public string ReportName { get; set; } = string.Empty;
        public string ReportType { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Parameters { get; set; }
        public string? Schedule { get; set; }
        public string? ScheduleConfig { get; set; }
        public string? Recipients { get; set; }
        public string Format { get; set; } = "pdf";
        public bool IsActive { get; set; }
        public DateTime? LastRunAt { get; set; }
        public DateTime? NextRunAt { get; set; }
        public int? CreatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class ReportExecution
    {
        public int ExecutionId { get; set; }
        public int ReportId { get; set; }
        public int? ExecutedByUserId { get; set; }
        public string Status { get; set; } = "running";
        public DateTime StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public int? ExecutionTime { get; set; }
        public string? ResultData { get; set; }
        public string? FilePath { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
