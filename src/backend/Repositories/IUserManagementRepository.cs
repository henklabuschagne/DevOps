using DevOpsTicketSystem.DTOs;
using DevOpsTicketSystem.Models;

namespace DevOpsTicketSystem.Repositories
{
    public interface IUserManagementRepository
    {
        Task<(List<User> Users, int TotalCount)> GetAllUsersAsync(GetUsersRequestDTO request);
        Task<User> UpdateUserAsync(int userId, UpdateUserRequestDTO request);
        Task DeleteUserAsync(int userId);
        Task RestoreUserAsync(int userId);
        Task UpdateUserPasswordAsync(int userId, string newPasswordHash);
        Task<List<User>> GetUsersByRoleAsync(string role);
        Task<UserStatisticsDTO> GetUserStatisticsAsync();
        Task<int> BulkUpdateUserStatusAsync(List<int> userIds, bool isActive);
        Task<bool> CheckEmailExistsAsync(string email, int? excludeUserId = null);
        Task<bool> CheckUsernameExistsAsync(string username, int? excludeUserId = null);
    }
}
