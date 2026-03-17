using DevOpsTicketSystem.DTOs;
using DevOpsTicketSystem.Models;

namespace DevOpsTicketSystem.Repositories
{
    public interface ITicketTypeRepository
    {
        // Ticket Type CRUD
        Task<List<TicketType>> GetAllTicketTypesAsync(bool includeInactive = false);
        Task<List<ActiveTicketType>> GetActiveTicketTypesAsync();
        Task<TicketType?> GetTicketTypeByIdAsync(int ticketTypeId);
        Task<bool> CheckTypeCodeExistsAsync(string typeCode, int? excludeTypeId = null);
        Task<TicketType> CreateTicketTypeAsync(CreateTicketTypeRequestDTO request, int createdByUserId);
        Task<TicketType> UpdateTicketTypeAsync(int ticketTypeId, UpdateTicketTypeRequestDTO request);
        Task<bool> DeleteTicketTypeAsync(int ticketTypeId);
        
        // Ticket Type Fields
        Task<List<TicketTypeField>> GetTicketTypeFieldsAsync(int ticketTypeId);
        Task<TicketTypeField> AddTicketTypeFieldAsync(int ticketTypeId, AddTicketTypeFieldRequestDTO request);
        
        // Categorization
        Task<List<TicketTypeSuggestion>> SuggestTicketTypeAsync(string ticketTitle, string ticketDescription);
        Task LogTicketCategorizationAsync(LogCategorizationRequestDTO request);
        
        // Statistics
        Task<List<TicketTypeStatistics>> GetTicketTypeStatisticsAsync();
    }
}
