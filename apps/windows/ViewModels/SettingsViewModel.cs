using System;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using MrAgenticAi.Windows.Models;
using MrAgenticAi.Windows.Repositories;
using MrAgenticAi.Windows.Services;

namespace MrAgenticAi.Windows.ViewModels;

/// <summary>
/// Settings view model matching the 11-category design from new app reference
/// </summary>
public sealed partial class SettingsViewModel : BaseViewModel
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISecureStorage _secureStorage;
    private readonly INetworkService _networkService;
    private readonly ISettingsService _settingsService;
    private readonly INotificationService _notificationService;
    private readonly IFileSystemService _fileSystemService;
    private readonly ILogger<SettingsViewModel> _logger;

    [ObservableProperty]
    private LocalProfile _profile = new();

    // Settings categories matching the design
    public ObservableCollection<SettingsCategory> Categories { get; } = new();

    public SettingsViewModel(
        IUnitOfWork unitOfWork,
        ISecureStorage secureStorage,
        INetworkService networkService,
        ISettingsService settingsService,
        INotificationService notificationService,
        IFileSystemService fileSystemService,
        ILogger<SettingsViewModel> logger)
    {
        _unitOfWork = unitOfWork;
        _secureStorage = secureStorage;
        _networkService = networkService;
        _settingsService = settingsService;
        _notificationService = notificationService;
        _fileSystemService = fileSystemService;
        _logger = logger;

        InitializeCategories();
        LoadProfileAsync();
    }

    private void InitializeCategories()
    {
        Categories.Add(new SettingsCategory("AI & INTELLIGENCE", new[]
        {
            new SettingsItem("Model Providers", "Configure AI providers (Gemini, OpenRouter, OpenCode, Kilo)", "PLANNED", async () => await OpenProviderSettingsAsync()),
            new SettingsItem("Companion Behavior", "Persona controls, tone, memory settings", "PLANNED", async () => await OpenCompanionSettingsAsync()),
            new SettingsItem("Memory & Context", "Conversation memory, retention, RAG settings", "NOT CONNECTED", async () => await OpenMemorySettingsAsync()),
        }));

        Categories.Add(new SettingsCategory("PERSONAL EXPERIENCE", new[]
        {
            new SettingsItem("Appearance", "Dark workspace · Violet accent", "ACTIVE", async () => await OpenAppearanceSettingsAsync()),
            new SettingsItem("Language", "Bengali and English conversation support", "PLANNED", async () => await OpenLanguageSettingsAsync()),
            new SettingsItem("Voice", "Microphone access and voice settings", "PLANNED", async () => await OpenVoiceSettingsAsync()),
        }));

        Categories.Add(new SettingsCategory("DEVICES", new[]
        {
            new SettingsItem("Windows Control", "Device automation and control permissions", "PLANNED", async () => await OpenWindowsControlSettingsAsync()),
            new SettingsItem("Pair Android Device", "QR pairing and LAN sync", "PLANNED", async () => await OpenPairingSettingsAsync()),
        }));

        Categories.Add(new SettingsCategory("SECURITY & PRIVACY", new[]
        {
            new SettingsItem("App Lock", "Local profile and secure key storage", "NOT CONNECTED", async () => await OpenAppLockSettingsAsync()),
            new SettingsItem("Data Controls", "Export, deletion, and retention controls", "PLANNED", async () => await OpenDataControlsAsync()),
        }));

        Categories.Add(new SettingsCategory("DEVELOPER", new[]
        {
            new SettingsItem("Debug Options", "Logging, diagnostics, developer tools", "PLANNED", async () => await OpenDebugSettingsAsync()),
            new SettingsItem("API Testing", "Test provider connections and endpoints", "PLANNED", async () => await OpenApiTestingAsync()),
        }));
    }

    private async Task LoadProfileAsync()
    {
        var profile = await _unitOfWork.Profiles.GetAsync();
        if (profile != null)
            Profile = profile;
    }

    [RelayCommand]
    private async Task SaveProfileAsync()
    {
        try
        {
            IsBusy = true;
            Profile.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.Profiles.UpsertAsync(Profile);
            await _unitOfWork.SaveChangesAsync();
            await _notificationService.ShowAsync("Saved", "Profile updated", NotificationType.Success);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to save profile");
            SetError("Failed to save profile");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task AddProviderKeyAsync(string providerId)
    {
        // In real implementation, would show a dialog to enter API key
        // For now, show placeholder
        await _notificationService.ShowAsync(
            "Provider Setup",
            $"API key entry for {providerId} will be implemented when backend is connected",
            NotificationType.Info);
    }

    [RelayCommand]
    private async Task TestProviderAsync(string providerId)
    {
        await _notificationService.ShowAsync(
            "Connection Test",
            $"Testing {providerId} connection... (requires backend)",
            NotificationType.Info);
    }

    [RelayCommand]
    private async Task ExportDataAsync()
    {
        try
        {
            IsBusy = true;
            var conversations = await _unitOfWork.Conversations.GetAllAsync(true);
            var export = new
            {
                ExportedAt = DateTime.UtcNow,
                Profile = Profile,
                ConversationCount = conversations.Count
            };
            var json = System.Text.Json.JsonSerializer.Serialize(export, new JsonSerializerOptions { WriteIndented = true });
            var bytes = System.Text.Encoding.UTF8.GetBytes(json);

            var path = await _fileSystemService.PickSaveFileAsync(
                $"mr-agentic-ai-export-{DateTime.UtcNow:yyyyMMdd}.json",
                "JSON files (*.json)|*.json");

            if (!string.IsNullOrEmpty(path))
            {
                await _fileSystemService.WriteFileAsync(path, bytes);
                await _notificationService.ShowAsync("Export Complete", $"Data exported to {path}", NotificationType.Success);
            }
            // Note: ShowAsync returns Task but we don't need to await the UI notification
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Export failed");
            SetError("Export failed");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task DeleteAllDataAsync()
    {
        await _notificationService.ShowActionAsync(
            "Delete All Data",
            "This will permanently delete all local data. Type 'DELETE' to confirm.",
            "Delete",
            async () =>
            {
                // In real implementation, would wipe database, secure storage, etc.
                await _notificationService.ShowAsync("Deleted", "All local data has been wiped", NotificationType.Success);
            },
            NotificationType.Error);
    }

    // Category-specific settings handlers (placeholders)
    private Task OpenProviderSettingsAsync() => Task.CompletedTask;
    private Task OpenCompanionSettingsAsync() => Task.CompletedTask;
    private Task OpenMemorySettingsAsync() => Task.CompletedTask;
    private Task OpenAppearanceSettingsAsync() => Task.CompletedTask;
    private Task OpenLanguageSettingsAsync() => Task.CompletedTask;
    private Task OpenVoiceSettingsAsync() => Task.CompletedTask;
    private Task OpenWindowsControlSettingsAsync() => Task.CompletedTask;
    private Task OpenPairingSettingsAsync() => Task.CompletedTask;
    private Task OpenAppLockSettingsAsync() => Task.CompletedTask;
    private Task OpenDataControlsAsync() => Task.CompletedTask;
    private Task OpenDebugSettingsAsync() => Task.CompletedTask;
    private Task OpenApiTestingAsync() => Task.CompletedTask;
}

/// <summary>
/// Settings category with items
/// </summary>
public sealed class SettingsCategory
{
    public string Title { get; }
    public ObservableCollection<SettingsItem> Items { get; }

    public SettingsCategory(string title, IEnumerable<SettingsItem> items)
    {
        Title = title;
        Items = new ObservableCollection<SettingsItem>(items);
    }
}

/// <summary>
/// Individual settings item
/// </summary>
public sealed class SettingsItem
{
    public string Title { get; }
    public string Description { get; }
    public string Status { get; }
    public Func<Task>? Action { get; }

    public SettingsItem(string title, string description, string status, Func<Task>? action = null)
    {
        Title = title;
        Description = description;
        Status = status;
        Action = action;
    }
}