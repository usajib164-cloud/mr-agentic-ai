using System.Windows;
using System.Windows.Controls;

namespace MrAgenticAi.Windows.Views;

public partial class SettingsPage : UserControl
{
    private readonly Action _returnHome;

    public SettingsPage(Action returnHome)
    {
        _returnHome = returnHome;
        InitializeComponent();
    }

    private void BackButton_Click(object sender, RoutedEventArgs e) => _returnHome();
}
