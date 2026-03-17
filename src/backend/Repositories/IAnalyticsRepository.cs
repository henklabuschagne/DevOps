using DevOpsTicketSystem.DTOs;
using DevOpsTicketSystem.Models;

namespace DevOpsTicketSystem.Repositories
{
    public interface IAnalyticsRepository
    {
        // Dashboard Analytics
        Task<DashboardOverview> GetDashboardOverviewAsync(int userId, string userRole, DateTime? startDate = null, DateTime? endDate = null);
        Task<List<TicketStatsByStatus>> GetTicketStatsByStatusAsync(DateTime? startDate = null, DateTime? endDate = null, int? clientId = null);
        Task<List<TeamPerformanceMetrics>> GetTeamPerformanceMetricsAsync(DateTime? startDate = null, DateTime? endDate = null);
        Task<List<ClientActivitySummary>> GetClientActivitySummaryAsync(DateTime? startDate = null, DateTime? endDate = null, int topN = 10);
        Task<List<TicketTypeDistribution>> GetTicketTypeDistributionAsync(DateTime? startDate = null, DateTime? endDate = null);
        Task<List<SLAComplianceReport>> GetSLAComplianceReportAsync(DateTime? startDate = null, DateTime? endDate = null);
        Task<List<TimeBasedAnalytics>> GetTimeBasedAnalyticsAsync(DateTime? startDate = null, DateTime? endDate = null, string granularity = "day");
        Task<List<UserActivityAnalytics>> GetUserActivityAnalyticsAsync(int? userId = null, DateTime? startDate = null, DateTime? endDate = null);
        
        // Dashboard Widgets
        Task<List<DashboardWidget>> GetUserWidgetsAsync(int userId);
        Task<DashboardWidget> CreateWidgetAsync(int userId, CreateDashboardWidgetRequestDTO request);
        Task<DashboardWidget> UpdateWidgetAsync(int widgetId, int userId, UpdateDashboardWidgetRequestDTO request);
        Task<bool> DeleteWidgetAsync(int widgetId, int userId);
    }
}
