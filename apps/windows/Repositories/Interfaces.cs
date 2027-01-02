using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MrAgenticAi.Windows.Models;

namespace MrAgenticAi.Windows.Repositories;

/// <summary>
/// Local profile repository
/// </summary>
public interface ILocalProfileRepository
{
    Task<LocalProfile?> GetAsync(CancellationToken ct = default);
    Task<LocalProfile> UpsertAsync(LocalProfile profile, CancellationToken ct = default);
    Task<bool> ExistsAsync(CancellationToken ct = default);
}

/// <summary>
/// Conversation repository
/// </summary>
public interface IConversationRepository
{
    Task<Conversation?> GetAsync(long id, CancellationToken ct = default);
    Task<IReadOnlyList<Conversation>> GetAllAsync(bool includeArchived = false, int limit = 100, int offset = 0, CancellationToken ct = default);
    Task<IReadOnlyList<Conversation>> GetPinnedAsync(CancellationToken ct = default);
    Task<Conversation> CreateAsync(Conversation conversation, CancellationToken ct = default);
    Task<Conversation> UpdateAsync(Conversation conversation, CancellationToken ct = default);
    Task<bool> DeleteAsync(long id, CancellationToken ct = default);
    Task<int> GetCountAsync(bool includeArchived = false, CancellationToken ct = default);
}

/// <summary>
/// Message repository
/// </summary>
public interface IMessageRepository
{
    Task<Message?> GetAsync(long id, CancellationToken ct = default);
    Task<IReadOnlyList<Message>> GetByConversationAsync(long conversationId, int limit = 100, int offset = 0, CancellationToken ct = default);
    Task<IReadOnlyList<Message>> GetRecentAsync(long conversationId, int count, CancellationToken ct = default);
    Task<Message> CreateAsync(Message message, CancellationToken ct = default);
    Task<Message> UpdateAsync(Message message, CancellationToken ct = default);
    Task<bool> DeleteByConversationAsync(long conversationId, CancellationToken ct = default);
    Task<int> GetCountByConversationAsync(long conversationId, CancellationToken ct = default);
}

/// <summary>
/// Provider repository
/// </summary>
public interface IProviderRepository
{
    Task<Provider?> GetAsync(string id, CancellationToken ct = default);
    Task<IReadOnlyList<Provider>> GetAllAsync(bool onlyEnabled = false, CancellationToken ct = default);
    Task<Provider> UpsertAsync(Provider provider, CancellationToken ct = default);
    Task<bool> DeleteAsync(string id, CancellationToken ct = default);
}

/// <summary>
/// Tool approval repository
/// </summary>
public interface IToolApprovalRepository
{
    Task<ToolApproval?> GetAsync(long id, CancellationToken ct = default);
    Task<IReadOnlyList<ToolApproval>> GetPendingAsync(CancellationToken ct = default);
    Task<IReadOnlyList<ToolApproval>> GetByConversationAsync(long conversationId, CancellationToken ct = default);
    Task<ToolApproval> CreateAsync(ToolApproval approval, CancellationToken ct = default);
    Task<ToolApproval> UpdateAsync(ToolApproval approval, CancellationToken ct = default);
}

/// <summary>
/// Audit log repository (append-only)
/// </summary>
public interface IAuditLogRepository
{
    Task<AuditLog> AppendAsync(AuditLog entry, CancellationToken ct = default);
    Task<IReadOnlyList<AuditLog>> GetAsync(DateTime? from = null, DateTime? to = null, int limit = 100, int offset = 0, CancellationToken ct = default);
    Task<int> GetCountAsync(DateTime? from = null, DateTime? to = null, CancellationToken ct = default);
}

/// <summary>
/// Sync outbox repository
/// </summary>
public interface ISyncOutboxRepository
{
    Task<SyncOutbox> EnqueueAsync(SyncOutbox item, CancellationToken ct = default);
    Task<IReadOnlyList<SyncOutbox>> GetPendingAsync(int limit = 50, CancellationToken ct = default);
    Task<SyncOutbox> UpdateAsync(SyncOutbox item, CancellationToken ct = default);
    Task<int> GetPendingCountAsync(CancellationToken ct = default);
}

/// <summary>
/// Unit of work for transactional operations
/// </summary>
public interface IUnitOfWork : IDisposable
{
    ILocalProfileRepository Profiles { get; }
    IConversationRepository Conversations { get; }
    IMessageRepository Messages { get; }
    IProviderRepository Providers { get; }
    IToolApprovalRepository ToolApprovals { get; }
    IAuditLogRepository AuditLogs { get; }
    ISyncOutboxRepository SyncOutbox { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task BeginTransactionAsync(CancellationToken ct = default);
    Task CommitTransactionAsync(CancellationToken ct = default);
    Task RollbackTransactionAsync(CancellationToken ct = default);
}