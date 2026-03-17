using System.ComponentModel.DataAnnotations;

namespace DevOpsTicketSystem.DTOs
{
    // Team Response DTO
    public class TeamResponseDTO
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

    // Create Team Request
    public class CreateTeamRequestDTO
    {
        [Required]
        [StringLength(200, MinimumLength = 2)]
        public string TeamName { get; set; } = string.Empty;

        [Required]
        [StringLength(50, MinimumLength = 2)]
        [RegularExpression(@"^[a-zA-Z0-9_-]+$", ErrorMessage = "Team code can only contain letters, numbers, hyphens and underscores")]
        public string TeamCode { get; set; } = string.Empty;

        [StringLength(int.MaxValue)]
        public string? Description { get; set; }

        public int? TeamLeadUserId { get; set; }

        public bool IsActive { get; set; } = true;

        [Range(1, 100)]
        public int MaxConcurrentTickets { get; set; } = 10;

        public TimeSpan? WorkingHoursStart { get; set; }

        public TimeSpan? WorkingHoursEnd { get; set; }

        [StringLength(100)]
        public string? TimeZone { get; set; }
    }

    // Update Team Request
    public class UpdateTeamRequestDTO
    {
        [StringLength(200, MinimumLength = 2)]
        public string? TeamName { get; set; }

        [StringLength(50, MinimumLength = 2)]
        [RegularExpression(@"^[a-zA-Z0-9_-]+$", ErrorMessage = "Team code can only contain letters, numbers, hyphens and underscores")]
        public string? TeamCode { get; set; }

        [StringLength(int.MaxValue)]
        public string? Description { get; set; }

        public int? TeamLeadUserId { get; set; }

        public bool? IsActive { get; set; }

        [Range(1, 100)]
        public int? MaxConcurrentTickets { get; set; }

        public TimeSpan? WorkingHoursStart { get; set; }

        public TimeSpan? WorkingHoursEnd { get; set; }

        [StringLength(100)]
        public string? TimeZone { get; set; }
    }

    // Team Member DTO
    public class TeamMemberDTO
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

    // Add Team Member Request
    public class AddTeamMemberRequestDTO
    {
        [Required]
        public int UserId { get; set; }

        [StringLength(50)]
        public string Role { get; set; } = "member";

        [Range(1, 50)]
        public int MaxConcurrentTickets { get; set; } = 5;

        [StringLength(50)]
        public string? SkillLevel { get; set; }

        public string? Specializations { get; set; }
    }

    // User Availability DTO
    public class UserAvailabilityDTO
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

    // Set User Availability Request
    public class SetUserAvailabilityRequestDTO
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        [RegularExpression("^(available|busy|pto|sick|training)$")]
        public string AvailabilityType { get; set; } = string.Empty;

        [Required]
        public DateTime StartDateTime { get; set; }

        [Required]
        public DateTime EndDateTime { get; set; }

        [StringLength(500)]
        public string? Reason { get; set; }

        public bool IsRecurring { get; set; } = false;

        public string? RecurrencePattern { get; set; }
    }

    // Get User Availability Request
    public class GetUserAvailabilityRequestDTO
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }
    }

    // Best Available User DTO
    public class BestAvailableUserDTO
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int MaxConcurrentTickets { get; set; }
        public int CurrentTicketCount { get; set; }
        public string? SkillLevel { get; set; }
        public decimal LoadPercentage { get; set; }
    }

    // Get Best Available User Request
    public class GetBestAvailableUserRequestDTO
    {
        public int? TeamId { get; set; }
        public int? TicketTypeId { get; set; }
        public string? Priority { get; set; }
        public string? RequiredSkills { get; set; }
    }

    // Team Statistics DTO
    public class TeamStatisticsDTO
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

    // Log Assignment Request
    public class LogAssignmentRequestDTO
    {
        [Required]
        public int TicketId { get; set; }

        public int? FromUserId { get; set; }

        [Required]
        public int ToUserId { get; set; }

        [Required]
        [StringLength(100)]
        public string AssignmentMethod { get; set; } = string.Empty;

        public int? RuleId { get; set; }

        [Required]
        public int AssignedByUserId { get; set; }

        [StringLength(500)]
        public string? Reason { get; set; }
    }
}
