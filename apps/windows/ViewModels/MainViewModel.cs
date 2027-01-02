using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using Microsoft.Win32;
using MrAgenticAi.Windows.Models;
using MrAgenticAi.Windows.Repositories;
using MrAgenticAi.Windows.Services;

namespace MrAgenticAi.Windows.ViewModels;

/// <summary>
/// Main application view model
/// </summary>
public sealed partial class MainViewModel : BaseViewModel
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISecureStorage _secureStorage;
    private readonly INetworkService _networkService;
    private readonly ISettingsService _settingsService;
    private readonly INotificationService _notificationService;
    private readonly ILogger<MainViewModel> _logger;

    [ObservableProperty]
    private LocalProfile _profile = new();

    [ObservableProperty]
    private ObservableCollection<Conversation> _conversations = new();

    [ObservableProperty]
    private ObservableCollection<Provider> _providers = new();

    [ObservableProperty]
    private Conversation? _selectedConversation;

    [ObservableProperty]
    private ObservableCollection<Message> _messages = new();

    [ObservableProperty]
    private string _newMessageText = string.Empty;

    [ObservableProperty]
    private bool _isStreaming;

    [ObservableProperty]
    private string _connectionStatus = "Disconnected";

    [ObservableProperty]
    private string _activeProvider = "None";

    public event Action? OpenSettingsRequested;
    public event Action? NavigateHomeRequested;

    public MainViewModel(
        IUnitOfWork unitOfWork,
        ISecureStorage secureStorage,
        INetworkService networkService,
        ISettingsService settingsService,
        INotificationService notificationService,
        ILogger<MainViewModel> logger)
    {
        _unitOfWork = unitOfWork;
        _secureStorage = secureStorage;
        _networkService = networkService;
        _settingsService = settingsService;
        _notificationService = notificationService;
        _logger = logger;

        LoadDataAsync();
    }

    private async void LoadDataAsync()
    {
        try
        {
            IsBusy = true;
            await LoadProfileAsync();
            await LoadConversationsAsync();
            await LoadProvidersAsync();
            ConnectionStatus = "Ready";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load initial data");
            SetError("Failed to load data");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task LoadProfileAsync()
    {
        var profile = await _unitOfWork.Profiles.GetAsync();
        if (profile == null)
        {
            profile = new LocalProfile
            {
                DisplayName = "User",
                PreferredLanguage = "bn",
                ThemeMode = "dark",
                CompanionEnabled = true,
                CompanionTone = "professional"
            };
            await _unitOfWork.Profiles.UpsertAsync(profile);
        }
        Profile = profile;
    }

    private async Task LoadConversationsAsync()
    {
        var list = await _unitOfWork.Conversations.GetAllAsync(includeArchived: false, limit: 50);
        Conversations.Clear();
        foreach (var c in list)
            Conversations.Add(c);

        if (SelectedConversation == null && Conversations.Count > 0)
            SelectedConversation = Conversations[0];
    }

    private async Task LoadProvidersAsync()
    {
        var list = await _unitOfWork.Providers.GetAllAsync();
        Providers.Clear();
        foreach (var p in list)
            Providers.Add(p);

        var active = Providers.FirstOrDefault(p => p.IsEnabled && p.IsConfigured);
        ActiveProvider = active?.DisplayName ?? "None";
    }

    partial void OnSelectedConversationChanged(Conversation? value)
    {
        if (value != null)
        {
            LoadMessagesAsync(value.Id);
        }
        else
        {
            Messages.Clear();
        }
    }

    private async void LoadMessagesAsync(long conversationId)
    {
        try
        {
            var list = await _unitOfWork.Messages.GetByConversationAsync(conversationId, limit: 100);
            Messages.Clear();
            foreach (var m in list)
                Messages.Add(m);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load messages for conversation {Id}", conversationId);
        }
    }

    [RelayCommand]
    private async Task SendMessageAsync()
    {
        if (string.IsNullOrWhiteSpace(NewMessageText) || SelectedConversation == null)
            return;

        var userMessage = NewMessageText;
        NewMessageText = string.Empty;

        // Add user message locally
        var userMsg = new Message
        {
            ConversationId = SelectedConversation.Id,
            Role = "user",
            Content = userMessage,
            CreatedAt = DateTime.UtcNow
        };
        await _unitOfWork.Messages.CreateAsync(userMsg);
        Messages.Add(userMsg);

        // Update conversation
        SelectedConversation.MessageCount++;
        SelectedConversation.LastMessageAt = DateTime.UtcNow;
        await _unitOfWork.Conversations.UpdateAsync(SelectedConversation);

        // TODO: Send to provider when implemented
        // For now, add a placeholder assistant response
        var assistantMsg = new Message
        {
            ConversationId = SelectedConversation.Id,
            Role = "assistant",
            Content = "[AI response will appear here when provider is configured]",
            CreatedAt = DateTime.UtcNow
        };
        await _unitOfWork.Messages.CreateAsync(assistantMsg);
        Messages.Add(assistantMsg);

        await _unitOfWork.SaveChangesAsync();
    }

    [RelayCommand]
    private async Task NewConversationAsync()
    {
        var conversation = new Conversation
        {
            Title = "New Conversation",
            ProviderId = Providers.FirstOrDefault(p => p.IsEnabled && p.IsConfigured)?.Id,
            Temperature = 0.7
        };

        await _unitOfWork.Conversations.CreateAsync(conversation);
        Conversations.Insert(0, conversation);
        SelectedConversation = conversation;

        await _unitOfWork.SaveChangesAsync();
    }

    [RelayCommand]
    private async Task DeleteConversationAsync(Conversation? conversation)
    {
        if (conversation == null) return;

        await _notificationService.ShowActionAsync(
            "Delete Conversation",
            $"Delete '{conversation.Title}'?",
            "Delete",
            async () =>
            {
                await _unitOfWork.Conversations.DeleteAsync(conversation.Id);
                Conversations.Remove(conversation);
                if (SelectedConversation == conversation)
                    SelectedConversation = Conversations.FirstOrDefault();
                await _unitOfWork.SaveChangesAsync();
            },
            NotificationType.Warning);
    }

    [RelayCommand]
    private async Task TogglePinAsync(Conversation? conversation)
    {
        if (conversation == null) return;

        conversation.IsPinned = !conversation.IsPinned;
        await _unitOfWork.Conversations.UpdateAsync(conversation);
        await _unitOfWork.SaveChangesAsync();

        // Re-sort
        var sorted = Conversations.OrderByDescending(c => c.IsPinned)
            .ThenByDescending(c => c.LastMessageAt ?? c.UpdatedAt).ToList();
        Conversations.Clear();
        foreach (var c in sorted) Conversations.Add(c);
    }

    [RelayCommand]
    private async Task ArchiveConversationAsync(Conversation? conversation)
    {
        if (conversation == null) return;

        conversation.IsArchived = true;
        await _unitOfWork.Conversations.UpdateAsync(conversation);
        Conversations.Remove(conversation);
        if (SelectedConversation == conversation)
            SelectedConversation = Conversations.FirstOrDefault();
        await _unitOfWork.SaveChangesAsync();
    }

    [RelayCommand]
    private async Task OpenSettingsAsync()
    {
        OpenSettingsRequested?.Invoke();
        await Task.CompletedTask;
    }

    [RelayCommand]
    private async Task ExportDataAsync()
    {
        try
        {
            IsBusy = true;
            SetError(null);

            var conversations = await _unitOfWork.Conversations.GetAllAsync(true);
            var export = new
            {
                ExportedAt = DateTime.UtcNow,
                Profile = Profile,
                Conversations = conversations.Select(c => new
                {
                    c.Id,
                    c.Title,
                    c.ProviderId,
                    c.ModelId,
                    c.CreatedAt,
                    c.UpdatedAt,
                    Messages = _unitOfWork.Messages.GetByConversationAsync(c.Id).Result.Select(m => new
                    {
                        m.Role,
                        m.Content,
                        m.CreatedAt
                    })
                })
            };

            var json = System.Text.Json.JsonSerializer.Serialize(export, new JsonSerializerOptions { WriteIndented = true });
            var bytes = System.Text.Encoding.UTF8.GetBytes(json);

            // In real implementation, would use IFileSystemService to pick save location
            var path = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                $"mr-agentic-ai-export-{DateTime.UtcNow:yyyyMMdd-HHmmss}.json");

            await File.WriteAllBytesAsync(path, bytes);
            await _notificationService.ShowAsync("Export Complete", $"Data exported to {path}", NotificationType.Success);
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
}