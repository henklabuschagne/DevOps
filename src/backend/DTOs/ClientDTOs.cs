using System.ComponentModel.DataAnnotations;

namespace DevOpsTicketSystem.DTOs
{
    // Get Clients Request (Pagination and Filtering)
    public class GetClientsRequestDTO
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 50;
        public string? SearchTerm { get; set; }
        public bool? IsActive { get; set; }
    }

    // Client Response DTO
    public class ClientResponseDTO
    {
        public int ClientId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public string ClientCode { get; set; } = string.Empty;
        public string? ContactPerson { get; set; }
        public string? ContactEmail { get; set; }
        public string? ContactPhone { get; set; }
        public string? Address { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? CreatedByUsername { get; set; }
        public string? UpdatedByUsername { get; set; }
    }

    // Paginated Clients Response
    public class PaginatedClientsResponseDTO
    {
        public List<ClientResponseDTO> Clients { get; set; } = new List<ClientResponseDTO>();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }

    // Create Client Request
    public class CreateClientRequestDTO
    {
        [Required]
        [StringLength(200, MinimumLength = 2)]
        public string ClientName { get; set; } = string.Empty;

        [Required]
        [StringLength(50, MinimumLength = 2)]
        [RegularExpression(@"^[A-Z0-9_-]+$", ErrorMessage = "Client code must contain only uppercase letters, numbers, hyphens, and underscores")]
        public string ClientCode { get; set; } = string.Empty;

        [StringLength(200)]
        public string? ContactPerson { get; set; }

        [EmailAddress]
        [StringLength(255)]
        public string? ContactEmail { get; set; }

        [Phone]
        [StringLength(50)]
        public string? ContactPhone { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        public string? Description { get; set; }
    }

    // Update Client Request
    public class UpdateClientRequestDTO
    {
        [StringLength(200, MinimumLength = 2)]
        public string? ClientName { get; set; }

        [StringLength(50, MinimumLength = 2)]
        [RegularExpression(@"^[A-Z0-9_-]+$", ErrorMessage = "Client code must contain only uppercase letters, numbers, hyphens, and underscores")]
        public string? ClientCode { get; set; }

        [StringLength(200)]
        public string? ContactPerson { get; set; }

        [EmailAddress]
        [StringLength(255)]
        public string? ContactEmail { get; set; }

        [Phone]
        [StringLength(50)]
        public string? ContactPhone { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        public string? Description { get; set; }

        public bool? IsActive { get; set; }
    }

    // Client Statistics
    public class ClientStatisticsDTO
    {
        public int TotalClients { get; set; }
        public int ActiveClients { get; set; }
        public int InactiveClients { get; set; }
    }

    // Bulk Update Client Status Request
    public class BulkUpdateClientStatusRequestDTO
    {
        [Required]
        public List<int> ClientIds { get; set; } = new List<int>();

        [Required]
        public bool IsActive { get; set; }
    }

    // Check Client Code Availability
    public class CheckClientCodeRequestDTO
    {
        [Required]
        public string ClientCode { get; set; } = string.Empty;
        public int? ExcludeClientId { get; set; }
    }

    public class CheckClientCodeResponseDTO
    {
        public bool IsAvailable { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    // Active Client DTO (for dropdowns)
    public class ActiveClientDTO
    {
        public int ClientId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public string ClientCode { get; set; } = string.Empty;
        public string? ContactPerson { get; set; }
        public string? ContactEmail { get; set; }
    }
}
