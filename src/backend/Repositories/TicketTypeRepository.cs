using System.Data;
using System.Data.SqlClient;
using Dapper;
using DevOpsTicketSystem.DTOs;
using DevOpsTicketSystem.Models;
using Microsoft.Extensions.Configuration;

namespace DevOpsTicketSystem.Repositories
{
    public class TicketTypeRepository : ITicketTypeRepository
    {
        private readonly string _connectionString;

        public TicketTypeRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new ArgumentNullException("Connection string not found");
        }

        private IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public async Task<List<TicketType>> GetAllTicketTypesAsync(bool includeInactive = false)
        {
            using var connection = CreateConnection();
            var ticketTypes = await connection.QueryAsync<TicketType>(
                "sp_GetAllTicketTypes",
                new { IncludeInactive = includeInactive },
                commandType: CommandType.StoredProcedure
            );

            return ticketTypes.ToList();
        }

        public async Task<List<ActiveTicketType>> GetActiveTicketTypesAsync()
        {
            using var connection = CreateConnection();
            var activeTypes = await connection.QueryAsync<ActiveTicketType>(
                "sp_GetActiveTicketTypes",
                commandType: CommandType.StoredProcedure
            );

            return activeTypes.ToList();
        }

        public async Task<TicketType?> GetTicketTypeByIdAsync(int ticketTypeId)
        {
            using var connection = CreateConnection();
            var ticketType = await connection.QueryFirstOrDefaultAsync<TicketType>(
                "sp_GetTicketTypeById",
                new { TicketTypeId = ticketTypeId },
                commandType: CommandType.StoredProcedure
            );

            return ticketType;
        }

        public async Task<bool> CheckTypeCodeExistsAsync(string typeCode, int? excludeTypeId = null)
        {
            using var connection = CreateConnection();
            var result = await connection.QueryFirstAsync<int>(
                "sp_CheckTicketTypeCodeExists",
                new { TypeCode = typeCode, ExcludeTypeId = excludeTypeId },
                commandType: CommandType.StoredProcedure
            );

            return result == 1;
        }

        public async Task<TicketType> CreateTicketTypeAsync(CreateTicketTypeRequestDTO request, int createdByUserId)
        {
            using var connection = CreateConnection();
            
            var parameters = new DynamicParameters();
            parameters.Add("@TypeName", request.TypeName);
            parameters.Add("@TypeCode", request.TypeCode);
            parameters.Add("@Description", request.Description);
            parameters.Add("@Category", request.Category);
            parameters.Add("@Icon", request.Icon);
            parameters.Add("@Color", request.Color);
            parameters.Add("@IsActive", request.IsActive);
            parameters.Add("@RequiresApproval", request.RequiresApproval);
            parameters.Add("@DefaultPriority", request.DefaultPriority);
            parameters.Add("@DefaultAssignmentMethod", request.DefaultAssignmentMethod);
            parameters.Add("@EstimatedResolutionHours", request.EstimatedResolutionHours);
            parameters.Add("@SLAResponseHours", request.SLAResponseHours);
            parameters.Add("@SLAResolutionHours", request.SLAResolutionHours);
            parameters.Add("@CustomFieldsSchema", request.CustomFieldsSchema);
            parameters.Add("@WorkflowSteps", request.WorkflowSteps);
            parameters.Add("@AutoCategorizeKeywords", request.AutoCategorizeKeywords);
            parameters.Add("@NotificationTemplateId", request.NotificationTemplateId);
            parameters.Add("@DisplayOrder", request.DisplayOrder);
            parameters.Add("@CreatedByUserId", createdByUserId);
            parameters.Add("@TicketTypeId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var ticketType = await connection.QueryFirstOrDefaultAsync<TicketType>(
                "sp_CreateTicketType",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return ticketType ?? throw new Exception("Failed to create ticket type");
        }

        public async Task<TicketType> UpdateTicketTypeAsync(int ticketTypeId, UpdateTicketTypeRequestDTO request)
        {
            using var connection = CreateConnection();
            
            var parameters = new
            {
                TicketTypeId = ticketTypeId,
                TypeName = request.TypeName,
                TypeCode = request.TypeCode,
                Description = request.Description,
                Category = request.Category,
                Icon = request.Icon,
                Color = request.Color,
                IsActive = request.IsActive,
                RequiresApproval = request.RequiresApproval,
                DefaultPriority = request.DefaultPriority,
                DefaultAssignmentMethod = request.DefaultAssignmentMethod,
                EstimatedResolutionHours = request.EstimatedResolutionHours,
                SLAResponseHours = request.SLAResponseHours,
                SLAResolutionHours = request.SLAResolutionHours,
                CustomFieldsSchema = request.CustomFieldsSchema,
                WorkflowSteps = request.WorkflowSteps,
                AutoCategorizeKeywords = request.AutoCategorizeKeywords,
                NotificationTemplateId = request.NotificationTemplateId,
                DisplayOrder = request.DisplayOrder
            };

            var ticketType = await connection.QueryFirstOrDefaultAsync<TicketType>(
                "sp_UpdateTicketType",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return ticketType ?? throw new Exception("Ticket type not found or update failed");
        }

        public async Task<bool> DeleteTicketTypeAsync(int ticketTypeId)
        {
            using var connection = CreateConnection();
            
            var result = await connection.QueryFirstOrDefaultAsync<int>(
                "sp_DeleteTicketType",
                new { TicketTypeId = ticketTypeId },
                commandType: CommandType.StoredProcedure
            );

            return result == 1;
        }

        public async Task<List<TicketTypeField>> GetTicketTypeFieldsAsync(int ticketTypeId)
        {
            using var connection = CreateConnection();
            var fields = await connection.QueryAsync<TicketTypeField>(
                "sp_GetTicketTypeFields",
                new { TicketTypeId = ticketTypeId },
                commandType: CommandType.StoredProcedure
            );

            return fields.ToList();
        }

        public async Task<TicketTypeField> AddTicketTypeFieldAsync(int ticketTypeId, AddTicketTypeFieldRequestDTO request)
        {
            using var connection = CreateConnection();
            
            var parameters = new DynamicParameters();
            parameters.Add("@TicketTypeId", ticketTypeId);
            parameters.Add("@FieldName", request.FieldName);
            parameters.Add("@FieldLabel", request.FieldLabel);
            parameters.Add("@FieldType", request.FieldType);
            parameters.Add("@FieldOptions", request.FieldOptions);
            parameters.Add("@IsRequired", request.IsRequired);
            parameters.Add("@ValidationRules", request.ValidationRules);
            parameters.Add("@DefaultValue", request.DefaultValue);
            parameters.Add("@Placeholder", request.Placeholder);
            parameters.Add("@HelpText", request.HelpText);
            parameters.Add("@DisplayOrder", request.DisplayOrder);
            parameters.Add("@FieldId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var field = await connection.QueryFirstOrDefaultAsync<TicketTypeField>(
                "sp_AddTicketTypeField",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return field ?? throw new Exception("Failed to add ticket type field");
        }

        public async Task<List<TicketTypeSuggestion>> SuggestTicketTypeAsync(string ticketTitle, string ticketDescription)
        {
            using var connection = CreateConnection();
            var suggestions = await connection.QueryAsync<TicketTypeSuggestion>(
                "sp_SuggestTicketType",
                new { TicketTitle = ticketTitle, TicketDescription = ticketDescription },
                commandType: CommandType.StoredProcedure
            );

            return suggestions.ToList();
        }

        public async Task LogTicketCategorizationAsync(LogCategorizationRequestDTO request)
        {
            using var connection = CreateConnection();
            
            await connection.ExecuteAsync(
                "sp_LogTicketCategorization",
                new
                {
                    TicketId = request.TicketId,
                    SuggestedTypeId = request.SuggestedTypeId,
                    Confidence = request.Confidence,
                    CategorizationMethod = request.CategorizationMethod,
                    AIModelVersion = request.AIModelVersion,
                    MatchedKeywords = request.MatchedKeywords,
                    IsAccepted = request.IsAccepted,
                    AcceptedByUserId = request.AcceptedByUserId
                },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<List<TicketTypeStatistics>> GetTicketTypeStatisticsAsync()
        {
            using var connection = CreateConnection();
            var statistics = await connection.QueryAsync<TicketTypeStatistics>(
                "sp_GetTicketTypeStatistics",
                commandType: CommandType.StoredProcedure
            );

            return statistics.ToList();
        }
    }
}
