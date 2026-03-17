using System.Data;
using System.Data.SqlClient;
using Dapper;
using DevOpsTicketSystem.DTOs;
using DevOpsTicketSystem.Models;
using Microsoft.Extensions.Configuration;

namespace DevOpsTicketSystem.Repositories
{
    public class TeamRepository : ITeamRepository
    {
        private readonly string _connectionString;

        public TeamRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new ArgumentNullException("Connection string not found");
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public async Task<List<Team>> GetAllTeamsAsync(bool includeInactive = false)
        {
            using var connection = CreateConnection();
            var teams = await connection.QueryAsync<Team>(
                "sp_GetAllTeams",
                new { IncludeInactive = includeInactive },
                commandType: CommandType.StoredProcedure
            );

            return teams.ToList();
        }

        public async Task<Team?> GetTeamByIdAsync(int teamId)
        {
            using var connection = CreateConnection();
            var team = await connection.QueryFirstOrDefaultAsync<Team>(
                "sp_GetTeamById",
                new { TeamId = teamId },
                commandType: CommandType.StoredProcedure
            );

            return team;
        }

        public async Task<Team> CreateTeamAsync(CreateTeamRequestDTO request)
        {
            using var connection = CreateConnection();
            
            var parameters = new DynamicParameters();
            parameters.Add("@TeamName", request.TeamName);
            parameters.Add("@TeamCode", request.TeamCode);
            parameters.Add("@Description", request.Description);
            parameters.Add("@TeamLeadUserId", request.TeamLeadUserId);
            parameters.Add("@IsActive", request.IsActive);
            parameters.Add("@MaxConcurrentTickets", request.MaxConcurrentTickets);
            parameters.Add("@WorkingHoursStart", request.WorkingHoursStart);
            parameters.Add("@WorkingHoursEnd", request.WorkingHoursEnd);
            parameters.Add("@TimeZone", request.TimeZone);
            parameters.Add("@TeamId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var team = await connection.QueryFirstOrDefaultAsync<Team>(
                "sp_CreateTeam",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return team ?? throw new Exception("Failed to create team");
        }

        public async Task<Team> UpdateTeamAsync(int teamId, UpdateTeamRequestDTO request)
        {
            using var connection = CreateConnection();
            
            var parameters = new
            {
                TeamId = teamId,
                TeamName = request.TeamName,
                TeamCode = request.TeamCode,
                Description = request.Description,
                TeamLeadUserId = request.TeamLeadUserId,
                IsActive = request.IsActive,
                MaxConcurrentTickets = request.MaxConcurrentTickets,
                WorkingHoursStart = request.WorkingHoursStart,
                WorkingHoursEnd = request.WorkingHoursEnd,
                TimeZone = request.TimeZone
            };

            var team = await connection.QueryFirstOrDefaultAsync<Team>(
                "sp_UpdateTeam",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return team ?? throw new Exception("Team not found or update failed");
        }

        public async Task<List<TeamMember>> GetTeamMembersAsync(int teamId, bool includeInactive = false)
        {
            using var connection = CreateConnection();
            var members = await connection.QueryAsync<TeamMember>(
                "sp_GetTeamMembers",
                new { TeamId = teamId, IncludeInactive = includeInactive },
                commandType: CommandType.StoredProcedure
            );

            return members.ToList();
        }

        public async Task<TeamMember> AddTeamMemberAsync(int teamId, AddTeamMemberRequestDTO request)
        {
            using var connection = CreateConnection();
            
            var parameters = new DynamicParameters();
            parameters.Add("@TeamId", teamId);
            parameters.Add("@UserId", request.UserId);
            parameters.Add("@Role", request.Role);
            parameters.Add("@MaxConcurrentTickets", request.MaxConcurrentTickets);
            parameters.Add("@SkillLevel", request.SkillLevel);
            parameters.Add("@Specializations", request.Specializations);
            parameters.Add("@TeamMemberId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var member = await connection.QueryFirstOrDefaultAsync<TeamMember>(
                "sp_AddTeamMember",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return member ?? throw new Exception("Failed to add team member");
        }

        public async Task<bool> RemoveTeamMemberAsync(int teamMemberId)
        {
            using var connection = CreateConnection();
            
            var result = await connection.QueryFirstOrDefaultAsync<int>(
                "sp_RemoveTeamMember",
                new { TeamMemberId = teamMemberId },
                commandType: CommandType.StoredProcedure
            );

            return result == 1;
        }

        public async Task<List<UserAvailability>> GetUserAvailabilityAsync(int userId, DateTime startDate, DateTime endDate)
        {
            using var connection = CreateConnection();
            var availability = await connection.QueryAsync<UserAvailability>(
                "sp_GetUserAvailability",
                new { UserId = userId, StartDate = startDate, EndDate = endDate },
                commandType: CommandType.StoredProcedure
            );

            return availability.ToList();
        }

        public async Task<UserAvailability> SetUserAvailabilityAsync(SetUserAvailabilityRequestDTO request)
        {
            using var connection = CreateConnection();
            
            var parameters = new DynamicParameters();
            parameters.Add("@UserId", request.UserId);
            parameters.Add("@AvailabilityType", request.AvailabilityType);
            parameters.Add("@StartDateTime", request.StartDateTime);
            parameters.Add("@EndDateTime", request.EndDateTime);
            parameters.Add("@Reason", request.Reason);
            parameters.Add("@IsRecurring", request.IsRecurring);
            parameters.Add("@RecurrencePattern", request.RecurrencePattern);
            parameters.Add("@AvailabilityId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var availability = await connection.QueryFirstOrDefaultAsync<UserAvailability>(
                "sp_SetUserAvailability",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return availability ?? throw new Exception("Failed to set user availability");
        }

        public async Task<BestAvailableUser?> GetBestAvailableUserAsync(GetBestAvailableUserRequestDTO request)
        {
            using var connection = CreateConnection();
            var user = await connection.QueryFirstOrDefaultAsync<BestAvailableUser>(
                "sp_GetBestAvailableUser",
                new 
                { 
                    TeamId = request.TeamId,
                    TicketTypeId = request.TicketTypeId,
                    Priority = request.Priority,
                    RequiredSkills = request.RequiredSkills
                },
                commandType: CommandType.StoredProcedure
            );

            return user;
        }

        public async Task LogAssignmentAsync(LogAssignmentRequestDTO request)
        {
            using var connection = CreateConnection();
            
            await connection.ExecuteAsync(
                "sp_LogAssignment",
                new
                {
                    TicketId = request.TicketId,
                    FromUserId = request.FromUserId,
                    ToUserId = request.ToUserId,
                    AssignmentMethod = request.AssignmentMethod,
                    RuleId = request.RuleId,
                    AssignedByUserId = request.AssignedByUserId,
                    Reason = request.Reason
                },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<List<TeamStatistics>> GetTeamStatisticsAsync()
        {
            using var connection = CreateConnection();
            var statistics = await connection.QueryAsync<TeamStatistics>(
                "sp_GetTeamStatistics",
                commandType: CommandType.StoredProcedure
            );

            return statistics.ToList();
        }
    }
}
