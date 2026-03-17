using System.Data;
using System.Data.SqlClient;
using Dapper;
using DevOpsTicketSystem.DTOs;
using DevOpsTicketSystem.Models;
using Microsoft.Extensions.Configuration;

namespace DevOpsTicketSystem.Repositories
{
    public class TicketRepository : ITicketRepository
    {
        private readonly string _connectionString;

        public TicketRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new ArgumentNullException("Connection string not found");
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public async Task<(List<Ticket> Tickets, int TotalCount)> GetAllTicketsAsync(GetTicketsRequestDTO request)
        {
            using var connection = CreateConnection();
            using var multi = await connection.QueryMultipleAsync(
                "sp_GetAllTickets",
                new
                {
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize,
                    SearchTerm = request.SearchTerm,
                    Status = request.Status,
                    Priority = request.Priority,
                    AssignedToUserId = request.AssignedToUserId,
                    CreatedByUserId = request.CreatedByUserId,
                    ClientId = request.ClientId,
                    FromDate = request.FromDate,
                    ToDate = request.ToDate
                },
                commandType: CommandType.StoredProcedure
            );

            var tickets = (await multi.ReadAsync<Ticket>()).ToList();
            var totalCount = await multi.ReadFirstAsync<int>();

            return (tickets, totalCount);
        }

        public async Task<Ticket?> GetTicketByIdAsync(int ticketId)
        {
            using var connection = CreateConnection();
            var ticket = await connection.QueryFirstOrDefaultAsync<Ticket>(
                "sp_GetTicketById",
                new { TicketId = ticketId },
                commandType: CommandType.StoredProcedure
            );

            return ticket;
        }

        public async Task<Ticket?> GetTicketByNumberAsync(string ticketNumber)
        {
            using var connection = CreateConnection();
            var ticket = await connection.QueryFirstOrDefaultAsync<Ticket>(
                "sp_GetTicketByNumber",
                new { TicketNumber = ticketNumber },
                commandType: CommandType.StoredProcedure
            );

            return ticket;
        }

        public async Task<Ticket> CreateTicketAsync(CreateTicketRequestDTO request, int createdByUserId)
        {
            using var connection = CreateConnection();
            
            // Handle auto-assignment
            int? assignedToUserId = request.AssignedToUserId;
            if (request.AutoAssign && assignedToUserId == null)
            {
                var nextUser = await GetNextDevOpsUserAsync();
                assignedToUserId = nextUser?.UserId;
            }
            
            var parameters = new DynamicParameters();
            parameters.Add("@Title", request.Title);
            parameters.Add("@Description", request.Description);
            parameters.Add("@TicketTypeId", request.TicketTypeId);
            parameters.Add("@ClientId", request.ClientId);
            parameters.Add("@Priority", request.Priority);
            parameters.Add("@AssignedToUserId", assignedToUserId);
            parameters.Add("@CreatedByUserId", createdByUserId);
            parameters.Add("@CustomFields", request.CustomFields);
            parameters.Add("@EstimatedHours", request.EstimatedHours);
            parameters.Add("@DueDate", request.DueDate);
            parameters.Add("@TicketId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var ticket = await connection.QueryFirstOrDefaultAsync<Ticket>(
                "sp_CreateTicket",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return ticket ?? throw new Exception("Failed to create ticket");
        }

        public async Task<Ticket> UpdateTicketAsync(int ticketId, UpdateTicketRequestDTO request, int updatedByUserId)
        {
            using var connection = CreateConnection();
            
            var parameters = new
            {
                TicketId = ticketId,
                Title = request.Title,
                Description = request.Description,
                TicketTypeId = request.TicketTypeId,
                ClientId = request.ClientId,
                Priority = request.Priority,
                Status = request.Status,
                AssignedToUserId = request.AssignedToUserId,
                CustomFields = request.CustomFields,
                EstimatedHours = request.EstimatedHours,
                ActualHours = request.ActualHours,
                DueDate = request.DueDate,
                ZohoDeskTicketId = request.ZohoDeskTicketId,
                UpdatedByUserId = updatedByUserId
            };

            var ticket = await connection.QueryFirstOrDefaultAsync<Ticket>(
                "sp_UpdateTicket",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return ticket ?? throw new Exception("Ticket not found or update failed");
        }

        public async Task<List<TicketComment>> GetTicketCommentsAsync(int ticketId)
        {
            using var connection = CreateConnection();
            var comments = await connection.QueryAsync<TicketComment>(
                "sp_GetTicketComments",
                new { TicketId = ticketId },
                commandType: CommandType.StoredProcedure
            );

            return comments.ToList();
        }

        public async Task<TicketComment> AddTicketCommentAsync(int ticketId, AddTicketCommentRequestDTO request, int userId)
        {
            using var connection = CreateConnection();
            
            var parameters = new DynamicParameters();
            parameters.Add("@TicketId", ticketId);
            parameters.Add("@UserId", userId);
            parameters.Add("@Comment", request.Comment);
            parameters.Add("@IsInternal", request.IsInternal);
            parameters.Add("@CommentId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var comment = await connection.QueryFirstOrDefaultAsync<TicketComment>(
                "sp_AddTicketComment",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return comment ?? throw new Exception("Failed to add comment");
        }

        public async Task<List<TicketHistory>> GetTicketHistoryAsync(int ticketId)
        {
            using var connection = CreateConnection();
            var history = await connection.QueryAsync<TicketHistory>(
                "sp_GetTicketHistory",
                new { TicketId = ticketId },
                commandType: CommandType.StoredProcedure
            );

            return history.ToList();
        }

        public async Task<TicketStatisticsDTO> GetTicketStatisticsAsync(int? userId = null, string? userRole = null)
        {
            using var connection = CreateConnection();
            var stats = await connection.QueryFirstOrDefaultAsync<TicketStatisticsDTO>(
                "sp_GetTicketStatistics",
                new { UserId = userId, UserRole = userRole },
                commandType: CommandType.StoredProcedure
            );

            return stats ?? new TicketStatisticsDTO();
        }

        public async Task<NextDevOpsUserDTO?> GetNextDevOpsUserAsync()
        {
            using var connection = CreateConnection();
            var nextUser = await connection.QueryFirstOrDefaultAsync<NextDevOpsUserDTO>(
                "sp_GetNextDevOpsUser",
                commandType: CommandType.StoredProcedure
            );

            return nextUser;
        }

        public async Task<Ticket> AssignTicketAsync(int ticketId, int? userId, int updatedByUserId)
        {
            using var connection = CreateConnection();
            
            // If no user specified, get next DevOps user
            int? assignedUserId = userId;
            if (assignedUserId == null)
            {
                var nextUser = await GetNextDevOpsUserAsync();
                assignedUserId = nextUser?.UserId;
            }
            
            var updateRequest = new UpdateTicketRequestDTO
            {
                AssignedToUserId = assignedUserId,
                Status = "assigned"
            };

            return await UpdateTicketAsync(ticketId, updateRequest, updatedByUserId);
        }

        public async Task<int> BulkUpdateTicketStatusAsync(List<int> ticketIds, string status, int updatedByUserId)
        {
            using var connection = CreateConnection();
            var ticketIdsString = string.Join(",", ticketIds);
            
            var result = await connection.QueryFirstAsync<int>(
                "sp_BulkUpdateTicketStatus",
                new { TicketIds = ticketIdsString, Status = status, UpdatedByUserId = updatedByUserId },
                commandType: CommandType.StoredProcedure
            );

            return result;
        }
    }
}
