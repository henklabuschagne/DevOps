using DevOpsTicketSystem.DTOs;
using DevOpsTicketSystem.Models;

namespace DevOpsTicketSystem.Repositories
{
    public interface ITicketRepository
    {
        // Ticket CRUD
        Task<(List<Ticket> Tickets, int TotalCount)> GetAllTicketsAsync(GetTicketsRequestDTO request);
        Task<Ticket?> GetTicketByIdAsync(int ticketId);
        Task<Ticket?> GetTicketByNumberAsync(string ticketNumber);
        Task<Ticket> CreateTicketAsync(CreateTicketRequestDTO request, int createdByUserId);
        Task<Ticket> UpdateTicketAsync(int ticketId, UpdateTicketRequestDTO request, int updatedByUserId);
        
        // Comments
        Task<List<TicketComment>> GetTicketCommentsAsync(int ticketId);
        Task<TicketComment> AddTicketCommentAsync(int ticketId, AddTicketCommentRequestDTO request, int userId);
        
        // History
        Task<List<TicketHistory>> GetTicketHistoryAsync(int ticketId);
        
        // Statistics
        Task<TicketStatisticsDTO> GetTicketStatisticsAsync(int? userId = null, string? userRole = null);
        
        // Assignment
        Task<NextDevOpsUserDTO?> GetNextDevOpsUserAsync();
        Task<Ticket> AssignTicketAsync(int ticketId, int? userId, int updatedByUserId);
        
        // Bulk Operations
        Task<int> BulkUpdateTicketStatusAsync(List<int> ticketIds, string status, int updatedByUserId);
    }
}
