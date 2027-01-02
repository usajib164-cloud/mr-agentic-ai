using System.Windows;
using System.Windows.Input;
using MrAgenticAi.Windows.ViewModels;
using MrAgenticAi.Windows.Views;

namespace MrAgenticAi.Windows;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        DataContext = viewModel;

        // Subscribe to ViewModel navigation events
        _viewModel.OpenSettingsRequested += OpenSettings;
        _viewModel.NavigateHomeRequested += NavigateToHome;

        // Load HomePage initially
        MainContent.Content = new HomePage { DataContext = viewModel };
    }

    public void NavigateToHome()
    {
        ChatColumn.Width = new GridLength(390);
        MainContent.Content = new HomePage { DataContext = _viewModel };
    }

    private void ComposerTextBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && Keyboard.Modifiers != ModifierKeys.Shift)
        {
            e.Handled = true;
            if (_viewModel.SendMessageCommand.CanExecute(null))
                _viewModel.SendMessageCommand.Execute(null);
        }
    }

    private void OpenSettings()
    {
        ChatColumn.Width = new GridLength(0);
        MainContent.Content = new SettingsPage(_viewModel);
    }
}