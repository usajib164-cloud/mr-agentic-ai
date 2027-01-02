# Windows Client

Native Windows WPF shell targeting .NET 8. The workspace has the three-panel layout from the local design reference. Settings navigates to a separate in-app page and the back action returns to the workspace.

Current screens are honest shell states. No AI provider, chat sending, agent execution, local database, avatar renderer, or Windows device-control permission is connected.

Build: `dotnet build apps/windows/MrAgenticAi.Windows.csproj`. A project-local `NuGet.Config` clears external package sources because this app currently has no third-party packages.
