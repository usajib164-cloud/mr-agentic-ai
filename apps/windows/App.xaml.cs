using System;
using System.IO;
using System.Reflection;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MrAgenticAi.Windows.Models;
using MrAgenticAi.Windows.Repositories;
using MrAgenticAi.Windows.Services;
using MrAgenticAi.Windows.ViewModels;
using MrAgenticAi.Windows.Views;

namespace MrAgenticAi.Windows;

/// <summary>
/// Main application class with dependency injection setup
/// </summary>
public partial class App : Application
{
    private IHost? _host;

    public static IServiceProvider Services { get; private set; } = null!;

    protected override async void OnStartup(StartupEventArgs e)
    {
        _host = CreateHostBuilder().Build();
        Services = _host.Services;

        await _host.StartAsync();

        var mainWindow = Services.GetRequiredService<MainWindow>();
        mainWindow.Show();

        base.OnStartup(e);
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        if (_host != null)
        {
            await _host.StopAsync(TimeSpan.FromSeconds(5));
            _host.Dispose();
        }
        base.OnExit(e);
    }

    private static IHostBuilder CreateHostBuilder()
    {
        return Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                // Database path
                var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                var appFolder = Path.Combine(appData, "MR.AgenticAI");
                Directory.CreateDirectory(appFolder);
                var dbPath = Path.Combine(appFolder, "mr-agentic-ai.db");
                var connectionString = $"Data Source={dbPath}";

                // Core services
                services.AddSingleton(connectionString);
                services.AddSingleton<IUnitOfWork>(sp =>
                    new SqliteUnitOfWork(connectionString, sp.GetRequiredService<ILogger<SqliteUnitOfWork>>()));

                // Platform services
                services.AddSingleton<ISecureStorage, WindowsSecureStorage>();
                services.AddSingleton<INetworkService, WindowsNetworkService>();
                services.AddSingleton<IDatabaseService, WindowsDatabaseService>();
                services.AddSingleton<ISettingsService, WindowsSettingsService>();
                services.AddSingleton<ISyncService, WindowsSyncService>();
                services.AddSingleton<INotificationService, WindowsNotificationService>();
                services.AddSingleton<IFileSystemService, WindowsFileSystemService>();
                services.AddSingleton<IPlatformService, WindowsPlatformService>();

                // ViewModels
                services.AddTransient<MainViewModel>();
                services.AddTransient<SettingsViewModel>();

                // Views
                services.AddTransient<MainWindow>();
                services.AddTransient<HomePage>();
                services.AddTransient<SettingsPage>();

                // Logging
                services.AddLogging(builder =>
                {
                    builder.AddDebug();
                    builder.AddConsole();
                    builder.SetMinimumLevel(LogLevel.Information);
                });
            });
    }
}