using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using DevOpsTicketSystem.DTOs;
using DevOpsTicketSystem.Repositories;
using Microsoft.Extensions.Logging;

namespace DevOpsTicketSystem.Services
{
    public interface IClientSqlIntegrationService
    {
        Task<List<ClientSqlConfigDto>> GetConfigsAsync(bool? isEnabled = null);
        Task<ClientSqlConfigDto> GetConfigAsync(int configId);
        Task<ClientSqlConfigDto> SaveConfigAsync(UpsertClientSqlConfigRequest request, int userId);
        Task<bool> DeleteConfigAsync(int configId);
        Task<TestClientSqlConnectionResponse> TestConnectionAsync(TestClientSqlConnectionRequest request);
        Task<SyncClientsResponse> SyncClientsAsync(SyncClientsRequest request, int userId);
        Task<ExecuteQueryResponse> ExecuteQueryAsync(ExecuteQueryRequest request);
        Task<GetTablesResponse> GetTablesAsync(GetTablesRequest request);
        Task<GetTableColumnsResponse> GetTableColumnsAsync(GetTableColumnsRequest request);
        Task<PreviewSyncResponse> PreviewSyncAsync(PreviewSyncRequest request);
    }

    public class ClientSqlIntegrationService : IClientSqlIntegrationService
    {
        private readonly IClientSqlRepository _repository;
        private readonly IExternalSqlClient _sqlClient;
        private readonly IClientRepository _clientRepository;
        private readonly ILogger<ClientSqlIntegrationService> _logger;

        public ClientSqlIntegrationService(
            IClientSqlRepository repository,
            IExternalSqlClient sqlClient,
            IClientRepository clientRepository,
            ILogger<ClientSqlIntegrationService> logger)
        {
            _repository = repository;
            _sqlClient = sqlClient;
            _clientRepository = clientRepository;
            _logger = logger;
        }

        /// <summary>
        /// Get all configurations
        /// </summary>
        public async Task<List<ClientSqlConfigDto>> GetConfigsAsync(bool? isEnabled = null)
        {
            return await _repository.GetConfigsAsync(isEnabled);
        }

        /// <summary>
        /// Get single configuration
        /// </summary>
        public async Task<ClientSqlConfigDto> GetConfigAsync(int configId)
        {
            return await _repository.GetConfigAsync(configId);
        }

        /// <summary>
        /// Save configuration
        /// </summary>
        public async Task<ClientSqlConfigDto> SaveConfigAsync(UpsertClientSqlConfigRequest request, int userId)
        {
            try
            {
                // Save configuration
                var config = await _repository.UpsertConfigAsync(request, userId);

                // If enabled, test the connection
                if (request.IsEnabled)
                {
                    try
                    {
                        var testRequest = new TestClientSqlConnectionRequest
                        {
                            ConnectionString = config.ConnectionString,
                            ServerAddress = request.ServerAddress,
                            DatabaseName = request.DatabaseName,
                            Username = request.Username,
                            Password = request.Password,
                            UseWindowsAuth = request.UseWindowsAuth
                        };

                        var testResult = await TestConnectionAsync(testRequest);

                        await _repository.UpdateTestStatusAsync(
                            config.ConfigId,
                            testResult.Success,
                            testResult.Message);
                    }
                    catch (Exception testEx)
                    {
                        _logger.LogWarning(testEx, "Failed to test SQL connection after saving config");
                        await _repository.UpdateTestStatusAsync(
                            config.ConfigId,
                            false,
                            testEx.Message);
                    }
                }

                return config;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving client SQL config");
                throw;
            }
        }

        /// <summary>
        /// Delete configuration
        /// </summary>
        public async Task<bool> DeleteConfigAsync(int configId)
        {
            return await _repository.DeleteConfigAsync(configId);
        }

        /// <summary>
        /// Test connection to external SQL Server
        /// </summary>
        public async Task<TestClientSqlConnectionResponse> TestConnectionAsync(TestClientSqlConnectionRequest request)
        {
            var stopwatch = Stopwatch.StartNew();

            try
            {
                // Build connection string if not provided
                string connectionString = request.ConnectionString;
                if (string.IsNullOrEmpty(connectionString))
                {
                    connectionString = ExternalSqlClient.BuildConnectionString(
                        request.ServerAddress,
                        request.DatabaseName,
                        request.Username,
                        request.Password,
                        request.UseWindowsAuth);
                }

                // Test connection
                var canConnect = await _sqlClient.TestConnectionAsync(connectionString);

                if (!canConnect)
                {
                    return new TestClientSqlConnectionResponse
                    {
                        Success = false,
                        Message = "Failed to connect to SQL Server. Please check your credentials."
                    };
                }

                // Get server version
                var serverVersion = await _sqlClient.GetServerVersionAsync(connectionString);

                // Get available tables
                var tables = await _sqlClient.GetTablesAsync(connectionString);

                stopwatch.Stop();

                // Execute test query if provided
                int? testRecordCount = null;
                if (!string.IsNullOrEmpty(request.TestQuery))
                {
                    try
                    {
                        var testResults = await _sqlClient.ExecuteQueryAsync(
                            connectionString, 
                            request.TestQuery, 
                            10);
                        testRecordCount = testResults.Count;
                    }
                    catch
                    {
                        // If test query fails, just continue
                    }
                }

                return new TestClientSqlConnectionResponse
                {
                    Success = true,
                    Message = $"Successfully connected to SQL Server ({stopwatch.ElapsedMilliseconds}ms)",
                    ServerVersion = serverVersion,
                    AvailableTables = tables.Select(t => $"{t.Schema}.{t.TableName}").ToList(),
                    TestRecordCount = testRecordCount
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Failed to test SQL connection");

                return new TestClientSqlConnectionResponse
                {
                    Success = false,
                    Message = $"Connection failed: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// Sync clients from external SQL database
        /// </summary>
        public async Task<SyncClientsResponse> SyncClientsAsync(SyncClientsRequest request, int userId)
        {
            var stopwatch = Stopwatch.StartNew();
            var errors = new List<string>();

            int recordsFetched = 0;
            int recordsCreated = 0;
            int recordsUpdated = 0;
            int recordsSkipped = 0;
            int recordsFailed = 0;

            try
            {
                // Get configuration
                var config = await _repository.GetConfigAsync(request.ConfigId);
                if (config == null || !config.IsEnabled)
                {
                    throw new Exception("Configuration not found or disabled");
                }

                // Build query
                string query = request.CustomQuery ?? BuildQuery(config);

                // Execute query to get external data
                var externalData = await _sqlClient.ExecuteQueryAsync(
                    config.ConnectionString,
                    query,
                    10000); // Max 10k records per sync

                recordsFetched = externalData.Count;

                // Sync each record
                foreach (var externalRecord in externalData)
                {
                    try
                    {
                        var mappedClient = MapExternalRecordToClient(externalRecord, config.FieldMappings);

                        // Check if client exists (by email or external ID)
                        var existingClient = await FindExistingClientAsync(mappedClient);

                        if (existingClient != null)
                        {
                            // Update existing client
                            var updateRequest = new UpdateClientRequest
                            {
                                Name = mappedClient.Name,
                                Email = mappedClient.Email,
                                Phone = mappedClient.Phone,
                                Company = mappedClient.Company,
                                Address = mappedClient.Address,
                                Notes = mappedClient.Notes
                            };

                            await _clientRepository.UpdateClientAsync(existingClient.ClientId, updateRequest, userId);
                            recordsUpdated++;
                        }
                        else
                        {
                            // Create new client
                            var createRequest = new CreateClientRequest
                            {
                                Name = mappedClient.Name,
                                Email = mappedClient.Email,
                                Phone = mappedClient.Phone,
                                Company = mappedClient.Company,
                                Address = mappedClient.Address,
                                Notes = mappedClient.Notes
                            };

                            await _clientRepository.CreateClientAsync(createRequest, userId);
                            recordsCreated++;
                        }
                    }
                    catch (Exception ex)
                    {
                        recordsFailed++;
                        errors.Add($"Failed to sync record: {ex.Message}");
                        _logger.LogWarning(ex, "Failed to sync individual record");
                    }
                }

                stopwatch.Stop();

                // Log successful sync
                await _repository.LogSyncAsync(new LogClientSqlSyncRequest
                {
                    ConfigId = request.ConfigId,
                    SyncType = request.FullSync ? "full_sync" : "incremental_sync",
                    Success = true,
                    RecordsFetched = recordsFetched,
                    RecordsCreated = recordsCreated,
                    RecordsUpdated = recordsUpdated,
                    RecordsSkipped = recordsSkipped,
                    RecordsFailed = recordsFailed,
                    QueryExecuted = query,
                    DurationMs = (int)stopwatch.ElapsedMilliseconds,
                    TriggeredBy = "manual"
                }, userId);

                // Calculate next sync time
                await CalculateAndUpdateNextSyncAsync(config);

                return new SyncClientsResponse
                {
                    Success = true,
                    RecordsFetched = recordsFetched,
                    RecordsCreated = recordsCreated,
                    RecordsUpdated = recordsUpdated,
                    RecordsSkipped = recordsSkipped,
                    RecordsFailed = recordsFailed,
                    DurationMs = (int)stopwatch.ElapsedMilliseconds,
                    Errors = errors
                };
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, $"Error syncing clients from SQL config {request.ConfigId}");

                // Log failed sync
                await _repository.LogSyncAsync(new LogClientSqlSyncRequest
                {
                    ConfigId = request.ConfigId,
                    SyncType = request.FullSync ? "full_sync" : "incremental_sync",
                    Success = false,
                    RecordsFetched = recordsFetched,
                    RecordsCreated = recordsCreated,
                    RecordsUpdated = recordsUpdated,
                    RecordsSkipped = recordsSkipped,
                    RecordsFailed = recordsFailed,
                    ErrorMessage = ex.Message,
                    DurationMs = (int)stopwatch.ElapsedMilliseconds,
                    TriggeredBy = "manual"
                }, userId);

                return new SyncClientsResponse
                {
                    Success = false,
                    RecordsFetched = recordsFetched,
                    RecordsCreated = recordsCreated,
                    RecordsUpdated = recordsUpdated,
                    RecordsSkipped = recordsSkipped,
                    RecordsFailed = recordsFailed,
                    ErrorMessage = ex.Message,
                    DurationMs = (int)stopwatch.ElapsedMilliseconds,
                    Errors = errors
                };
            }
        }

        /// <summary>
        /// Execute custom query
        /// </summary>
        public async Task<ExecuteQueryResponse> ExecuteQueryAsync(ExecuteQueryRequest request)
        {
            try
            {
                var config = await _repository.GetConfigAsync(request.ConfigId);
                if (config == null)
                {
                    throw new Exception("Configuration not found");
                }

                var results = await _sqlClient.ExecuteQueryAsync(
                    config.ConnectionString,
                    request.Query,
                    request.MaxRows);

                var columns = results.Count > 0 
                    ? results[0].Keys.ToList() 
                    : new List<string>();

                return new ExecuteQueryResponse
                {
                    Success = true,
                    Rows = results,
                    RowCount = results.Count,
                    Columns = columns
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing query");
                return new ExecuteQueryResponse
                {
                    Success = false,
                    ErrorMessage = ex.Message
                };
            }
        }

        /// <summary>
        /// Get tables from external database
        /// </summary>
        public async Task<GetTablesResponse> GetTablesAsync(GetTablesRequest request)
        {
            try
            {
                var config = await _repository.GetConfigAsync(request.ConfigId);
                if (config == null)
                {
                    throw new Exception("Configuration not found");
                }

                var tables = await _sqlClient.GetTablesAsync(config.ConnectionString);

                return new GetTablesResponse
                {
                    Success = true,
                    Tables = tables
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting tables");
                return new GetTablesResponse
                {
                    Success = false,
                    ErrorMessage = ex.Message
                };
            }
        }

        /// <summary>
        /// Get columns for a table
        /// </summary>
        public async Task<GetTableColumnsResponse> GetTableColumnsAsync(GetTableColumnsRequest request)
        {
            try
            {
                var config = await _repository.GetConfigAsync(request.ConfigId);
                if (config == null)
                {
                    throw new Exception("Configuration not found");
                }

                var columns = await _sqlClient.GetTableColumnsAsync(
                    config.ConnectionString,
                    request.TableName);

                return new GetTableColumnsResponse
                {
                    Success = true,
                    Columns = columns
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting table columns");
                return new GetTableColumnsResponse
                {
                    Success = false,
                    ErrorMessage = ex.Message
                };
            }
        }

        /// <summary>
        /// Preview sync results without actually syncing
        /// </summary>
        public async Task<PreviewSyncResponse> PreviewSyncAsync(PreviewSyncRequest request)
        {
            try
            {
                var config = await _repository.GetConfigAsync(request.ConfigId);
                if (config == null)
                {
                    throw new Exception("Configuration not found");
                }

                var query = BuildQuery(config);
                var sampleRecords = await _sqlClient.ExecuteQueryAsync(
                    config.ConnectionString,
                    query,
                    request.MaxRecords);

                var mappingIssues = new List<string>();

                // Check field mappings
                if (sampleRecords.Count > 0)
                {
                    var externalFields = sampleRecords[0].Keys.ToHashSet();
                    
                    foreach (var mapping in config.FieldMappings)
                    {
                        if (!externalFields.Contains(mapping.Key))
                        {
                            mappingIssues.Add($"External field '{mapping.Key}' not found in query results");
                        }
                    }
                }

                return new PreviewSyncResponse
                {
                    Success = true,
                    SampleRecords = sampleRecords,
                    FieldMappings = config.FieldMappings,
                    MappingIssues = mappingIssues
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error previewing sync");
                return new PreviewSyncResponse
                {
                    Success = false,
                    ErrorMessage = ex.Message
                };
            }
        }

        // =============================================
        // Private Helper Methods
        // =============================================

        private string BuildQuery(ClientSqlConfigDto config)
        {
            switch (config.QueryType.ToLower())
            {
                case "table":
                case "view":
                    return $"SELECT * FROM {ExternalSqlClient.SanitizeSqlIdentifier(config.SourceTableOrQuery)}";
                
                case "stored_procedure":
                    return $"EXEC {ExternalSqlClient.SanitizeSqlIdentifier(config.SourceTableOrQuery)}";
                
                case "custom_query":
                    return config.SourceTableOrQuery;
                
                default:
                    throw new Exception($"Unknown query type: {config.QueryType}");
            }
        }

        private ClientDto MapExternalRecordToClient(
            Dictionary<string, object> externalRecord,
            Dictionary<string, string> fieldMappings)
        {
            var client = new ClientDto();

            foreach (var mapping in fieldMappings)
            {
                var externalField = mapping.Key;
                var internalField = mapping.Value;

                if (!externalRecord.ContainsKey(externalField))
                    continue;

                var value = externalRecord[externalField]?.ToString();

                switch (internalField.ToLower())
                {
                    case "name":
                        client.Name = value;
                        break;
                    case "email":
                        client.Email = value;
                        break;
                    case "phone":
                        client.Phone = value;
                        break;
                    case "company":
                        client.Company = value;
                        break;
                    case "address":
                        client.Address = value;
                        break;
                    case "notes":
                        client.Notes = value;
                        break;
                }
            }

            return client;
        }

        private async Task<ClientDto> FindExistingClientAsync(ClientDto mappedClient)
        {
            // Try to find by email first
            if (!string.IsNullOrEmpty(mappedClient.Email))
            {
                var clients = await _clientRepository.GetClientsAsync(1, 1000);
                return clients.Clients.FirstOrDefault(c => 
                    c.Email?.Equals(mappedClient.Email, StringComparison.OrdinalIgnoreCase) == true);
            }

            return null;
        }

        private async Task CalculateAndUpdateNextSyncAsync(ClientSqlConfigDto config)
        {
            DateTime? nextSync = null;

            switch (config.SyncSchedule.ToLower())
            {
                case "hourly":
                    nextSync = DateTime.UtcNow.AddHours(1);
                    break;
                case "daily":
                    nextSync = DateTime.UtcNow.AddDays(1);
                    break;
                case "weekly":
                    nextSync = DateTime.UtcNow.AddDays(7);
                    break;
                case "manual":
                default:
                    nextSync = null;
                    break;
            }

            if (nextSync.HasValue)
            {
                await _repository.UpdateNextSyncAsync(config.ConfigId, nextSync.Value);
            }
        }
    }
}
