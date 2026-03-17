using System;
using System.Collections.Generic;

namespace DevOpsTicketSystem.DTOs
{
    // =============================================
    // SQL Connection Configuration DTOs
    // =============================================

    public class ClientSqlConfigDto
    {
        public int ConfigId { get; set; }
        public string Name { get; set; }
        public bool IsEnabled { get; set; }
        public string ConnectionString { get; set; }
        public string ServerAddress { get; set; }
        public string DatabaseName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public bool UseWindowsAuth { get; set; }
        public string QueryType { get; set; } // table, view, stored_procedure, custom_query
        public string SourceTableOrQuery { get; set; }
        public Dictionary<string, string> FieldMappings { get; set; }
        public string SyncSchedule { get; set; } // manual, hourly, daily, weekly
        public DateTime? LastSyncAt { get; set; }
        public DateTime? NextSyncAt { get; set; }
        public string SyncStatus { get; set; }
        public int CreatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? LastTestAt { get; set; }
        public bool? LastTestStatus { get; set; }
        public string LastTestMessage { get; set; }
    }

    public class UpsertClientSqlConfigRequest
    {
        public int? ConfigId { get; set; }
        public string Name { get; set; }
        public bool IsEnabled { get; set; }
        public string ConnectionString { get; set; }
        public string ServerAddress { get; set; }
        public string DatabaseName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public bool UseWindowsAuth { get; set; }
        public string QueryType { get; set; } = "table";
        public string SourceTableOrQuery { get; set; }
        public Dictionary<string, string> FieldMappings { get; set; }
        public string SyncSchedule { get; set; } = "manual";
    }

    public class TestClientSqlConnectionRequest
    {
        public string ConnectionString { get; set; }
        public string ServerAddress { get; set; }
        public string DatabaseName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public bool UseWindowsAuth { get; set; }
        public string TestQuery { get; set; } // Optional test query
    }

    public class TestClientSqlConnectionResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string ServerVersion { get; set; }
        public List<string> AvailableTables { get; set; }
        public int? TestRecordCount { get; set; }
    }

    // =============================================
    // Sync Operation DTOs
    // =============================================

    public class SyncClientsRequest
    {
        public int ConfigId { get; set; }
        public bool FullSync { get; set; } = true;
        public string CustomQuery { get; set; } // Override default query
    }

    public class SyncClientsResponse
    {
        public bool Success { get; set; }
        public int RecordsFetched { get; set; }
        public int RecordsCreated { get; set; }
        public int RecordsUpdated { get; set; }
        public int RecordsSkipped { get; set; }
        public int RecordsFailed { get; set; }
        public string ErrorMessage { get; set; }
        public int DurationMs { get; set; }
        public List<string> Errors { get; set; }
    }

    public class ClientSqlSyncLogDto
    {
        public int SyncLogId { get; set; }
        public int ConfigId { get; set; }
        public string ConfigName { get; set; }
        public string SyncType { get; set; }
        public bool Success { get; set; }
        public int RecordsFetched { get; set; }
        public int RecordsCreated { get; set; }
        public int RecordsUpdated { get; set; }
        public int RecordsSkipped { get; set; }
        public int RecordsFailed { get; set; }
        public string ErrorMessage { get; set; }
        public string QueryExecuted { get; set; }
        public int? DurationMs { get; set; }
        public int? TriggeredByUserId { get; set; }
        public string TriggeredByUserName { get; set; }
        public string TriggeredBy { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class LogClientSqlSyncRequest
    {
        public int ConfigId { get; set; }
        public string SyncType { get; set; }
        public bool Success { get; set; }
        public int RecordsFetched { get; set; }
        public int RecordsCreated { get; set; }
        public int RecordsUpdated { get; set; }
        public int RecordsSkipped { get; set; }
        public int RecordsFailed { get; set; }
        public string ErrorMessage { get; set; }
        public string QueryExecuted { get; set; }
        public int? DurationMs { get; set; }
        public string TriggeredBy { get; set; } = "manual";
    }

    // =============================================
    // Field Mapping DTOs
    // =============================================

    public class ClientSqlFieldMappingDto
    {
        public int MappingId { get; set; }
        public int ConfigId { get; set; }
        public string ExternalFieldName { get; set; }
        public string InternalFieldName { get; set; }
        public string DataType { get; set; }
        public bool IsRequired { get; set; }
        public bool IsUniqueKey { get; set; }
        public string DefaultValue { get; set; }
        public string TransformationRule { get; set; }
    }

    // =============================================
    // Query Execution DTOs
    // =============================================

    public class ExecuteQueryRequest
    {
        public int ConfigId { get; set; }
        public string Query { get; set; }
        public int MaxRows { get; set; } = 100;
    }

    public class ExecuteQueryResponse
    {
        public bool Success { get; set; }
        public List<Dictionary<string, object>> Rows { get; set; }
        public int RowCount { get; set; }
        public List<string> Columns { get; set; }
        public string ErrorMessage { get; set; }
    }

    // =============================================
    // Schema Discovery DTOs
    // =============================================

    public class GetTablesRequest
    {
        public int ConfigId { get; set; }
    }

    public class GetTablesResponse
    {
        public bool Success { get; set; }
        public List<TableInfo> Tables { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class TableInfo
    {
        public string TableName { get; set; }
        public string Schema { get; set; }
        public string Type { get; set; } // Table, View
        public int? RowCount { get; set; }
    }

    public class GetTableColumnsRequest
    {
        public int ConfigId { get; set; }
        public string TableName { get; set; }
    }

    public class GetTableColumnsResponse
    {
        public bool Success { get; set; }
        public List<ColumnInfo> Columns { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class ColumnInfo
    {
        public string ColumnName { get; set; }
        public string DataType { get; set; }
        public bool IsNullable { get; set; }
        public bool IsPrimaryKey { get; set; }
        public int? MaxLength { get; set; }
    }

    // =============================================
    // Preview DTOs
    // =============================================

    public class PreviewSyncRequest
    {
        public int ConfigId { get; set; }
        public int MaxRecords { get; set; } = 10;
    }

    public class PreviewSyncResponse
    {
        public bool Success { get; set; }
        public List<Dictionary<string, object>> SampleRecords { get; set; }
        public Dictionary<string, string> FieldMappings { get; set; }
        public List<string> MappingIssues { get; set; }
        public string ErrorMessage { get; set; }
    }

    // =============================================
    // Sync Summary DTOs
    // =============================================

    public class SyncSummaryDto
    {
        public int ConfigId { get; set; }
        public string ConfigName { get; set; }
        public bool IsEnabled { get; set; }
        public string SyncSchedule { get; set; }
        public DateTime? LastSyncAt { get; set; }
        public DateTime? NextSyncAt { get; set; }
        public string SyncStatus { get; set; }
        public int TotalSyncs { get; set; }
        public int SuccessfulSyncs { get; set; }
        public int FailedSyncs { get; set; }
        public int TotalRecordsSynced { get; set; }
    }
}
