using DevOpsTicketSystem.DTOs;
using DevOpsTicketSystem.Models;

namespace DevOpsTicketSystem.Repositories
{
    public interface ITeamRepository
    {
        // Team CRUD
        Task<List<Team>> GetAllTeamsAsync(bool includeInactive = false);
        Task<Team?> GetTeamByIdAsync(int teamId);
        Task<Team> CreateTeamAsync(CreateTeamRequestDTO request);
        Task<Team> UpdateTeamAsync(int teamId, UpdateTeamRequestDTO request);
        
        // Team Members
        Task<List<TeamMember>> GetTeamMembersAsync(int teamId, bool includeInactive = false);
        Task<TeamMember> AddTeamMemberAsync(int teamId, AddTeamMemberRequestDTO request);
        Task<bool> RemoveTeamMemberAsync(int teamMemberId);
        
        // User Availability
        Task<List<UserAvailability>> GetUserAvailabilityAsync(int userId, DateTime startDate, DateTime endDate);
        Task<UserAvailability> SetUserAvailabilityAsync(SetUserAvailabilityRequestDTO request);
        
        // Assignment
        Task<BestAvailableUser?> GetBestAvailableUserAsync(GetBestAvailableUserRequestDTO request);
        Task LogAssignmentAsync(LogAssignmentRequestDTO request);
        
        // Statistics
        Task<List<TeamStatistics>> GetTeamStatisticsAsync();
    }
}
