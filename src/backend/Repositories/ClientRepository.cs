using System.Data;
using System.Data.SqlClient;
using Dapper;
using DevOpsTicketSystem.DTOs;
using DevOpsTicketSystem.Models;
using Microsoft.Extensions.Configuration;

namespace DevOpsTicketSystem.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly string _connectionString;

        public ClientRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new ArgumentNullException("Connection string not found");
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public async Task<(List<Client> Clients, int TotalCount)> GetAllClientsAsync(GetClientsRequestDTO request)
        {
            using var connection = CreateConnection();
            using var multi = await connection.QueryMultipleAsync(
                "sp_GetAllClients",
                new
                {
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize,
                    SearchTerm = request.SearchTerm,
                    IsActive = request.IsActive
                },
                commandType: CommandType.StoredProcedure
            );

            var clients = (await multi.ReadAsync<Client>()).ToList();
            var totalCount = await multi.ReadFirstAsync<int>();

            return (clients, totalCount);
        }

        public async Task<Client?> GetClientByIdAsync(int clientId)
        {
            using var connection = CreateConnection();
            var client = await connection.QueryFirstOrDefaultAsync<Client>(
                "sp_GetClientById",
                new { ClientId = clientId },
                commandType: CommandType.StoredProcedure
            );

            return client;
        }

        public async Task<Client?> GetClientByCodeAsync(string clientCode)
        {
            using var connection = CreateConnection();
            var client = await connection.QueryFirstOrDefaultAsync<Client>(
                "sp_GetClientByCode",
                new { ClientCode = clientCode },
                commandType: CommandType.StoredProcedure
            );

            return client;
        }

        public async Task<Client> CreateClientAsync(CreateClientRequestDTO request, int createdBy)
        {
            using var connection = CreateConnection();
            
            var parameters = new DynamicParameters();
            parameters.Add("@ClientName", request.ClientName);
            parameters.Add("@ClientCode", request.ClientCode);
            parameters.Add("@ContactPerson", request.ContactPerson);
            parameters.Add("@ContactEmail", request.ContactEmail);
            parameters.Add("@ContactPhone", request.ContactPhone);
            parameters.Add("@Address", request.Address);
            parameters.Add("@Description", request.Description);
            parameters.Add("@CreatedBy", createdBy);
            parameters.Add("@ClientId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var client = await connection.QueryFirstOrDefaultAsync<Client>(
                "sp_CreateClient",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return client ?? throw new Exception("Failed to create client");
        }

        public async Task<Client> UpdateClientAsync(int clientId, UpdateClientRequestDTO request, int updatedBy)
        {
            using var connection = CreateConnection();
            
            var parameters = new
            {
                ClientId = clientId,
                ClientName = request.ClientName,
                ClientCode = request.ClientCode,
                ContactPerson = request.ContactPerson,
                ContactEmail = request.ContactEmail,
                ContactPhone = request.ContactPhone,
                Address = request.Address,
                Description = request.Description,
                IsActive = request.IsActive,
                UpdatedBy = updatedBy
            };

            var client = await connection.QueryFirstOrDefaultAsync<Client>(
                "sp_UpdateClient",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return client ?? throw new Exception("Client not found or update failed");
        }

        public async Task DeleteClientAsync(int clientId, int updatedBy)
        {
            using var connection = CreateConnection();
            await connection.ExecuteAsync(
                "sp_DeleteClient",
                new { ClientId = clientId, UpdatedBy = updatedBy },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task RestoreClientAsync(int clientId, int updatedBy)
        {
            using var connection = CreateConnection();
            await connection.ExecuteAsync(
                "sp_RestoreClient",
                new { ClientId = clientId, UpdatedBy = updatedBy },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<List<ActiveClientDTO>> GetActiveClientsAsync()
        {
            using var connection = CreateConnection();
            var clients = await connection.QueryAsync<ActiveClientDTO>(
                "sp_GetActiveClients",
                commandType: CommandType.StoredProcedure
            );

            return clients.ToList();
        }

        public async Task<ClientStatisticsDTO> GetClientStatisticsAsync()
        {
            using var connection = CreateConnection();
            var stats = await connection.QueryFirstOrDefaultAsync<ClientStatisticsDTO>(
                "sp_GetClientStatistics",
                commandType: CommandType.StoredProcedure
            );

            return stats ?? new ClientStatisticsDTO();
        }

        public async Task<bool> CheckClientCodeExistsAsync(string clientCode, int? excludeClientId = null)
        {
            using var connection = CreateConnection();
            var result = await connection.QueryFirstAsync<int>(
                "sp_CheckClientCodeExists",
                new { ClientCode = clientCode, ExcludeClientId = excludeClientId },
                commandType: CommandType.StoredProcedure
            );

            return result == 1;
        }

        public async Task<int> BulkUpdateClientStatusAsync(List<int> clientIds, bool isActive, int updatedBy)
        {
            using var connection = CreateConnection();
            var clientIdsString = string.Join(",", clientIds);
            
            var result = await connection.QueryFirstAsync<int>(
                "sp_BulkUpdateClientStatus",
                new { ClientIds = clientIdsString, IsActive = isActive, UpdatedBy = updatedBy },
                commandType: CommandType.StoredProcedure
            );

            return result;
        }
    }
}
