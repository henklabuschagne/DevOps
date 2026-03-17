using DevOpsTicketSystem.Models;

namespace DevOpsTicketSystem.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserByUsernameAsync(string username);
        Task<User?> GetUserByIdAsync(int userId);
        Task<User> CreateUserAsync(User user);
        Task UpdateUserLastLoginAsync(int userId);
        Task UpdateUserRefreshTokenAsync(int userId, string refreshToken, DateTime expiryTime);
        Task<User?> ValidateRefreshTokenAsync(int userId, string refreshToken);
        Task CreateAuditLogAsync(int? userId, string action, string? entityType = null, string? entityId = null, string? oldValue = null, string? newValue = null, string? ipAddress = null);
    }
}
