using DevOpsTicketSystem.DTOs;
using DevOpsTicketSystem.Models;

namespace DevOpsTicketSystem.Repositories
{
    public interface IClientRepository
    {
        Task<(List<Client> Clients, int TotalCount)> GetAllClientsAsync(GetClientsRequestDTO request);
        Task<Client?> GetClientByIdAsync(int clientId);
        Task<Client?> GetClientByCodeAsync(string clientCode);
        Task<Client> CreateClientAsync(CreateClientRequestDTO request, int createdBy);
        Task<Client> UpdateClientAsync(int clientId, UpdateClientRequestDTO request, int updatedBy);
        Task DeleteClientAsync(int clientId, int updatedBy);
        Task RestoreClientAsync(int clientId, int updatedBy);
        Task<List<ActiveClientDTO>> GetActiveClientsAsync();
        Task<ClientStatisticsDTO> GetClientStatisticsAsync();
        Task<bool> CheckClientCodeExistsAsync(string clientCode, int? excludeClientId = null);
        Task<int> BulkUpdateClientStatusAsync(List<int> clientIds, bool isActive, int updatedBy);
    }
}
