using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MrAgenticAi.Windows.Models;

/// <summary>
/// Local user profile - stored in SQLite
/// </summary>
[Table("local_profiles")]
public sealed class LocalProfile
{
    [Key]
    [Column("id")]
    public int Id { get; set; } = 1; // Single local profile

    [Required]
    [MaxLength(100)]
    [Column("display_name")]
    public string DisplayName { get; set; } = string.Empty;

    [Column("avatar_path")]
    [MaxLength(500)]
    public string? AvatarPath { get; set; }

    [Column("preferred_language")]
    [MaxLength(10)]
    public string PreferredLanguage { get; set; } = "bn"; // bn or en

    [Column("theme_mode")]
    [MaxLength(20)]
    public string ThemeMode { get; set; } = "dark";

    [Column("companion_enabled")]
    public bool CompanionEnabled { get; set; } = true;

    [Column("companion_tone")]
    [MaxLength(20)]
    public string CompanionTone { get; set; } = "professional"; // professional, friendly, minimal

    [Column("memory_enabled")]
    public bool MemoryEnabled { get; set; } = false;

    [Column("memory_retention_days")]
    public int MemoryRetentionDays { get; set; } = 30;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Conversation metadata
/// </summary>
[Table("conversations")]
public sealed class Conversation
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("title")]
    public string Title { get; set; } = string.Empty;

    [Column("provider_id")]
    [MaxLength(50)]
    public string? ProviderId { get; set; }

    [Column("model_id")]
    [MaxLength(100)]
    public string? ModelId { get; set; }

    [Column("system_prompt")]
    public string? SystemPrompt { get; set; }

    [Column("temperature")]
    public double Temperature { get; set; } = 0.7;

    [Column("is_pinned")]
    public bool IsPinned { get; set; } = false;

    [Column("is_archived")]
    public bool IsArchived { get; set; } = false;

    [Column("message_count")]
    public int MessageCount { get; set; } = 0;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [Column("last_message_at")]
    public DateTime? LastMessageAt { get; set; }
}

/// <summary>
/// Individual message in a conversation
/// </summary>
[Table("messages")]
public sealed class Message
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Required]
    [Column("conversation_id")]
    public long ConversationId { get; set; }

    [Required]
    [MaxLength(20)]
    [Column("role")]
    public string Role { get; set; } = string.Empty; // user, assistant, system, tool

    [Column("content")]
    public string Content { get; set; } = string.Empty;

    [Column("tool_calls")]
    public string? ToolCallsJson { get; set; }

    [Column("tool_call_id")]
    [MaxLength(100)]
    public string? ToolCallId { get; set; }

    [Column("metadata")]
    public string? MetadataJson { get; set; }

    [Column("is_streaming")]
    public bool IsStreaming { get; set; } = false;

    [Column("token_count")]
    public int TokenCount { get; set; } = 0;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// AI Provider configuration (non-secret only)
/// </summary>
[Table("providers")]
public sealed class Provider
{
    [Key]
    [Column("id")]
    [MaxLength(50)]
    public string Id { get; set; } = string.Empty; // gemini, openrouter, opencode, kilo

    [Required]
    [MaxLength(100)]
    [Column("display_name")]
    public string DisplayName { get; set; } = string.Empty;

    [Column("api_base_url")]
    [MaxLength(500)]
    public string? ApiBaseUrl { get; set; }

    [Column("is_enabled")]
    public bool IsEnabled { get; set; } = false;

    [Column("is_configured")]
    public bool IsConfigured { get; set; } = false; // Has valid API key in secure storage

    [Column("models_json")]
    public string ModelsJson { get; set; } = "[]"; // Available models

    [Column("capabilities_json")]
    public string CapabilitiesJson { get; set; } = "[]"; // streaming, tools, vision, etc.

    [Column("sort_order")]
    public int SortOrder { get; set; } = 0;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Tool approval requests
/// </summary>
[Table("tool_approvals")]
public sealed class ToolApproval
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("tool_name")]
    public string ToolName { get; set; } = string.Empty;

    [Column("arguments_json")]
    public string ArgumentsJson { get; set; } = "{}";

    [MaxLength(50)]
    [Column("risk_level")]
    public string RiskLevel { get; set; } = "medium"; // low, medium, high, critical

    [MaxLength(20)]
    [Column("status")]
    public string Status { get; set; } = "pending"; // pending, approved, denied, approved_session

    [Column("conversation_id")]
    public long? ConversationId { get; set; }

    [Column("message_id")]
    public long? MessageId { get; set; }

    [Column("reason")]
    public string? Reason { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("decided_at")]
    public DateTime? DecidedAt { get; set; }
}

/// <summary>
/// Audit log - append only
/// </summary>
[Table("audit_log")]
public sealed class AuditLog
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("event_type")]
    public string EventType { get; set; } = string.Empty; // tool_executed, key_added, data_exported, etc.

    [MaxLength(100)]
    [Column("entity_type")]
    public string? EntityType { get; set; }

    [Column("entity_id")]
    public long? EntityId { get; set; }

    [Column("details_json")]
    public string DetailsJson { get; set; } = "{}";

    [MaxLength(50)]
    [Column("severity")]
    public string Severity { get; set; } = "info"; // info, warning, critical

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Offline outbox queue for sync
/// </summary>
[Table("sync_outbox")]
public sealed class SyncOutbox
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("operation_id")]
    public string OperationId { get; set; } = Guid.NewGuid().ToString();

    [Required]
    [MaxLength(50)]
    [Column("operation_type")]
    public string OperationType { get; set; } = string.Empty; // send_message, approve_tool, update_profile

    [Column("payload_json")]
    public string PayloadJson { get; set; } = "{}";

    [Column("retry_count")]
    public int RetryCount { get; set; } = 0;

    [Column("max_retries")]
    public int MaxRetries { get; set; } = 5;

    [Column("status")]
    [MaxLength(20)]
    public string Status { get; set; } = "pending"; // pending, processing, completed, failed, dead_letter

    [Column("last_error")]
    public string? LastError { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("next_retry_at")]
    public DateTime? NextRetryAt { get; set; }

    [Column("completed_at")]
    public DateTime? CompletedAt { get; set; }
}