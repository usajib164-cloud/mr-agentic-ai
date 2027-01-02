using System.Windows;
using MrAgenticAi.Windows.Views;

namespace MrAgenticAi.Windows;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void SettingsButton_Click(object sender, RoutedEventArgs e)
    {
        ChatColumn.Width = new GridLength(0);
        MainContent.Content = new SettingsPage(GoHome);
    }

    private void GoHome()
    {
        ChatColumn.Width = new GridLength(390);
        MainContent.Content = new HomePage();
    }
}
