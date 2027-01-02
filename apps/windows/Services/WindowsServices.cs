using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using Microsoft.Win32;
using MrAgenticAi.Windows.Models;
using MrAgenticAi.Windows.Repositories;

namespace MrAgenticAi.Windows.Services;

/// <summary>
/// Windows DPAPI-based secure storage
/// </summary>
public sealed class WindowsSecureStorage : ISecureStorage
{
    private const string KeyPrefix = "MR.AgenticAI.";
    private readonly ILogger<WindowsSecureStorage> _logger;

    public WindowsSecureStorage(ILogger<WindowsSecureStorage> logger)
    {
        _logger = logger;
    }

    public Task<string?> GetAsync(string key, CancellationToken ct = default)
    {
        try
        {
            var fullKey = KeyPrefix + key;
            using var regKey = Registry.CurrentUser.CreateSubKey(@"Software\MR.AgenticAI\Secrets");
            var encryptedData = regKey?.GetValue(fullKey) as byte[];
            if (encryptedData == null || encryptedData.Length == 0)
                return Task.FromResult<string?>(null);

            var decrypted = ProtectedData.Unprotect(encryptedData, null, DataProtectionScope.CurrentUser);
            return Task.FromResult<string?>(Encoding.UTF8.GetString(decrypted));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get secure value for key {Key}", key);
            return Task.FromResult<string?>(null);
        }
    }

    public Task SetAsync(string key, string value, CancellationToken ct = default)
    {
        try
        {
            var fullKey = KeyPrefix + key;
            var data = Encoding.UTF8.GetBytes(value);
            var encrypted = ProtectedData.Protect(data, null, DataProtectionScope.CurrentUser);

            using var regKey = Registry.CurrentUser.CreateSubKey(@"Software\MR.AgenticAI\Secrets", true);
            regKey?.SetValue(fullKey, encrypted, RegistryValueKind.Binary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to set secure value for key {Key}", key);
            throw;
        }
        return Task.CompletedTask;
    }

    public Task DeleteAsync(string key, CancellationToken ct = default)
    {
        try
        {
            var fullKey = KeyPrefix + key;
            using var regKey = Registry.CurrentUser.CreateSubKey(@"Software\MR.AgenticAI\Secrets", true);
            regKey?.DeleteValue(fullKey, false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete secure value for key {Key}", key);
        }
        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync(string key, CancellationToken ct = default)
    {
        try
        {
            var fullKey = KeyPrefix + key;
            using var regKey = Registry.CurrentUser.OpenSubKey(@"Software\MR.AgenticAI\Secrets");
            return Task.FromResult(regKey?.GetValue(fullKey) != null);
        }
        catch
        {
            return Task.FromResult(false);
        }
    }

    public Task<IReadOnlyList<string>> GetAllKeysAsync(CancellationToken ct = default)
    {
        try
        {
            using var regKey = Registry.CurrentUser.OpenSubKey(@"Software\MR.AgenticAI\Secrets");
            if (regKey == null)
                return Task.FromResult<IReadOnlyList<string>>(Array.Empty<string>());

            var keys = regKey.GetValueNames()
                .Where(n => n.StartsWith(KeyPrefix))
                .Select(n => n[KeyPrefix.Length..])
                .ToList();
            return Task.FromResult<IReadOnlyList<string>>(keys);
        }
        catch
        {
            return Task.FromResult<IReadOnlyList<string>>(Array.Empty<string>());
        }
    }
}

/// <summary>
/// Windows network service with HttpClient
/// </summary>
public sealed class WindowsNetworkService : INetworkService, IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<WindowsNetworkService> _logger;
    private string? _authToken;
    private readonly JsonSerializerOptions _jsonOptions;

    public WindowsNetworkService(ILogger<WindowsNetworkService> logger)
    {
        _logger = logger;
        _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(120) };
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };
    }

    public void SetAuthToken(string token)
    {
        _authToken = token;
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    public void ClearAuthToken()
    {
        _authToken = null;
        _httpClient.DefaultRequestHeaders.Authorization = null;
    }

    public async Task<T?> GetAsync<T>(string url, CancellationToken ct = default) where T : class
    {
        try
        {
            var response = await _httpClient.GetAsync(url, ct);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<T>(_jsonOptions, ct);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "GET request failed for {Url}", url);
            throw;
        }
    }

    public async Task<T?> PostAsync<T, TRequest>(string url, TRequest request, CancellationToken ct = default)
        where T : class
        where TRequest : class
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(url, request, _jsonOptions, ct);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<T>(_jsonOptions, ct);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "POST request failed for {Url}", url);
            throw;
        }
    }

    public async Task<HttpResponseMessage> PostStreamAsync(string url, object request, CancellationToken ct = default)
    {
        try
        {
            var content = JsonContent.Create(request, options: _jsonOptions);
            var requestMsg = new HttpRequestMessage(HttpMethod.Post, url) { Content = content };
            requestMsg.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/event-stream"));
            return await _httpClient.SendAsync(requestMsg, HttpCompletionOption.ResponseHeadersRead, ct);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Stream POST request failed for {Url}", url);
            throw;
        }
    }

    public async Task<T?> PutAsync<T, TRequest>(string url, TRequest request, CancellationToken ct = default)
        where T : class
        where TRequest : class
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync(url, request, _jsonOptions, ct);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<T>(_jsonOptions, ct);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "PUT request failed for {Url}", url);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(string url, CancellationToken ct = default)
    {
        try
        {
            var response = await _httpClient.DeleteAsync(url, ct);
            response.EnsureSuccessStatusCode();
            return true;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "DELETE request failed for {Url}", url);
            throw;
        }
    }

    public void Dispose()
    {
        _httpClient?.Dispose();
    }
}

/// <summary>
/// SQLite database service
/// </summary>
public sealed class WindowsDatabaseService : IDatabaseService
{
    private readonly string _databasePath;
    private readonly ILogger<WindowsDatabaseService> _logger;

    public WindowsDatabaseService(ILogger<WindowsDatabaseService> logger)
    {
        _logger = logger;
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var appFolder = Path.Combine(appData, "MR.AgenticAI");
        Directory.CreateDirectory(appFolder);
        _databasePath = Path.Combine(appFolder, "mr-agentic-ai.db");
    }

    public Task InitializeAsync(CancellationToken ct = default)
    {
        // Schema is initialized by SqliteUnitOfWork constructor
        _logger.LogInformation("Database initialized at {Path}", _databasePath);
        return Task.CompletedTask;
    }

    public async Task<bool> CheckHealthAsync(CancellationToken ct = default)
    {
        try
        {
            using var connection = new SqliteConnection($"Data Source={_databasePath};Mode=ReadOnly");
            await connection.OpenAsync(ct);
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "PRAGMA integrity_check";
            var result = await cmd.ExecuteScalarAsync(ct);
            return result?.ToString() == "ok";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database health check failed");
            return false;
        }
    }

    public async Task BackupAsync(string destinationPath, CancellationToken ct = default)
    {
        try
        {
            // Simple file copy for SQLite backup (works if no active transactions)
            var dir = Path.GetDirectoryName(destinationPath);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);

            File.Copy(_databasePath, destinationPath, true);
            _logger.LogInformation("Database backed up to {Path}", destinationPath);
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database backup failed");
            throw;
        }
    }

    public async Task RestoreAsync(string sourcePath, CancellationToken ct = default)
    {
        try
        {
            File.Copy(sourcePath, _databasePath, true);
            _logger.LogInformation("Database restored from {Path}", sourcePath);
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database restore failed");
            throw;
        }
    }

    public string GetDatabasePath() => _databasePath;
}

/// <summary>
/// Windows registry-based settings
/// </summary>
public sealed class WindowsSettingsService : ISettingsService
{
    private readonly ILogger<WindowsSettingsService> _logger;

    public WindowsSettingsService(ILogger<WindowsSettingsService> logger)
    {
        _logger = logger;
    }

    private RegistryKey GetSettingsKey(bool writable = false)
    {
        return Registry.CurrentUser.CreateSubKey(@"Software\MR.AgenticAI\Settings", writable)!;
    }

    public Task<T?> GetAsync<T>(string settingKey, T? defaultValue = default, CancellationToken ct = default)
    {
        try
        {
            using var regKey = GetSettingsKey();
            var value = regKey?.GetValue(settingKey);
            if (value == null)
                return Task.FromResult(defaultValue);

            var json = value.ToString()!;
            return Task.FromResult(JsonSerializer.Deserialize<T>(json));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get setting {Key}", settingKey);
            return Task.FromResult(defaultValue);
        }
    }

    public Task SetAsync<T>(string key, T value, CancellationToken ct = default)
    {
        try
        {
            using var regKey = GetSettingsKey(true);
            var json = JsonSerializer.Serialize(value);
            regKey?.SetValue(key, json);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to set setting {Key}", key);
            throw;
        }
        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync(string key, CancellationToken ct = default)
    {
        try
        {
            using var regKey = GetSettingsKey();
            return Task.FromResult(regKey?.GetValue(key) != null);
        }
        catch
        {
            return Task.FromResult(false);
        }
    }

    public Task DeleteAsync(string key, CancellationToken ct = default)
    {
        try
        {
            using var regKey = GetSettingsKey(true);
            regKey?.DeleteValue(key, false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete setting {Key}", key);
        }
        return Task.CompletedTask;
    }
}

/// <summary>
/// Background sync service
/// </summary>
public sealed class WindowsSyncService : ISyncService, IDisposable
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly INetworkService _networkService;
    private readonly ISecureStorage _secureStorage;
    private readonly ILogger<WindowsSyncService> _logger;
    private readonly Timer _timer;
    private bool _isRunning;
    private readonly SemaphoreSlim _syncLock = new(1, 1);

    public event EventHandler<SyncProgressEventArgs>? ProgressChanged;
    public event EventHandler<SyncCompletedEventArgs>? SyncCompleted;

    public WindowsSyncService(
        IUnitOfWork unitOfWork,
        INetworkService networkService,
        ISecureStorage secureStorage,
        ILogger<WindowsSyncService> logger)
    {
        _unitOfWork = unitOfWork;
        _networkService = networkService;
        _secureStorage = secureStorage;
        _logger = logger;
        _timer = new Timer(OnTimerElapsed, null, Timeout.Infinite, Timeout.Infinite);
    }

    public async Task StartAsync(CancellationToken ct = default)
    {
        if (_isRunning) return;
        _isRunning = true;
        _timer.Change(TimeSpan.FromSeconds(30), TimeSpan.FromMinutes(5));
        _logger.LogInformation("Sync service started");
        await Task.CompletedTask;
    }

    public async Task StopAsync(CancellationToken ct = default)
    {
        _isRunning = false;
        _timer.Change(Timeout.Infinite, Timeout.Infinite);
        _logger.LogInformation("Sync service stopped");
        await Task.CompletedTask;
    }

    public async Task SyncNowAsync(CancellationToken ct = default)
    {
        if (!_syncLock.Wait(0))
        {
            _logger.LogWarning("Sync already in progress, skipping");
            return;
        }

        try
        {
            var pending = await _unitOfWork.SyncOutbox.GetPendingAsync(50, ct);
            if (pending.Count == 0)
            {
                SyncCompleted?.Invoke(this, new SyncCompletedEventArgs { Success = true, TotalProcessed = 0, TotalFailed = 0 });
                return;
            }

            var progress = new SyncProgressEventArgs { Total = pending.Count };
            ProgressChanged?.Invoke(this, progress);

            int completed = 0, failed = 0;

            foreach (var item in pending)
            {
                if (ct.IsCancellationRequested) break;

                progress.CurrentOperation = item.OperationType;
                progress.Completed = completed;
                progress.Failed = failed;
                ProgressChanged?.Invoke(this, progress);

                try
                {
                    await ProcessOutboxItemAsync(item, ct);
                    item.Status = "completed";
                    item.CompletedAt = DateTime.UtcNow;
                    completed++;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to process outbox item {OperationId}", item.OperationId);
                    item.RetryCount++;
                    item.LastError = ex.Message;
                    item.Status = item.RetryCount >= item.MaxRetries ? "dead_letter" : "failed";

                    // Exponential backoff
                    var delay = TimeSpan.FromSeconds(Math.Pow(2, item.RetryCount) * 30);
                    item.NextRetryAt = DateTime.UtcNow.Add(delay);
                    failed++;
                }

                await _unitOfWork.SyncOutbox.UpdateAsync(item, ct);
                await _unitOfWork.SaveChangesAsync(ct);
            }

            SyncCompleted?.Invoke(this, new SyncCompletedEventArgs
            {
                Success = failed == 0,
                TotalProcessed = completed,
                TotalFailed = failed
            });
        }
        finally
        {
            _syncLock.Release();
        }
    }

    private async Task ProcessOutboxItemAsync(SyncOutbox item, CancellationToken ct)
    {
        switch (item.OperationType)
        {
            case "send_message":
                // Would call network service to send message
                // await _networkService.PostAsync<ChatResponse, ChatRequest>(...);
                break;
            case "approve_tool":
                // Would call network service to approve tool
                break;
            case "update_profile":
                // Would sync profile to backend
                break;
            default:
                _logger.LogWarning("Unknown outbox operation type: {Type}", item.OperationType);
                break;
        }
        await Task.CompletedTask;
    }

    private void OnTimerElapsed(object? state)
    {
        if (!_isRunning) return;
        _ = SyncNowAsync(CancellationToken.None);
    }

    public void Dispose()
    {
        _timer?.Dispose();
        _syncLock?.Dispose();
    }
}

/// <summary>
/// Windows notification service (toast notifications)
/// </summary>
public sealed class WindowsNotificationService : INotificationService
{
    private readonly ILogger<WindowsNotificationService> _logger;

    public WindowsNotificationService(ILogger<WindowsNotificationService> logger)
    {
        _logger = logger;
    }

    public Task ShowAsync(string title, string message, NotificationType type = NotificationType.Info, TimeSpan? duration = null)
    {
        // In a real app, would use Windows.UI.Notifications or WPF toast library
        // For now, log and could use a simple WPF popup
        _logger.LogInformation("[{Type}] {Title}: {Message}", type, title, message);
        return Task.CompletedTask;
    }

    public Task ShowActionAsync(string title, string message, string actionText, Action action, NotificationType type = NotificationType.Info)
    {
        _logger.LogInformation("[{Type}] {Title}: {Message} [Action: {Action}]", type, title, message, actionText);
        return Task.CompletedTask;
    }
}

/// <summary>
/// Windows file system service
/// </summary>
public sealed class WindowsFileSystemService : IFileSystemService
{
    private readonly ILogger<WindowsFileSystemService> _logger;

    public WindowsFileSystemService(ILogger<WindowsFileSystemService> logger)
    {
        _logger = logger;
    }

    public Task<string?> PickSaveFileAsync(string suggestedFileName, string filter = "All files (*.*)|*.*")
    {
        var dialog = new SaveFileDialog
        {
            FileName = suggestedFileName,
            Filter = filter,
            AddExtension = true,
            OverwritePrompt = true
        };
        return Task.FromResult(dialog.ShowDialog() == true ? dialog.FileName : null);
    }

    public Task<string?> PickOpenFileAsync(string filter = "All files (*.*)|*.*")
    {
        var dialog = new OpenFileDialog
        {
            Filter = filter,
            Multiselect = false
        };
        return Task.FromResult(dialog.ShowDialog() == true ? dialog.FileName : null);
    }

    public async Task<byte[]> ReadFileAsync(string path, CancellationToken ct = default)
    {
        return await File.ReadAllBytesAsync(path, ct);
    }

    public async Task WriteFileAsync(string path, byte[] data, CancellationToken ct = default)
    {
        var dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);
        await File.WriteAllBytesAsync(path, data, ct);
    }

    public Task<string> GetAppDataPathAsync()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var appFolder = Path.Combine(appData, "MR.AgenticAI");
        Directory.CreateDirectory(appFolder);
        return Task.FromResult(appFolder);
    }
}

/// <summary>
/// Windows platform service
/// </summary>
public sealed class WindowsPlatformService : IPlatformService
{
    private readonly ILogger<WindowsPlatformService> _logger;
    private readonly System.Windows.Application _app;

    public string PlatformName => "Windows";

    public WindowsPlatformService(ILogger<WindowsPlatformService> logger)
    {
        _logger = logger;
        _app = System.Windows.Application.Current;
    }

    public Task<bool> RequestPermissionAsync(string permission)
    {
        // Windows desktop apps don't need runtime permissions like mobile
        _logger.LogInformation("Permission requested: {Permission} (auto-granted on Windows)", permission);
        return Task.FromResult(true);
    }

    public Task<bool> CheckPermissionAsync(string permission)
    {
        return Task.FromResult(true);
    }

    public Task OpenUrlAsync(string url)
    {
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to open URL: {Url}", url);
        }
        return Task.CompletedTask;
    }

    public void MinimizeToTray()
    {
        if (_app.MainWindow != null)
            _app.MainWindow.WindowState = System.Windows.WindowState.Minimized;
    }

    public void ShowWindow()
    {
        if (_app.MainWindow != null)
        {
            _app.MainWindow.WindowState = System.Windows.WindowState.Normal;
            _app.MainWindow.Show();
            _app.MainWindow.Activate();
        }
    }

    public void HideWindow()
    {
        if (_app.MainWindow != null)
            _app.MainWindow.Hide();
    }
}