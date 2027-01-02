using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using MrAgenticAi.Windows.Models;

namespace MrAgenticAi.Windows.Repositories;

/// <summary>
/// SQLite implementation of all repositories
/// </summary>
public sealed class SqliteUnitOfWork : IUnitOfWork, IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly ILogger<SqliteUnitOfWork> _logger;
    private SqliteTransaction? _transaction;
    private bool _disposed;

    // Repository instances (lazy)
    private LocalProfileRepository? _profiles;
    private ConversationRepository? _conversations;
    private MessageRepository? _messages;
    private ProviderRepository? _providers;
    private ToolApprovalRepository? _toolApprovals;
    private AuditLogRepository? _auditLogs;
    private SyncOutboxRepository? _syncOutbox;

    public SqliteUnitOfWork(string connectionString, ILogger<SqliteUnitOfWork> logger)
    {
        _connection = new SqliteConnection(connectionString);
        _logger = logger;
        _connection.Open();
        InitializeSchemaAsync().GetAwaiter().GetResult();
    }

    public ILocalProfileRepository Profiles => _profiles ??= new LocalProfileRepository(_connection, _transaction, _logger);
    public IConversationRepository Conversations => _conversations ??= new ConversationRepository(_connection, _transaction, _logger);
    public IMessageRepository Messages => _messages ??= new MessageRepository(_connection, _transaction, _logger);
    public IProviderRepository Providers => _providers ??= new ProviderRepository(_connection, _transaction, _logger);
    public IToolApprovalRepository ToolApprovals => _toolApprovals ??= new ToolApprovalRepository(_connection, _transaction, _logger);
    public IAuditLogRepository AuditLogs => _auditLogs ??= new AuditLogRepository(_connection, _transaction, _logger);
    public ISyncOutboxRepository SyncOutbox => _syncOutbox ??= new SyncOutboxRepository(_connection, _transaction, _logger);

    private async Task InitializeSchemaAsync()
    {
        const string schema = @"
-- Local Profiles
CREATE TABLE IF NOT EXISTS local_profiles (
    id INTEGER PRIMARY KEY CHECK (id = 1),
    display_name TEXT NOT NULL,
    avatar_path TEXT,
    preferred_language TEXT NOT NULL DEFAULT 'bn',
    theme_mode TEXT NOT NULL DEFAULT 'dark',
    companion_enabled INTEGER NOT NULL DEFAULT 1,
    companion_tone TEXT NOT NULL DEFAULT 'professional',
    memory_enabled INTEGER NOT NULL DEFAULT 0,
    memory_retention_days INTEGER NOT NULL DEFAULT 30,
    created_at TEXT NOT NULL DEFAULT (datetime('now')),
    updated_at TEXT NOT NULL DEFAULT (datetime('now'))
);

-- Conversations
CREATE TABLE IF NOT EXISTS conversations (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    title TEXT NOT NULL,
    provider_id TEXT,
    model_id TEXT,
    system_prompt TEXT,
    temperature REAL NOT NULL DEFAULT 0.7,
    is_pinned INTEGER NOT NULL DEFAULT 0,
    is_archived INTEGER NOT NULL DEFAULT 0,
    message_count INTEGER NOT NULL DEFAULT 0,
    created_at TEXT NOT NULL DEFAULT (datetime('now')),
    updated_at TEXT NOT NULL DEFAULT (datetime('now')),
    last_message_at TEXT
);
CREATE INDEX IF NOT EXISTS idx_conversations_pinned ON conversations(is_pinned DESC, last_message_at DESC);
CREATE INDEX IF NOT EXISTS idx_conversations_archived ON conversations(is_archived, updated_at DESC);

-- Messages
CREATE TABLE IF NOT EXISTS messages (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    conversation_id INTEGER NOT NULL,
    role TEXT NOT NULL,
    content TEXT NOT NULL,
    tool_calls_json TEXT,
    tool_call_id TEXT,
    metadata_json TEXT,
    is_streaming INTEGER NOT NULL DEFAULT 0,
    token_count INTEGER NOT NULL DEFAULT 0,
    created_at TEXT NOT NULL DEFAULT (datetime('now')),
    FOREIGN KEY (conversation_id) REFERENCES conversations(id) ON DELETE CASCADE
);
CREATE INDEX IF NOT EXISTS idx_messages_conversation ON messages(conversation_id, created_at);
CREATE INDEX IF NOT EXISTS idx_messages_streaming ON messages(conversation_id, is_streaming);

-- Providers
CREATE TABLE IF NOT EXISTS providers (
    id TEXT PRIMARY KEY,
    display_name TEXT NOT NULL,
    api_base_url TEXT,
    is_enabled INTEGER NOT NULL DEFAULT 0,
    is_configured INTEGER NOT NULL DEFAULT 0,
    models_json TEXT NOT NULL DEFAULT '[]',
    capabilities_json TEXT NOT NULL DEFAULT '[]',
    sort_order INTEGER NOT NULL DEFAULT 0,
    created_at TEXT NOT NULL DEFAULT (datetime('now')),
    updated_at TEXT NOT NULL DEFAULT (datetime('now'))
);

-- Tool Approvals
CREATE TABLE IF NOT EXISTS tool_approvals (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    tool_name TEXT NOT NULL,
    arguments_json TEXT NOT NULL DEFAULT '{}',
    risk_level TEXT NOT NULL DEFAULT 'medium',
    status TEXT NOT NULL DEFAULT 'pending',
    conversation_id INTEGER,
    message_id INTEGER,
    reason TEXT,
    created_at TEXT NOT NULL DEFAULT (datetime('now')),
    decided_at TEXT
);
CREATE INDEX IF NOT EXISTS idx_tool_approvals_status ON tool_approvals(status);
CREATE INDEX IF NOT EXISTS idx_tool_approvals_conversation ON tool_approvals(conversation_id);

-- Audit Log (append-only)
CREATE TABLE IF NOT EXISTS audit_log (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    event_type TEXT NOT NULL,
    entity_type TEXT,
    entity_id INTEGER,
    details_json TEXT NOT NULL DEFAULT '{}',
    severity TEXT NOT NULL DEFAULT 'info',
    created_at TEXT NOT NULL DEFAULT (datetime('now'))
);
CREATE INDEX IF NOT EXISTS idx_audit_log_type ON audit_log(event_type, created_at);
CREATE INDEX IF NOT EXISTS idx_audit_log_entity ON audit_log(entity_type, entity_id);

-- Sync Outbox
CREATE TABLE IF NOT EXISTS sync_outbox (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    operation_id TEXT NOT NULL UNIQUE,
    operation_type TEXT NOT NULL,
    payload_json TEXT NOT NULL DEFAULT '{}',
    retry_count INTEGER NOT NULL DEFAULT 0,
    max_retries INTEGER NOT NULL DEFAULT 5,
    status TEXT NOT NULL DEFAULT 'pending',
    last_error TEXT,
    created_at TEXT NOT NULL DEFAULT (datetime('now')),
    next_retry_at TEXT,
    completed_at TEXT
);
CREATE INDEX IF NOT EXISTS idx_sync_outbox_status ON sync_outbox(status, next_retry_at);
";

        using var cmd = _connection.CreateCommand();
        cmd.CommandText = schema;
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        // In SQLite, changes are immediate unless in transaction
        return await Task.FromResult(0);
    }

    public async Task BeginTransactionAsync(CancellationToken ct = default)
    {
        if (_transaction != null)
            throw new InvalidOperationException("Transaction already in progress");

        _transaction = _connection.BeginTransaction();
        await Task.CompletedTask;
    }

    public async Task CommitTransactionAsync(CancellationToken ct = default)
    {
        _transaction?.Commit();
        _transaction = null;
        await Task.CompletedTask;
    }

    public async Task RollbackTransactionAsync(CancellationToken ct = default)
    {
        _transaction?.Rollback();
        _transaction = null;
        await Task.CompletedTask;
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _transaction?.Dispose();
            _connection?.Dispose();
            _disposed = true;
        }
    }

    // Base repository class
    private abstract class BaseRepository
    {
        protected readonly SqliteConnection Connection;
        protected readonly SqliteTransaction? Transaction;
        protected readonly ILogger Logger;

        protected BaseRepository(SqliteConnection connection, SqliteTransaction? transaction, ILogger logger)
        {
            Connection = connection;
            Transaction = transaction;
            Logger = logger;
        }

        protected SqliteCommand CreateCommand(string sql)
        {
            var cmd = Connection.CreateCommand();
            cmd.CommandText = sql;
            if (Transaction != null)
                cmd.Transaction = Transaction;
            return cmd;
        }

        protected static T ReadValue<T>(DbDataReader reader, string columnName)
        {
            var ordinal = reader.GetOrdinal(columnName);
            if (reader.IsDBNull(ordinal))
                return default!;
            return reader.GetFieldValue<T>(ordinal);
        }

        protected static DateTime ReadDateTime(DbDataReader reader, string columnName)
        {
            var ordinal = reader.GetOrdinal(columnName);
            if (reader.IsDBNull(ordinal))
                return DateTime.MinValue;
            var value = reader.GetString(ordinal);
            return DateTime.TryParse(value, out var dt) ? dt : DateTime.MinValue;
        }

        protected static DateTime? ReadNullableDateTime(DbDataReader reader, string columnName)
        {
            var ordinal = reader.GetOrdinal(columnName);
            if (reader.IsDBNull(ordinal))
                return null;
            var value = reader.GetString(ordinal);
            return DateTime.TryParse(value, out var dt) ? dt : null;
        }
    }

    private sealed class LocalProfileRepository : BaseRepository, ILocalProfileRepository
    {
        public LocalProfileRepository(SqliteConnection connection, SqliteTransaction? transaction, ILogger logger)
            : base(connection, transaction, logger) { }

        public async Task<LocalProfile?> GetAsync(CancellationToken ct = default)
        {
            using var cmd = CreateCommand("SELECT * FROM local_profiles WHERE id = 1");
            using var reader = await cmd.ExecuteReaderAsync(ct);
            if (await reader.ReadAsync(ct))
            {
                return MapProfile(reader);
            }
            return null;
        }

        public async Task<LocalProfile> UpsertAsync(LocalProfile profile, CancellationToken ct = default)
        {
            profile.UpdatedAt = DateTime.UtcNow;
            const string sql = @"
INSERT INTO local_profiles (id, display_name, avatar_path, preferred_language, theme_mode, companion_enabled, companion_tone, memory_enabled, memory_retention_days, created_at, updated_at)
VALUES (1, @display_name, @avatar_path, @preferred_language, @theme_mode, @companion_enabled, @companion_tone, @memory_enabled, @memory_retention_days, @created_at, @updated_at)
ON CONFLICT(id) DO UPDATE SET
    display_name = @display_name,
    avatar_path = @avatar_path,
    preferred_language = @preferred_language,
    theme_mode = @theme_mode,
    companion_enabled = @companion_enabled,
    companion_tone = @companion_tone,
    memory_enabled = @memory_enabled,
    memory_retention_days = @memory_retention_days,
    updated_at = @updated_at";

            using var cmd = CreateCommand(sql);
            AddProfileParameters(cmd, profile);
            await cmd.ExecuteNonQueryAsync(ct);
            return profile;
        }

        public async Task<bool> ExistsAsync(CancellationToken ct = default)
        {
            using var cmd = CreateCommand("SELECT 1 FROM local_profiles WHERE id = 1");
            using var reader = await cmd.ExecuteReaderAsync(ct);
            return await reader.ReadAsync(ct);
        }

        private static LocalProfile MapProfile(DbDataReader reader)
        {
            return new LocalProfile
            {
                Id = ReadValue<int>(reader, "id"),
                DisplayName = ReadValue<string>(reader, "display_name"),
                AvatarPath = ReadNullableString(reader, "avatar_path"),
                PreferredLanguage = ReadValue<string>(reader, "preferred_language"),
                ThemeMode = ReadValue<string>(reader, "theme_mode"),
                CompanionEnabled = ReadValue<long>(reader, "companion_enabled") == 1,
                CompanionTone = ReadValue<string>(reader, "companion_tone"),
                MemoryEnabled = ReadValue<long>(reader, "memory_enabled") == 1,
                MemoryRetentionDays = ReadValue<int>(reader, "memory_retention_days"),
                CreatedAt = ReadDateTime(reader, "created_at"),
                UpdatedAt = ReadDateTime(reader, "updated_at")
            };
        }

        private static void AddProfileParameters(SqliteCommand cmd, LocalProfile p)
        {
            cmd.Parameters.AddWithValue("@display_name", p.DisplayName);
            cmd.Parameters.AddWithValue("@avatar_path", p.AvatarPath ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@preferred_language", p.PreferredLanguage);
            cmd.Parameters.AddWithValue("@theme_mode", p.ThemeMode);
            cmd.Parameters.AddWithValue("@companion_enabled", p.CompanionEnabled ? 1 : 0);
            cmd.Parameters.AddWithValue("@companion_tone", p.CompanionTone);
            cmd.Parameters.AddWithValue("@memory_enabled", p.MemoryEnabled ? 1 : 0);
            cmd.Parameters.AddWithValue("@memory_retention_days", p.MemoryRetentionDays);
            cmd.Parameters.AddWithValue("@created_at", p.CreatedAt.ToString("O"));
            cmd.Parameters.AddWithValue("@updated_at", p.UpdatedAt.ToString("O"));
        }
    }

    private sealed class ConversationRepository : BaseRepository, IConversationRepository
    {
        public ConversationRepository(SqliteConnection connection, SqliteTransaction? transaction, ILogger logger)
            : base(connection, transaction, logger) { }

        public async Task<Conversation?> GetAsync(long id, CancellationToken ct = default)
        {
            using var cmd = CreateCommand("SELECT * FROM conversations WHERE id = @id");
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = await cmd.ExecuteReaderAsync(ct);
            if (await reader.ReadAsync(ct))
                return MapConversation(reader);
            return null;
        }

        public async Task<IReadOnlyList<Conversation>> GetAllAsync(bool includeArchived = false, int limit = 100, int offset = 0, CancellationToken ct = default)
        {
            var sql = "SELECT * FROM conversations WHERE (@includeArchived = 1 OR is_archived = 0) ORDER BY is_pinned DESC, last_message_at DESC NULLS LAST, updated_at DESC LIMIT @limit OFFSET @offset";
            using var cmd = CreateCommand(sql);
            cmd.Parameters.AddWithValue("@includeArchived", includeArchived ? 1 : 0);
            cmd.Parameters.AddWithValue("@limit", limit);
            cmd.Parameters.AddWithValue("@offset", offset);
            using var reader = await cmd.ExecuteReaderAsync(ct);
            var list = new List<Conversation>();
            while (await reader.ReadAsync(ct))
                list.Add(MapConversation(reader));
            return list;
        }

        public async Task<IReadOnlyList<Conversation>> GetPinnedAsync(CancellationToken ct = default)
        {
            using var cmd = CreateCommand("SELECT * FROM conversations WHERE is_pinned = 1 AND is_archived = 0 ORDER BY updated_at DESC");
            using var reader = await cmd.ExecuteReaderAsync(ct);
            var list = new List<Conversation>();
            while (await reader.ReadAsync(ct))
                list.Add(MapConversation(reader));
            return list;
        }

        public async Task<Conversation> CreateAsync(Conversation conversation, CancellationToken ct = default)
        {
            conversation.CreatedAt = DateTime.UtcNow;
            conversation.UpdatedAt = DateTime.UtcNow;
            const string sql = @"
INSERT INTO conversations (title, provider_id, model_id, system_prompt, temperature, is_pinned, is_archived, message_count, created_at, updated_at, last_message_at)
VALUES (@title, @provider_id, @model_id, @system_prompt, @temperature, @is_pinned, @is_archived, @message_count, @created_at, @updated_at, @last_message_at);
SELECT last_insert_rowid();";

            using var cmd = CreateCommand(sql);
            AddConversationParameters(cmd, conversation);
            var result = await cmd.ExecuteScalarAsync(ct);
            conversation.Id = Convert.ToInt64(result!);
            return conversation;
        }

        public async Task<Conversation> UpdateAsync(Conversation conversation, CancellationToken ct = default)
        {
            conversation.UpdatedAt = DateTime.UtcNow;
            const string sql = @"
UPDATE conversations SET
    title = @title,
    provider_id = @provider_id,
    model_id = @model_id,
    system_prompt = @system_prompt,
    temperature = @temperature,
    is_pinned = @is_pinned,
    is_archived = @is_archived,
    message_count = @message_count,
    updated_at = @updated_at,
    last_message_at = @last_message_at
WHERE id = @id";

            using var cmd = CreateCommand(sql);
            cmd.Parameters.AddWithValue("@id", conversation.Id);
            AddConversationParameters(cmd, conversation);
            await cmd.ExecuteNonQueryAsync(ct);
            return conversation;
        }

        public async Task<bool> DeleteAsync(long id, CancellationToken ct = default)
        {
            using var cmd = CreateCommand("DELETE FROM conversations WHERE id = @id");
            cmd.Parameters.AddWithValue("@id", id);
            var affected = await cmd.ExecuteNonQueryAsync(ct);
            return affected > 0;
        }

        public async Task<int> GetCountAsync(bool includeArchived = false, CancellationToken ct = default)
        {
            using var cmd = CreateCommand("SELECT COUNT(*) FROM conversations WHERE (@includeArchived = 1 OR is_archived = 0)");
            cmd.Parameters.AddWithValue("@includeArchived", includeArchived ? 1 : 0);
            var result = await cmd.ExecuteScalarAsync(ct);
            return Convert.ToInt32(result!);
        }

        private static Conversation MapConversation(DbDataReader reader)
        {
            return new Conversation
            {
                Id = ReadValue<long>(reader, "id"),
                Title = ReadValue<string>(reader, "title"),
                ProviderId = ReadNullableString(reader, "provider_id"),
                ModelId = ReadNullableString(reader, "model_id"),
                SystemPrompt = ReadNullableString(reader, "system_prompt"),
                Temperature = ReadValue<double>(reader, "temperature"),
                IsPinned = ReadValue<long>(reader, "is_pinned") == 1,
                IsArchived = ReadValue<long>(reader, "is_archived") == 1,
                MessageCount = ReadValue<int>(reader, "message_count"),
                CreatedAt = ReadDateTime(reader, "created_at"),
                UpdatedAt = ReadDateTime(reader, "updated_at"),
                LastMessageAt = ReadNullableDateTime(reader, "last_message_at")
            };
        }

        private static void AddConversationParameters(SqliteCommand cmd, Conversation c)
        {
            cmd.Parameters.AddWithValue("@title", c.Title);
            cmd.Parameters.AddWithValue("@provider_id", c.ProviderId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@model_id", c.ModelId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@system_prompt", c.SystemPrompt ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@temperature", c.Temperature);
            cmd.Parameters.AddWithValue("@is_pinned", c.IsPinned ? 1 : 0);
            cmd.Parameters.AddWithValue("@is_archived", c.IsArchived ? 1 : 0);
            cmd.Parameters.AddWithValue("@message_count", c.MessageCount);
            cmd.Parameters.AddWithValue("@created_at", c.CreatedAt.ToString("O"));
            cmd.Parameters.AddWithValue("@updated_at", c.UpdatedAt.ToString("O"));
            cmd.Parameters.AddWithValue("@last_message_at", c.LastMessageAt?.ToString("O") ?? (object)DBNull.Value);
        }
    }

    private sealed class MessageRepository : BaseRepository, IMessageRepository
    {
        public MessageRepository(SqliteConnection connection, SqliteTransaction? transaction, ILogger logger)
            : base(connection, transaction, logger) { }

        public async Task<Message?> GetAsync(long id, CancellationToken ct = default)
        {
            using var cmd = CreateCommand("SELECT * FROM messages WHERE id = @id");
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = await cmd.ExecuteReaderAsync(ct);
            if (await reader.ReadAsync(ct))
                return MapMessage(reader);
            return null;
        }

        public async Task<IReadOnlyList<Message>> GetByConversationAsync(long conversationId, int limit = 100, int offset = 0, CancellationToken ct = default)
        {
            using var cmd = CreateCommand("SELECT * FROM messages WHERE conversation_id = @conversationId ORDER BY created_at LIMIT @limit OFFSET @offset");
            cmd.Parameters.AddWithValue("@conversationId", conversationId);
            cmd.Parameters.AddWithValue("@limit", limit);
            cmd.Parameters.AddWithValue("@offset", offset);
            using var reader = await cmd.ExecuteReaderAsync(ct);
            var list = new List<Message>();
            while (await reader.ReadAsync(ct))
                list.Add(MapMessage(reader));
            return list;
        }

        public async Task<IReadOnlyList<Message>> GetRecentAsync(long conversationId, int count, CancellationToken ct = default)
        {
            using var cmd = CreateCommand("SELECT * FROM messages WHERE conversation_id = @conversationId ORDER BY created_at DESC LIMIT @count");
            cmd.Parameters.AddWithValue("@conversationId", conversationId);
            cmd.Parameters.AddWithValue("@count", count);
            using var reader = await cmd.ExecuteReaderAsync(ct);
            var list = new List<Message>();
            while (await reader.ReadAsync(ct))
                list.Add(MapMessage(reader));
            list.Reverse();
            return list;
        }

        public async Task<Message> CreateAsync(Message message, CancellationToken ct = default)
        {
            message.CreatedAt = DateTime.UtcNow;
            const string sql = @"
INSERT INTO messages (conversation_id, role, content, tool_calls_json, tool_call_id, metadata_json, is_streaming, token_count, created_at)
VALUES (@conversation_id, @role, @content, @tool_calls_json, @tool_call_id, @metadata_json, @is_streaming, @token_count, @created_at);
SELECT last_insert_rowid();";

            using var cmd = CreateCommand(sql);
            AddMessageParameters(cmd, message);
            var result = await cmd.ExecuteScalarAsync(ct);
            message.Id = Convert.ToInt64(result!);

            // Update conversation message count and last_message_at
            await UpdateConversationStatsAsync(message.ConversationId, ct);
            return message;
        }

        public async Task<Message> UpdateAsync(Message message, CancellationToken ct = default)
        {
            const string sql = @"
UPDATE messages SET
    role = @role,
    content = @content,
    tool_calls_json = @tool_calls_json,
    tool_call_id = @tool_call_id,
    metadata_json = @metadata_json,
    is_streaming = @is_streaming,
    token_count = @token_count
WHERE id = @id";

            using var cmd = CreateCommand(sql);
            cmd.Parameters.AddWithValue("@id", message.Id);
            AddMessageParameters(cmd, message);
            await cmd.ExecuteNonQueryAsync(ct);
            return message;
        }

        public async Task<bool> DeleteByConversationAsync(long conversationId, CancellationToken ct = default)
        {
            using var cmd = CreateCommand("DELETE FROM messages WHERE conversation_id = @conversationId");
            cmd.Parameters.AddWithValue("@conversationId", conversationId);
            var affected = await cmd.ExecuteNonQueryAsync(ct);
            return affected > 0;
        }

        public async Task<int> GetCountByConversationAsync(long conversationId, CancellationToken ct = default)
        {
            using var cmd = CreateCommand("SELECT COUNT(*) FROM messages WHERE conversation_id = @conversationId");
            cmd.Parameters.AddWithValue("@conversationId", conversationId);
            var result = await cmd.ExecuteScalarAsync(ct);
            return Convert.ToInt32(result!);
        }

        private async Task UpdateConversationStatsAsync(long conversationId, CancellationToken ct)
        {
            using var cmd = CreateCommand(@"
UPDATE conversations SET
    message_count = (SELECT COUNT(*) FROM messages WHERE conversation_id = @id),
    last_message_at = (SELECT MAX(created_at) FROM messages WHERE conversation_id = @id),
    updated_at = datetime('now')
WHERE id = @id");
            cmd.Parameters.AddWithValue("@id", conversationId);
            await cmd.ExecuteNonQueryAsync(ct);
        }

        private static Message MapMessage(DbDataReader reader)
        {
            return new Message
            {
                Id = ReadValue<long>(reader, "id"),
                ConversationId = ReadValue<long>(reader, "conversation_id"),
                Role = ReadValue<string>(reader, "role"),
                Content = ReadValue<string>(reader, "content"),
                ToolCallsJson = ReadNullableString(reader, "tool_calls_json"),
                ToolCallId = ReadNullableString(reader, "tool_call_id"),
                MetadataJson = ReadNullableString(reader, "metadata_json"),
                IsStreaming = ReadValue<long>(reader, "is_streaming") == 1,
                TokenCount = ReadValue<int>(reader, "token_count"),
                CreatedAt = ReadDateTime(reader, "created_at")
            };
        }

        private static void AddMessageParameters(SqliteCommand cmd, Message m)
        {
            cmd.Parameters.AddWithValue("@conversation_id", m.ConversationId);
            cmd.Parameters.AddWithValue("@role", m.Role);
            cmd.Parameters.AddWithValue("@content", m.Content);
            cmd.Parameters.AddWithValue("@tool_calls_json", m.ToolCallsJson ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@tool_call_id", m.ToolCallId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@metadata_json", m.MetadataJson ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@is_streaming", m.IsStreaming ? 1 : 0);
            cmd.Parameters.AddWithValue("@token_count", m.TokenCount);
            cmd.Parameters.AddWithValue("@created_at", m.CreatedAt.ToString("O"));
        }
    }

    private sealed class ProviderRepository : BaseRepository, IProviderRepository
    {
        public ProviderRepository(SqliteConnection connection, SqliteTransaction? transaction, ILogger logger)
            : base(connection, transaction, logger) { }

        public async Task<Provider?> GetAsync(string id, CancellationToken ct = default)
        {
            using var cmd = CreateCommand("SELECT * FROM providers WHERE id = @id");
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = await cmd.ExecuteReaderAsync(ct);
            if (await reader.ReadAsync(ct))
                return MapProvider(reader);
            return null;
        }

        public async Task<IReadOnlyList<Provider>> GetAllAsync(bool onlyEnabled = false, CancellationToken ct = default)
        {
            var sql = "SELECT * FROM providers WHERE (@onlyEnabled = 0 OR is_enabled = 1) ORDER BY sort_order, display_name";
            using var cmd = CreateCommand(sql);
            cmd.Parameters.AddWithValue("@onlyEnabled", onlyEnabled ? 1 : 0);
            using var reader = await cmd.ExecuteReaderAsync(ct);
            var list = new List<Provider>();
            while (await reader.ReadAsync(ct))
                list.Add(MapProvider(reader));
            return list;
        }

        public async Task<Provider> UpsertAsync(Provider provider, CancellationToken ct = default)
        {
            provider.UpdatedAt = DateTime.UtcNow;
            const string sql = @"
INSERT INTO providers (id, display_name, api_base_url, is_enabled, is_configured, models_json, capabilities_json, sort_order, created_at, updated_at)
VALUES (@id, @display_name, @api_base_url, @is_enabled, @is_configured, @models_json, @capabilities_json, @sort_order, @created_at, @updated_at)
ON CONFLICT(id) DO UPDATE SET
    display_name = @display_name,
    api_base_url = @api_base_url,
    is_enabled = @is_enabled,
    is_configured = @is_configured,
    models_json = @models_json,
    capabilities_json = @capabilities_json,
    sort_order = @sort_order,
    updated_at = @updated_at";

            using var cmd = CreateCommand(sql);
            AddProviderParameters(cmd, provider);
            await cmd.ExecuteNonQueryAsync(ct);
            return provider;
        }

        public async Task<bool> DeleteAsync(string id, CancellationToken ct = default)
        {
            using var cmd = CreateCommand("DELETE FROM providers WHERE id = @id");
            cmd.Parameters.AddWithValue("@id", id);
            var affected = await cmd.ExecuteNonQueryAsync(ct);
            return affected > 0;
        }

        private static Provider MapProvider(DbDataReader reader)
        {
            return new Provider
            {
                Id = ReadValue<string>(reader, "id"),
                DisplayName = ReadValue<string>(reader, "display_name"),
                ApiBaseUrl = ReadNullableString(reader, "api_base_url"),
                IsEnabled = ReadValue<long>(reader, "is_enabled") == 1,
                IsConfigured = ReadValue<long>(reader, "is_configured") == 1,
                ModelsJson = ReadValue<string>(reader, "models_json"),
                CapabilitiesJson = ReadValue<string>(reader, "capabilities_json"),
                SortOrder = ReadValue<int>(reader, "sort_order"),
                CreatedAt = ReadDateTime(reader, "created_at"),
                UpdatedAt = ReadDateTime(reader, "updated_at")
            };
        }

        private static void AddProviderParameters(SqliteCommand cmd, Provider p)
        {
            cmd.Parameters.AddWithValue("@id", p.Id);
            cmd.Parameters.AddWithValue("@display_name", p.DisplayName);
            cmd.Parameters.AddWithValue("@api_base_url", p.ApiBaseUrl ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@is_enabled", p.IsEnabled ? 1 : 0);
            cmd.Parameters.AddWithValue("@is_configured", p.IsConfigured ? 1 : 0);
            cmd.Parameters.AddWithValue("@models_json", p.ModelsJson);
            cmd.Parameters.AddWithValue("@capabilities_json", p.CapabilitiesJson);
            cmd.Parameters.AddWithValue("@sort_order", p.SortOrder);
            cmd.Parameters.AddWithValue("@created_at", p.CreatedAt.ToString("O"));
            cmd.Parameters.AddWithValue("@updated_at", p.UpdatedAt.ToString("O"));
        }
    }

    private sealed class ToolApprovalRepository : BaseRepository, IToolApprovalRepository
    {
        public ToolApprovalRepository(SqliteConnection connection, SqliteTransaction? transaction, ILogger logger)
            : base(connection, transaction, logger) { }

        public async Task<ToolApproval?> GetAsync(long id, CancellationToken ct = default)
        {
            using var cmd = CreateCommand("SELECT * FROM tool_approvals WHERE id = @id");
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = await cmd.ExecuteReaderAsync(ct);
            if (await reader.ReadAsync(ct))
                return MapApproval(reader);
            return null;
        }

        public async Task<IReadOnlyList<ToolApproval>> GetPendingAsync(CancellationToken ct = default)
        {
            using var cmd = CreateCommand("SELECT * FROM tool_approvals WHERE status = 'pending' ORDER BY created_at");
            using var reader = await cmd.ExecuteReaderAsync(ct);
            var list = new List<ToolApproval>();
            while (await reader.ReadAsync(ct))
                list.Add(MapApproval(reader));
            return list;
        }

        public async Task<IReadOnlyList<ToolApproval>> GetByConversationAsync(long conversationId, CancellationToken ct = default)
        {
            using var cmd = CreateCommand("SELECT * FROM tool_approvals WHERE conversation_id = @conversationId ORDER BY created_at");
            cmd.Parameters.AddWithValue("@conversationId", conversationId);
            using var reader = await cmd.ExecuteReaderAsync(ct);
            var list = new List<ToolApproval>();
            while (await reader.ReadAsync(ct))
                list.Add(MapApproval(reader));
            return list;
        }

        public async Task<ToolApproval> CreateAsync(ToolApproval approval, CancellationToken ct = default)
        {
            approval.CreatedAt = DateTime.UtcNow;
            const string sql = @"
INSERT INTO tool_approvals (tool_name, arguments_json, risk_level, status, conversation_id, message_id, reason, created_at, decided_at)
VALUES (@tool_name, @arguments_json, @risk_level, @status, @conversation_id, @message_id, @reason, @created_at, @decided_at);
SELECT last_insert_rowid();";

            using var cmd = CreateCommand(sql);
            AddApprovalParameters(cmd, approval);
            var result = await cmd.ExecuteScalarAsync(ct);
            approval.Id = Convert.ToInt64(result!);
            return approval;
        }

        public async Task<ToolApproval> UpdateAsync(ToolApproval approval, CancellationToken ct = default)
        {
            if (approval.DecidedAt == null && (approval.Status == "approved" || approval.Status == "denied" || approval.Status == "approved_session"))
                approval.DecidedAt = DateTime.UtcNow;

            const string sql = @"
UPDATE tool_approvals SET
    status = @status,
    reason = @reason,
    decided_at = @decided_at
WHERE id = @id";

            using var cmd = CreateCommand(sql);
            cmd.Parameters.AddWithValue("@id", approval.Id);
            cmd.Parameters.AddWithValue("@status", approval.Status);
            cmd.Parameters.AddWithValue("@reason", approval.Reason ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@decided_at", approval.DecidedAt?.ToString("O") ?? (object)DBNull.Value);
            await cmd.ExecuteNonQueryAsync(ct);
            return approval;
        }

        private static ToolApproval MapApproval(DbDataReader reader)
        {
            return new ToolApproval
            {
                Id = ReadValue<long>(reader, "id"),
                ToolName = ReadValue<string>(reader, "tool_name"),
                ArgumentsJson = ReadValue<string>(reader, "arguments_json"),
                RiskLevel = ReadValue<string>(reader, "risk_level"),
                Status = ReadValue<string>(reader, "status"),
                ConversationId = ReadNullableLong(reader, "conversation_id"),
                MessageId = ReadNullableLong(reader, "message_id"),
                Reason = ReadNullableString(reader, "reason"),
                CreatedAt = ReadDateTime(reader, "created_at"),
                DecidedAt = ReadNullableDateTime(reader, "decided_at")
            };
        }

        private static void AddApprovalParameters(SqliteCommand cmd, ToolApproval a)
        {
            cmd.Parameters.AddWithValue("@tool_name", a.ToolName);
            cmd.Parameters.AddWithValue("@arguments_json", a.ArgumentsJson);
            cmd.Parameters.AddWithValue("@risk_level", a.RiskLevel);
            cmd.Parameters.AddWithValue("@status", a.Status);
            cmd.Parameters.AddWithValue("@conversation_id", a.ConversationId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@message_id", a.MessageId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@reason", a.Reason ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@created_at", a.CreatedAt.ToString("O"));
            cmd.Parameters.AddWithValue("@decided_at", a.DecidedAt?.ToString("O") ?? (object)DBNull.Value);
        }
    }

    private sealed class AuditLogRepository : BaseRepository, IAuditLogRepository
    {
        public AuditLogRepository(SqliteConnection connection, SqliteTransaction? transaction, ILogger logger)
            : base(connection, transaction, logger) { }

        public async Task<AuditLog> AppendAsync(AuditLog entry, CancellationToken ct = default)
        {
            entry.CreatedAt = DateTime.UtcNow;
            const string sql = @"
INSERT INTO audit_log (event_type, entity_type, entity_id, details_json, severity, created_at)
VALUES (@event_type, @entity_type, @entity_id, @details_json, @severity, @created_at);
SELECT last_insert_rowid();";

            using var cmd = CreateCommand(sql);
            cmd.Parameters.AddWithValue("@event_type", entry.EventType);
            cmd.Parameters.AddWithValue("@entity_type", entry.EntityType ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@entity_id", entry.EntityId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@details_json", entry.DetailsJson);
            cmd.Parameters.AddWithValue("@severity", entry.Severity);
            cmd.Parameters.AddWithValue("@created_at", entry.CreatedAt.ToString("O"));
            var result = await cmd.ExecuteScalarAsync(ct);
            entry.Id = Convert.ToInt64(result!);
            return entry;
        }

        public async Task<IReadOnlyList<AuditLog>> GetAsync(DateTime? from = null, DateTime? to = null, int limit = 100, int offset = 0, CancellationToken ct = default)
        {
            var sql = "SELECT * FROM audit_log WHERE 1=1";
            if (from.HasValue) sql += " AND created_at >= @from";
            if (to.HasValue) sql += " AND created_at <= @to";
            sql += " ORDER BY created_at DESC LIMIT @limit OFFSET @offset";

            using var cmd = CreateCommand(sql);
            if (from.HasValue) cmd.Parameters.AddWithValue("@from", from.Value.ToString("O"));
            if (to.HasValue) cmd.Parameters.AddWithValue("@to", to.Value.ToString("O"));
            cmd.Parameters.AddWithValue("@limit", limit);
            cmd.Parameters.AddWithValue("@offset", offset);

            using var reader = await cmd.ExecuteReaderAsync(ct);
            var list = new List<AuditLog>();
            while (await reader.ReadAsync(ct))
                list.Add(MapAuditLog(reader));
            return list;
        }

        public async Task<int> GetCountAsync(DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
        {
            var sql = "SELECT COUNT(*) FROM audit_log WHERE 1=1";
            if (from.HasValue) sql += " AND created_at >= @from";
            if (to.HasValue) sql += " AND created_at <= @to";

            using var cmd = CreateCommand(sql);
            if (from.HasValue) cmd.Parameters.AddWithValue("@from", from.Value.ToString("O"));
            if (to.HasValue) cmd.Parameters.AddWithValue("@to", to.Value.ToString("O"));

            var result = await cmd.ExecuteScalarAsync(ct);
            return Convert.ToInt32(result!);
        }

        private static AuditLog MapAuditLog(DbDataReader reader)
        {
            return new AuditLog
            {
                Id = ReadValue<long>(reader, "id"),
                EventType = ReadValue<string>(reader, "event_type"),
                EntityType = ReadNullableString(reader, "entity_type"),
                EntityId = ReadNullableLong(reader, "entity_id"),
                DetailsJson = ReadValue<string>(reader, "details_json"),
                Severity = ReadValue<string>(reader, "severity"),
                CreatedAt = ReadDateTime(reader, "created_at")
            };
        }
    }

    private sealed class SyncOutboxRepository : BaseRepository, ISyncOutboxRepository
    {
        public SyncOutboxRepository(SqliteConnection connection, SqliteTransaction? transaction, ILogger logger)
            : base(connection, transaction, logger) { }

        public async Task<SyncOutbox> EnqueueAsync(SyncOutbox item, CancellationToken ct = default)
        {
            item.CreatedAt = DateTime.UtcNow;
            item.NextRetryAt = DateTime.UtcNow;
            const string sql = @"
INSERT INTO sync_outbox (operation_id, operation_type, payload_json, retry_count, max_retries, status, last_error, created_at, next_retry_at)
VALUES (@operation_id, @operation_type, @payload_json, @retry_count, @max_retries, @status, @last_error, @created_at, @next_retry_at);
SELECT last_insert_rowid();";

            using var cmd = CreateCommand(sql);
            AddOutboxParameters(cmd, item);
            var result = await cmd.ExecuteScalarAsync(ct);
            item.Id = Convert.ToInt64(result!);
            return item;
        }

        public async Task<IReadOnlyList<SyncOutbox>> GetPendingAsync(int limit = 50, CancellationToken ct = default)
        {
            using var cmd = CreateCommand(@"
SELECT * FROM sync_outbox
WHERE status IN ('pending', 'failed') AND (next_retry_at IS NULL OR next_retry_at <= datetime('now'))
ORDER BY created_at LIMIT @limit");
            cmd.Parameters.AddWithValue("@limit", limit);
            using var reader = await cmd.ExecuteReaderAsync(ct);
            var list = new List<SyncOutbox>();
            while (await reader.ReadAsync(ct))
                list.Add(MapOutbox(reader));
            return list;
        }

        public async Task<SyncOutbox> UpdateAsync(SyncOutbox item, CancellationToken ct = default)
        {
            const string sql = @"
UPDATE sync_outbox SET
    retry_count = @retry_count,
    max_retries = @max_retries,
    status = @status,
    last_error = @last_error,
    next_retry_at = @next_retry_at,
    completed_at = @completed_at
WHERE id = @id";

            using var cmd = CreateCommand(sql);
            cmd.Parameters.AddWithValue("@id", item.Id);
            cmd.Parameters.AddWithValue("@retry_count", item.RetryCount);
            cmd.Parameters.AddWithValue("@max_retries", item.MaxRetries);
            cmd.Parameters.AddWithValue("@status", item.Status);
            cmd.Parameters.AddWithValue("@last_error", item.LastError ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@next_retry_at", item.NextRetryAt?.ToString("O") ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@completed_at", item.CompletedAt?.ToString("O") ?? (object)DBNull.Value);
            await cmd.ExecuteNonQueryAsync(ct);
            return item;
        }

        public async Task<int> GetPendingCountAsync(CancellationToken ct = default)
        {
            using var cmd = CreateCommand(@"
SELECT COUNT(*) FROM sync_outbox
WHERE status IN ('pending', 'failed') AND (next_retry_at IS NULL OR next_retry_at <= datetime('now'))");
            var result = await cmd.ExecuteScalarAsync(ct);
            return Convert.ToInt32(result!);
        }

        private static SyncOutbox MapOutbox(DbDataReader reader)
        {
            return new SyncOutbox
            {
                Id = ReadValue<long>(reader, "id"),
                OperationId = ReadValue<string>(reader, "operation_id"),
                OperationType = ReadValue<string>(reader, "operation_type"),
                PayloadJson = ReadValue<string>(reader, "payload_json"),
                RetryCount = ReadValue<int>(reader, "retry_count"),
                MaxRetries = ReadValue<int>(reader, "max_retries"),
                Status = ReadValue<string>(reader, "status"),
                LastError = ReadNullableString(reader, "last_error"),
                CreatedAt = ReadDateTime(reader, "created_at"),
                NextRetryAt = ReadNullableDateTime(reader, "next_retry_at"),
                CompletedAt = ReadNullableDateTime(reader, "completed_at")
            };
        }

        private static void AddOutboxParameters(SqliteCommand cmd, SyncOutbox o)
        {
            cmd.Parameters.AddWithValue("@operation_id", o.OperationId);
            cmd.Parameters.AddWithValue("@operation_type", o.OperationType);
            cmd.Parameters.AddWithValue("@payload_json", o.PayloadJson);
            cmd.Parameters.AddWithValue("@retry_count", o.RetryCount);
            cmd.Parameters.AddWithValue("@max_retries", o.MaxRetries);
            cmd.Parameters.AddWithValue("@status", o.Status);
            cmd.Parameters.AddWithValue("@last_error", o.LastError ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@created_at", o.CreatedAt.ToString("O"));
            cmd.Parameters.AddWithValue("@next_retry_at", o.NextRetryAt?.ToString("O") ?? (object)DBNull.Value);
        }
    }

    // Helper methods
    private static string? ReadNullableString(DbDataReader reader, string columnName)
    {
        var ordinal = reader.GetOrdinal(columnName);
        if (reader.IsDBNull(ordinal))
            return null;
        return reader.GetString(ordinal);
    }

    private static long? ReadNullableLong(DbDataReader reader, string columnName)
    {
        var ordinal = reader.GetOrdinal(columnName);
        if (reader.IsDBNull(ordinal))
            return null;
        return reader.GetInt64(ordinal);
    }
}