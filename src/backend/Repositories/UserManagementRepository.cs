using System.Data;
using System.Data.SqlClient;
using Dapper;
using DevOpsTicketSystem.DTOs;
using DevOpsTicketSystem.Models;
using Microsoft.Extensions.Configuration;

namespace DevOpsTicketSystem.Repositories
{
    public class UserManagementRepository : IUserManagementRepository
    {
        private readonly string _connectionString;

        public UserManagementRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new ArgumentNullException("Connection string not found");
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public async Task<(List<User> Users, int TotalCount)> GetAllUsersAsync(GetUsersRequestDTO request)
        {
            using var connection = CreateConnection();
            using var multi = await connection.QueryMultipleAsync(
                "sp_GetAllUsers",
                new
                {
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize,
                    Role = request.Role,
                    SearchTerm = request.SearchTerm,
                    IsActive = request.IsActive
                },
                commandType: CommandType.StoredProcedure
            );

            var users = (await multi.ReadAsync<User>()).ToList();
            var totalCount = (await multi.ReadFirstAsync<int>());

            return (users, totalCount);
        }

        public async Task<User> UpdateUserAsync(int userId, UpdateUserRequestDTO request)
        {
            using var connection = CreateConnection();
            var parameters = new
            {
                UserId = userId,
                Username = request.Username,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Role = request.Role,
                IsActive = request.IsActive
            };

            var user = await connection.QueryFirstOrDefaultAsync<User>(
                "sp_UpdateUser",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return user ?? throw new Exception("User not found or update failed");
        }

        public async Task DeleteUserAsync(int userId)
        {
            using var connection = CreateConnection();
            await connection.ExecuteAsync(
                "sp_DeleteUser",
                new { UserId = userId },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task RestoreUserAsync(int userId)
        {
            using var connection = CreateConnection();
            await connection.ExecuteAsync(
                "sp_RestoreUser",
                new { UserId = userId },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task UpdateUserPasswordAsync(int userId, string newPasswordHash)
        {
            using var connection = CreateConnection();
            await connection.ExecuteAsync(
                "sp_UpdateUserPassword",
                new { UserId = userId, NewPasswordHash = newPasswordHash },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<List<User>> GetUsersByRoleAsync(string role)
        {
            using var connection = CreateConnection();
            var users = await connection.QueryAsync<User>(
                "sp_GetUsersByRole",
                new { Role = role },
                commandType: CommandType.StoredProcedure
            );

            return users.ToList();
        }

        public async Task<UserStatisticsDTO> GetUserStatisticsAsync()
        {
            using var connection = CreateConnection();
            var stats = await connection.QueryFirstOrDefaultAsync<UserStatisticsDTO>(
                "sp_GetUserStatistics",
                commandType: CommandType.StoredProcedure
            );

            return stats ?? new UserStatisticsDTO();
        }

        public async Task<int> BulkUpdateUserStatusAsync(List<int> userIds, bool isActive)
        {
            using var connection = CreateConnection();
            var userIdsString = string.Join(",", userIds);
            
            var result = await connection.QueryFirstAsync<int>(
                "sp_BulkUpdateUserStatus",
                new { UserIds = userIdsString, IsActive = isActive },
                commandType: CommandType.StoredProcedure
            );

            return result;
        }

        public async Task<bool> CheckEmailExistsAsync(string email, int? excludeUserId = null)
        {
            using var connection = CreateConnection();
            var result = await connection.QueryFirstAsync<int>(
                "sp_CheckEmailExists",
                new { Email = email, ExcludeUserId = excludeUserId },
                commandType: CommandType.StoredProcedure
            );

            return result == 1;
        }

        public async Task<bool> CheckUsernameExistsAsync(string username, int? excludeUserId = null)
        {
            using var connection = CreateConnection();
            var result = await connection.QueryFirstAsync<int>(
                "sp_CheckUsernameExists",
                new { Username = username, ExcludeUserId = excludeUserId },
                commandType: CommandType.StoredProcedure
            );

            return result == 1;
        }
    }
}
