using System.Data;
using System.Data.SqlClient;
using Dapper;
using DevOpsTicketSystem.DTOs;
using DevOpsTicketSystem.Models;
using Microsoft.Extensions.Configuration;

namespace DevOpsTicketSystem.Repositories
{
    public class AnalyticsRepository : IAnalyticsRepository
    {
        private readonly string _connectionString;

        public AnalyticsRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new ArgumentNullException("Connection string not found");
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public async Task<DashboardOverview> GetDashboardOverviewAsync(int userId, string userRole, DateTime? startDate = null, DateTime? endDate = null)
        {
            using var connection = CreateConnection();
            
            using var multi = await connection.QueryMultipleAsync(
                "sp_GetDashboardOverview",
                new { UserId = userId, UserRole = userRole, StartDate = startDate, EndDate = endDate },
                commandType: CommandType.StoredProcedure
            );

            var overview = await multi.ReadFirstOrDefaultAsync<DashboardOverview>();
            if (overview != null)
            {
                overview.Trends = (await multi.ReadAsync<TicketTrend>()).ToList();
                overview.PriorityDistribution = (await multi.ReadAsync<PriorityDistribution>()).ToList();
            }

            return overview ?? new DashboardOverview();
        }

        public async Task<List<TicketStatsByStatus>> GetTicketStatsByStatusAsync(DateTime? startDate = null, DateTime? endDate = null, int? clientId = null)
        {
            using var connection = CreateConnection();
            var stats = await connection.QueryAsync<TicketStatsByStatus>(
                "sp_GetTicketStatsByStatus",
                new { StartDate = startDate, EndDate = endDate, ClientId = clientId },
                commandType: CommandType.StoredProcedure
            );

            return stats.ToList();
        }

        public async Task<List<TeamPerformanceMetrics>> GetTeamPerformanceMetricsAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            using var connection = CreateConnection();
            var metrics = await connection.QueryAsync<TeamPerformanceMetrics>(
                "sp_GetTeamPerformanceMetrics",
                new { StartDate = startDate, EndDate = endDate },
                commandType: CommandType.StoredProcedure
            );

            return metrics.ToList();
        }

        public async Task<List<ClientActivitySummary>> GetClientActivitySummaryAsync(DateTime? startDate = null, DateTime? endDate = null, int topN = 10)
        {
            using var connection = CreateConnection();
            var summary = await connection.QueryAsync<ClientActivitySummary>(
                "sp_GetClientActivitySummary",
                new { StartDate = startDate, EndDate = endDate, TopN = topN },
                commandType: CommandType.StoredProcedure
            );

            return summary.ToList();
        }

        public async Task<List<TicketTypeDistribution>> GetTicketTypeDistributionAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            using var connection = CreateConnection();
            var distribution = await connection.QueryAsync<TicketTypeDistribution>(
                "sp_GetTicketTypeDistribution",
                new { StartDate = startDate, EndDate = endDate },
                commandType: CommandType.StoredProcedure
            );

            return distribution.ToList();
        }

        public async Task<List<SLAComplianceReport>> GetSLAComplianceReportAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            using var connection = CreateConnection();
            var report = await connection.QueryAsync<SLAComplianceReport>(
                "sp_GetSLAComplianceReport",
                new { StartDate = startDate, EndDate = endDate },
                commandType: CommandType.StoredProcedure
            );

            return report.ToList();
        }

        public async Task<List<TimeBasedAnalytics>> GetTimeBasedAnalyticsAsync(DateTime? startDate = null, DateTime? endDate = null, string granularity = "day")
        {
            using var connection = CreateConnection();
            var analytics = await connection.QueryAsync<TimeBasedAnalytics>(
                "sp_GetTimeBasedAnalytics",
                new { StartDate = startDate, EndDate = endDate, Granularity = granularity },
                commandType: CommandType.StoredProcedure
            );

            return analytics.ToList();
        }

        public async Task<List<UserActivityAnalytics>> GetUserActivityAnalyticsAsync(int? userId = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            using var connection = CreateConnection();
            var analytics = await connection.QueryAsync<UserActivityAnalytics>(
                "sp_GetUserActivityAnalytics",
                new { UserId = userId, StartDate = startDate, EndDate = endDate },
                commandType: CommandType.StoredProcedure
            );

            return analytics.ToList();
        }

        public async Task<List<DashboardWidget>> GetUserWidgetsAsync(int userId)
        {
            using var connection = CreateConnection();
            var widgets = await connection.QueryAsync<DashboardWidget>(
                "sp_GetUserDashboardWidgets",
                new { UserId = userId },
                commandType: CommandType.StoredProcedure
            );

            return widgets.ToList();
        }

        public async Task<DashboardWidget> CreateWidgetAsync(int userId, CreateDashboardWidgetRequestDTO request)
        {
            using var connection = CreateConnection();
            
            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            parameters.Add("@WidgetType", request.WidgetType);
            parameters.Add("@WidgetTitle", request.WidgetTitle);
            parameters.Add("@Configuration", request.Configuration);
            parameters.Add("@Position", request.Position);
            parameters.Add("@Size", request.Size);
            parameters.Add("@IsVisible", request.IsVisible);
            parameters.Add("@WidgetId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var widget = await connection.QueryFirstOrDefaultAsync<DashboardWidget>(
                "sp_CreateDashboardWidget",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return widget ?? throw new Exception("Failed to create widget");
        }

        public async Task<DashboardWidget> UpdateWidgetAsync(int widgetId, int userId, UpdateDashboardWidgetRequestDTO request)
        {
            using var connection = CreateConnection();
            
            var parameters = new
            {
                WidgetId = widgetId,
                UserId = userId,
                WidgetTitle = request.WidgetTitle,
                Configuration = request.Configuration,
                Position = request.Position,
                Size = request.Size,
                IsVisible = request.IsVisible
            };

            var widget = await connection.QueryFirstOrDefaultAsync<DashboardWidget>(
                "sp_UpdateDashboardWidget",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return widget ?? throw new Exception("Widget not found or update failed");
        }

        public async Task<bool> DeleteWidgetAsync(int widgetId, int userId)
        {
            using var connection = CreateConnection();
            
            try
            {
                await connection.ExecuteAsync(
                    "sp_DeleteDashboardWidget",
                    new { WidgetId = widgetId, UserId = userId },
                    commandType: CommandType.StoredProcedure
                );
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
