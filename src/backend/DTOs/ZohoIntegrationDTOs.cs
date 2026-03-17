using System;
using System.Collections.Generic;

namespace DevOpsTicketSystem.DTOs
{
    // =============================================
    // Zoho Integration Configuration DTOs
    // =============================================

    public class ZohoConfigDto
    {
        public int ConfigId { get; set; }
        public string Name { get; set; }
        public bool IsEnabled { get; set; }
        public string OrganizationId { get; set; }
        public string DepartmentId { get; set; }
        public string ApiToken { get; set; }
        public string Email { get; set; }
        public string DataCenter { get; set; } = "com"; // com, eu, in, au, etc.
        public Dictionary<string, string> CustomFieldMappings { get; set; }
        public int CreatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? LastSyncAt { get; set; }
        public DateTime? LastTestAt { get; set; }
        public bool? LastTestStatus { get; set; }
        public string LastTestMessage { get; set; }
    }

    public class UpsertZohoConfigRequest
    {
        public int? ConfigId { get; set; }
        public string Name { get; set; }
        public bool IsEnabled { get; set; }
        public string OrganizationId { get; set; }
        public string DepartmentId { get; set; }
        public string ApiToken { get; set; }
        public string Email { get; set; }
        public string DataCenter { get; set; } = "com";
        public Dictionary<string, string> CustomFieldMappings { get; set; }
    }

    public class TestZohoConnectionRequest
    {
        public string OrganizationId { get; set; }
        public string ApiToken { get; set; }
        public string DataCenter { get; set; } = "com";
    }

    public class TestZohoConnectionResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public ZohoOrganizationInfo OrganizationInfo { get; set; }
    }

    // =============================================
    // Zoho Ticket Link DTOs
    // =============================================

    public class ZohoTicketLinkDto
    {
        public int LinkId { get; set; }
        public int TicketId { get; set; }
        public string ZohoTicketId { get; set; }
        public string ZohoTicketNumber { get; set; }
        public string ZohoTicketUrl { get; set; }
        public string SyncStatus { get; set; } // synced, pending, error, conflict
        public string SyncDirection { get; set; } // to_zoho, from_zoho, bidirectional
        public DateTime? LastSyncedAt { get; set; }
        public string SyncError { get; set; }
        public int SyncAttempts { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class CreateZohoTicketRequest
    {
        public int TicketId { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; }
        public string DepartmentId { get; set; }
        public string ContactEmail { get; set; }
        public Dictionary<string, object> CustomFields { get; set; }
    }

    public class CreateZohoTicketResponse
    {
        public bool Success { get; set; }
        public string ZohoTicketId { get; set; }
        public string ZohoTicketNumber { get; set; }
        public string ZohoTicketUrl { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class UpdateZohoTicketRequest
    {
        public string ZohoTicketId { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public string Priority { get; set; }
        public string Status { get; set; }
        public Dictionary<string, object> CustomFields { get; set; }
    }

    // =============================================
    // Zoho Sync Log DTOs
    // =============================================

    public class ZohoSyncLogDto
    {
        public int SyncLogId { get; set; }
        public int? TicketId { get; set; }
        public string ZohoTicketId { get; set; }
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

    public class LogZohoSyncRequest
    {
        public int? TicketId { get; set; }
        public string ZohoTicketId { get; set; }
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
    // Zoho API Response DTOs
    // =============================================

    public class ZohoOrganizationInfo
    {
        public string OrganizationId { get; set; }
        public string CompanyName { get; set; }
        public string Email { get; set; }
        public string DataCenter { get; set; }
        public List<ZohoDepartment> Departments { get; set; }
    }

    public class ZohoDepartment
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsDefault { get; set; }
    }

    public class ZohoTicketDto
    {
        public string Id { get; set; }
        public string TicketNumber { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public string Priority { get; set; }
        public string DepartmentId { get; set; }
        public ZohoContact Contact { get; set; }
        public ZohoAgent AssignedAgent { get; set; }
        public DateTime CreatedTime { get; set; }
        public DateTime ModifiedTime { get; set; }
        public string WebUrl { get; set; }
        public Dictionary<string, object> CustomFields { get; set; }
    }

    public class ZohoContact
    {
        public string Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }

    public class ZohoAgent
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }

    public class ZohoApiError
    {
        public string ErrorCode { get; set; }
        public string Message { get; set; }
        public int StatusCode { get; set; }
    }

    // =============================================
    // Zoho Webhook DTOs (for receiving updates from Zoho)
    // =============================================

    public class ZohoWebhookPayload
    {
        public string EventType { get; set; } // ticket.created, ticket.updated, etc.
        public string TicketId { get; set; }
        public ZohoTicketDto Ticket { get; set; }
        public DateTime EventTime { get; set; }
    }

    // =============================================
    // Zoho Comment DTOs
    // =============================================

    public class ZohoCommentDto
    {
        public string Id { get; set; }
        public string Content { get; set; }
        public string AuthorName { get; set; }
        public string AuthorEmail { get; set; }
        public bool IsPublic { get; set; }
        public DateTime CreatedTime { get; set; }
    }

    public class AddZohoCommentRequest
    {
        public string ZohoTicketId { get; set; }
        public string Content { get; set; }
        public bool IsPublic { get; set; } = true;
    }

    // =============================================
    // Zoho Attachment DTOs
    // =============================================

    public class ZohoAttachmentDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public long Size { get; set; }
        public string ContentType { get; set; }
        public string Href { get; set; }
    }

    // =============================================
    // Sync Status DTOs
    // =============================================

    public class SyncStatusDto
    {
        public int TicketId { get; set; }
        public bool IsSynced { get; set; }
        public string ZohoTicketId { get; set; }
        public string ZohoTicketUrl { get; set; }
        public DateTime? LastSyncedAt { get; set; }
        public string SyncStatus { get; set; }
        public string SyncError { get; set; }
        public int SyncAttempts { get; set; }
    }

    public class BulkSyncRequest
    {
        public List<int> TicketIds { get; set; }
        public bool ForceSync { get; set; } = false;
    }

    public class BulkSyncResponse
    {
        public int TotalTickets { get; set; }
        public int SuccessfulSyncs { get; set; }
        public int FailedSyncs { get; set; }
        public List<SyncResult> Results { get; set; }
    }

    public class SyncResult
    {
        public int TicketId { get; set; }
        public bool Success { get; set; }
        public string ZohoTicketId { get; set; }
        public string ErrorMessage { get; set; }
    }

    // =============================================
    // Field Mapping DTOs
    // =============================================

    public class FieldMappingDto
    {
        public int MappingId { get; set; }
        public int ConfigId { get; set; }
        public string InternalFieldName { get; set; }
        public string ZohoFieldName { get; set; }
        public string FieldType { get; set; }
        public bool IsRequired { get; set; }
        public string DefaultValue { get; set; }
        public string TransformationRule { get; set; }
    }

    public class UpsertFieldMappingRequest
    {
        public int? MappingId { get; set; }
        public string InternalFieldName { get; set; }
        public string ZohoFieldName { get; set; }
        public string FieldType { get; set; }
        public bool IsRequired { get; set; }
        public string DefaultValue { get; set; }
    }
}
