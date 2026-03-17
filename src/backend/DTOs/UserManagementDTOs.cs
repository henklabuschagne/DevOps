using System.ComponentModel.DataAnnotations;

namespace DevOpsTicketSystem.DTOs
{
    // Get Users Request (Pagination and Filtering)
    public class GetUsersRequestDTO
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 50;
        public string? Role { get; set; }
        public string? SearchTerm { get; set; }
        public bool? IsActive { get; set; }
    }

    // Paginated Users Response
    public class PaginatedUsersResponseDTO
    {
        public List<UserResponseDTO> Users { get; set; } = new List<UserResponseDTO>();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }

    // Update User Request
    public class UpdateUserRequestDTO
    {
        [StringLength(100, MinimumLength = 3)]
        public string? Username { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        [RegularExpression("^(admin|delivery|devops)$", ErrorMessage = "Role must be admin, delivery, or devops")]
        public string? Role { get; set; }

        public bool? IsActive { get; set; }
    }

    // Admin Update User Request (includes more fields)
    public class AdminUpdateUserRequestDTO : UpdateUserRequestDTO
    {
        public bool? ForcePasswordReset { get; set; }
    }

    // Change Password by Admin
    public class AdminChangePasswordRequestDTO
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string NewPassword { get; set; } = string.Empty;
    }

    // User Statistics Response
    public class UserStatisticsDTO
    {
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
        public int InactiveUsers { get; set; }
        public int AdminUsers { get; set; }
        public int DeliveryUsers { get; set; }
        public int DevOpsUsers { get; set; }
        public int ActiveInLast30Days { get; set; }
    }

    // Bulk Update User Status Request
    public class BulkUpdateUserStatusRequestDTO
    {
        [Required]
        public List<int> UserIds { get; set; } = new List<int>();

        [Required]
        public bool IsActive { get; set; }
    }

    // User Profile Update (for current user)
    public class UpdateProfileRequestDTO
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }

        [EmailAddress]
        public string? Email { get; set; }
    }

    // Check Username/Email Availability
    public class CheckAvailabilityRequestDTO
    {
        public string? Username { get; set; }
        public string? Email { get; set; }
        public int? ExcludeUserId { get; set; }
    }

    public class CheckAvailabilityResponseDTO
    {
        public bool IsAvailable { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
