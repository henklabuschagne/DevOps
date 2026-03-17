namespace DevOpsTicketSystem.Models
{
    public class Team
    {
        public int TeamId { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public string TeamCode { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? TeamLeadUserId { get; set; }
        public string? TeamLeadUsername { get; set; }
        public string? TeamLeadFullName { get; set; }
        public bool IsActive { get; set; }
        public int MaxConcurrentTickets { get; set; }
        public TimeSpan? WorkingHoursStart { get; set; }
        public TimeSpan? WorkingHoursEnd { get; set; }
        public string? TimeZone { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int MemberCount { get; set; }
        public int ActiveTicketCount { get; set; }
    }

    public class TeamMember
    {
        public int TeamMemberId { get; set; }
        public int TeamId { get; set; }
        public int UserId { get; set; }
        public string? Username { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string Role { get; set; } = "member";
        public DateTime JoinedAt { get; set; }
        public DateTime? LeftAt { get; set; }
        public bool IsActive { get; set; }
        public int MaxConcurrentTickets { get; set; }
        public string? SkillLevel { get; set; }
        public string? Specializations { get; set; }
        public int CurrentTicketCount { get; set; }
    }

    public class RotationSchedule
    {
        public int ScheduleId { get; set; }
        public int TeamId { get; set; }
        public string ScheduleName { get; set; } = string.Empty;
        public string RotationType { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? RotationOrder { get; set; }
        public int CurrentRotationIndex { get; set; }
        public bool IsActive { get; set; }
        public bool AutoAdvance { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class UserAvailability
    {
        public int AvailabilityId { get; set; }
        public int UserId { get; set; }
        public string AvailabilityType { get; set; } = string.Empty;
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public string? Reason { get; set; }
        public bool IsRecurring { get; set; }
        public string? RecurrencePattern { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AssignmentRule
    {
        public int RuleId { get; set; }
        public string RuleName { get; set; } = string.Empty;
        public int? TeamId { get; set; }
        public int? TicketTypeId { get; set; }
        public string? Priority { get; set; }
        public string AssignmentMethod { get; set; } = string.Empty;
        public string? SkillRequirements { get; set; }
        public int? ScheduleId { get; set; }
        public bool IsActive { get; set; }
        public int RuleOrder { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class AssignmentHistory
    {
        public int HistoryId { get; set; }
        public int TicketId { get; set; }
        public int? FromUserId { get; set; }
        public int ToUserId { get; set; }
        public string? AssignmentMethod { get; set; }
        public int? RuleId { get; set; }
        public int AssignedByUserId { get; set; }
        public string? Reason { get; set; }
        public DateTime AssignedAt { get; set; }
    }

    public class BestAvailableUser
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int MaxConcurrentTickets { get; set; }
        public int CurrentTicketCount { get; set; }
        public string? SkillLevel { get; set; }
        public decimal LoadPercentage { get; set; }
    }

    public class TeamStatistics
    {
        public int TeamId { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public string TeamCode { get; set; } = string.Empty;
        public int MemberCount { get; set; }
        public int ActiveTickets { get; set; }
        public int ResolvedTickets { get; set; }
        public decimal? AvgResolutionHours { get; set; }
        public int TotalCapacity { get; set; }
        public decimal? CapacityUtilization { get; set; }
    }
}
