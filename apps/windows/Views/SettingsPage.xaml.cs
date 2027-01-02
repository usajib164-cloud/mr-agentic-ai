using System.Windows.Controls;
using MrAgenticAi.Windows.ViewModels;

namespace MrAgenticAi.Windows.Views;

public partial class SettingsPage : UserControl
{
    private readonly MainViewModel _mainViewModel;

    public SettingsPage(MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
        InitializeComponent();
    }

    private void BackButton_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        // Navigate back to home - this would be handled by MainWindow
        if (Parent is System.Windows.Controls.Grid grid)
        {
            // Find MainWindow and trigger navigation
            var window = System.Windows.Window.GetWindow(this);
            if (window is MainWindow mainWindow)
            {
                mainWindow.NavigateToHome();
            }
        }
    }
}