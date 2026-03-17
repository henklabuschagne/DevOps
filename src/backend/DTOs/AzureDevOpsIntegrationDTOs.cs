using System;
using System.Collections.Generic;

namespace DevOpsTicketSystem.DTOs
{
    // =============================================
    // Azure DevOps Configuration DTOs
    // =============================================

    public class AzureDevOpsConfigDto
    {
        public int ConfigId { get; set; }
        public string Name { get; set; }
        public bool IsEnabled { get; set; }
        public string Organization { get; set; }
        public string Project { get; set; }
        public string PersonalAccessToken { get; set; }
        public string WorkItemType { get; set; } // Task, Bug, User Story, Issue
        public string AreaPath { get; set; }
        public string IterationPath { get; set; }
        public string DefaultAssignedTo { get; set; }
        public Dictionary<string, string> CustomFieldMappings { get; set; }
        public int CreatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? LastSyncAt { get; set; }
        public DateTime? LastTestAt { get; set; }
        public bool? LastTestStatus { get; set; }
        public string LastTestMessage { get; set; }
    }

    public class UpsertAzureDevOpsConfigRequest
    {
        public int? ConfigId { get; set; }
        public string Name { get; set; }
        public bool IsEnabled { get; set; }
        public string Organization { get; set; }
        public string Project { get; set; }
        public string PersonalAccessToken { get; set; }
        public string WorkItemType { get; set; } = "Task";
        public string AreaPath { get; set; }
        public string IterationPath { get; set; }
        public string DefaultAssignedTo { get; set; }
        public Dictionary<string, string> CustomFieldMappings { get; set; }
    }

    public class TestAzureDevOpsConnectionRequest
    {
        public string Organization { get; set; }
        public string Project { get; set; }
        public string PersonalAccessToken { get; set; }
    }

    public class TestAzureDevOpsConnectionResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public AzureDevOpsProjectInfo ProjectInfo { get; set; }
    }

    // =============================================
    // Azure DevOps Work Item DTOs
    // =============================================

    public class AzureDevOpsWorkItemLinkDto
    {
        public int LinkId { get; set; }
        public int TicketId { get; set; }
        public string WorkItemId { get; set; }
        public string WorkItemType { get; set; }
        public string WorkItemUrl { get; set; }
        public string SyncStatus { get; set; }
        public string SyncDirection { get; set; }
        public DateTime? LastSyncedAt { get; set; }
        public string SyncError { get; set; }
        public int SyncAttempts { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class CreateWorkItemRequest
    {
        public int TicketId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string WorkItemType { get; set; } = "Task";
        public string Priority { get; set; }
        public string State { get; set; }
        public string AreaPath { get; set; }
        public string IterationPath { get; set; }
        public string AssignedTo { get; set; }
        public Dictionary<string, object> CustomFields { get; set; }
    }

    public class CreateWorkItemResponse
    {
        public bool Success { get; set; }
        public string WorkItemId { get; set; }
        public string WorkItemUrl { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class UpdateWorkItemRequest
    {
        public string WorkItemId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Priority { get; set; }
        public string State { get; set; }
        public string AssignedTo { get; set; }
        public Dictionary<string, object> CustomFields { get; set; }
    }

    // =============================================
    // Azure DevOps API Response DTOs
    // =============================================

    public class AzureDevOpsProjectInfo
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Url { get; set; }
        public string State { get; set; }
        public List<string> Capabilities { get; set; }
    }

    public class AzureDevOpsWorkItem
    {
        public string Id { get; set; }
        public string Rev { get; set; }
        public Dictionary<string, object> Fields { get; set; }
        public string Url { get; set; }
    }

    public class AzureDevOpsWorkItemField
    {
        public string ReferenceName { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public bool IsIdentity { get; set; }
    }

    // =============================================
    // Sync Log DTOs
    // =============================================

    public class AzureDevOpsSyncLogDto
    {
        public int SyncLogId { get; set; }
        public int? TicketId { get; set; }
        public string WorkItemId { get; set; }
        public string Action { get; set; }
        public string Direction { get; set; }
        public bool Success { get; set; }
        public string RequestData { get; set; }
        public string ResponseData { get; set; }
        public string ErrorMessage { get; set; }
        public int? HttpStatusCode { get; set; }
        public int? DurationMs { get; set; }
        public int? TriggeredByUserId { get; set; }
        public string TriggeredByUserName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class LogAzureDevOpsSyncRequest
    {
        public int? TicketId { get; set; }
        public string WorkItemId { get; set; }
        public string Action { get; set; }
        public string Direction { get; set; }
        public bool Success { get; set; }
        public string RequestData { get; set; }
        public string ResponseData { get; set; }
        public string ErrorMessage { get; set; }
        public int? HttpStatusCode { get; set; }
        public int? DurationMs { get; set; }
    }

    // =============================================
    // Azure DevOps Work Item Types
    // =============================================

    public class WorkItemTypeInfo
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public string Color { get; set; }
    }
}
