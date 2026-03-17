using System.Data;
using System.Data.SqlClient;
using Dapper;
using DevOpsTicketSystem.Models;
using Microsoft.Extensions.Configuration;

namespace DevOpsTicketSystem.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new ArgumentNullException("Connection string not found");
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            using var connection = CreateConnection();
            var parameters = new { Email = email };
            
            var user = await connection.QueryFirstOrDefaultAsync<User>(
                "sp_GetUserByEmail",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return user;
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            using var connection = CreateConnection();
            var parameters = new { Username = username };
            
            var user = await connection.QueryFirstOrDefaultAsync<User>(
                "sp_GetUserByUsername",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return user;
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            using var connection = CreateConnection();
            var parameters = new { UserId = userId };
            
            var user = await connection.QueryFirstOrDefaultAsync<User>(
                "sp_GetUserById",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return user;
        }

        public async Task<User> CreateUserAsync(User user)
        {
            using var connection = CreateConnection();
            var parameters = new
            {
                Username = user.Username,
                Email = user.Email,
                PasswordHash = user.PasswordHash,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Role = user.Role
            };
            
            var createdUser = await connection.QueryFirstAsync<User>(
                "sp_CreateUser",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return createdUser;
        }

        public async Task UpdateUserLastLoginAsync(int userId)
        {
            using var connection = CreateConnection();
            var parameters = new { UserId = userId };
            
            await connection.ExecuteAsync(
                "sp_UpdateUserLastLogin",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task UpdateUserRefreshTokenAsync(int userId, string refreshToken, DateTime expiryTime)
        {
            using var connection = CreateConnection();
            var parameters = new
            {
                UserId = userId,
                RefreshToken = refreshToken,
                RefreshTokenExpiryTime = expiryTime
            };
            
            await connection.ExecuteAsync(
                "sp_UpdateUserRefreshToken",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<User?> ValidateRefreshTokenAsync(int userId, string refreshToken)
        {
            using var connection = CreateConnection();
            var parameters = new
            {
                UserId = userId,
                RefreshToken = refreshToken
            };
            
            var user = await connection.QueryFirstOrDefaultAsync<User>(
                "sp_ValidateRefreshToken",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return user;
        }

        public async Task CreateAuditLogAsync(int? userId, string action, string? entityType = null, string? entityId = null, string? oldValue = null, string? newValue = null, string? ipAddress = null)
        {
            using var connection = CreateConnection();
            var parameters = new
            {
                UserId = userId,
                Action = action,
                EntityType = entityType,
                EntityId = entityId,
                OldValue = oldValue,
                NewValue = newValue,
                IPAddress = ipAddress
            };
            
            await connection.ExecuteAsync(
                "sp_CreateAuditLog",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
