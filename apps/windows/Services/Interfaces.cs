using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MrAgenticAi.Windows.Models;

namespace MrAgenticAi.Windows.Services;

/// <summary>
/// Secure storage for API keys and secrets
/// </summary>
public interface ISecureStorage
{
    Task<string?> GetAsync(string key, CancellationToken ct = default);
    Task SetAsync(string key, string value, CancellationToken ct = default);
    Task DeleteAsync(string key, CancellationToken ct = default);
    Task<bool> ExistsAsync(string key, CancellationToken ct = default);
    Task<IReadOnlyList<string>> GetAllKeysAsync(CancellationToken ct = default);
}

/// <summary>
/// Network service for API calls
/// </summary>
public interface INetworkService
{
    Task<T?> GetAsync<T>(string url, CancellationToken ct = default) where T : class;
    Task<T?> PostAsync<T, TRequest>(string url, TRequest request, CancellationToken ct = default)
        where T : class
        where TRequest : class;
    Task<System.Net.Http.HttpResponseMessage> PostStreamAsync(string url, object request, CancellationToken ct = default);
    Task<T?> PutAsync<T, TRequest>(string url, TRequest request, CancellationToken ct = default)
        where T : class
        where TRequest : class;
    Task<bool> DeleteAsync(string url, CancellationToken ct = default);
    void SetAuthToken(string token);
    void ClearAuthToken();
}

/// <summary>
/// Database service for initialization and migrations
/// </summary>
public interface IDatabaseService
{
    Task InitializeAsync(CancellationToken ct = default);
    Task<bool> CheckHealthAsync(CancellationToken ct = default);
    Task BackupAsync(string destinationPath, CancellationToken ct = default);
    Task RestoreAsync(string sourcePath, CancellationToken ct = default);
    string GetDatabasePath();
}

/// <summary>
/// Settings service for app preferences
/// </summary>
public interface ISettingsService
{
    Task<T?> GetAsync<T>(string key, T? defaultValue = default, CancellationToken ct = default);
    Task SetAsync<T>(string key, T value, CancellationToken ct = default);
    Task<bool> ExistsAsync(string key, CancellationToken ct = default);
    Task DeleteAsync(string key, CancellationToken ct = default);
}

/// <summary>
/// Background sync service
/// </summary>
public interface ISyncService
{
    Task StartAsync(CancellationToken ct = default);
    Task StopAsync(CancellationToken ct = default);
    Task SyncNowAsync(CancellationToken ct = default);
    event EventHandler<SyncProgressEventArgs>? ProgressChanged;
    event EventHandler<SyncCompletedEventArgs>? SyncCompleted;
}

public sealed class SyncProgressEventArgs : EventArgs
{
    public int Total { get; set; }
    public int Completed { get; set; }
    public int Failed { get; set; }
    public string? CurrentOperation { get; set; }
}

public sealed class SyncCompletedEventArgs : EventArgs
{
    public bool Success { get; set; }
    public int TotalProcessed { get; set; }
    public int TotalFailed { get; set; }
    public string? ErrorMessage { get; set; }
}

/// <summary>
/// Notification service for toasts, system notifications
/// </summary>
public interface INotificationService
{
    Task ShowAsync(string title, string message, NotificationType type = NotificationType.Info, TimeSpan? duration = null);
    Task ShowActionAsync(string title, string message, string actionText, Action action, NotificationType type = NotificationType.Info);
}

public enum NotificationType
{
    Info,
    Success,
    Warning,
    Error
}

/// <summary>
/// File system service for exports, imports
/// </summary>
public interface IFileSystemService
{
    Task<string?> PickSaveFileAsync(string suggestedFileName, string filter = "All files (*.*)|*.*");
    Task<string?> PickOpenFileAsync(string filter = "All files (*.*)|*.*");
    Task<byte[]> ReadFileAsync(string path, CancellationToken ct = default);
    Task WriteFileAsync(string path, byte[] data, CancellationToken ct = default);
    Task<string> GetAppDataPathAsync();
}

/// <summary>
/// Platform-specific services
/// </summary>
public interface IPlatformService
{
    string PlatformName { get; }
    Task<bool> RequestPermissionAsync(string permission);
    Task<bool> CheckPermissionAsync(string permission);
    Task OpenUrlAsync(string url);
    void MinimizeToTray();
    void ShowWindow();
    void HideWindow();
}