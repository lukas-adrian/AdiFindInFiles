using System.Windows;
using AdiFindInFiles.Classes;
using AdiFindInFiles.ViewModel;

namespace AdiFindInFiles.View;

public partial class SettingsWindow : Window
{
    public SettingsWindow()
    {
        InitializeComponent();
        
        UpdateShellButton();
    }

    private void ClearHistory_Click(object sender, RoutedEventArgs e)
    {
        (DataContext as vmSearch)?.DeleteHistory();
    }

    private void ShellIntegration_Click(object sender, RoutedEventArgs e)
    {
        if (ShellIntegration.IsRegistered()) ShellIntegration.Unregister();
        else ShellIntegration.Register();

        UpdateShellButton();
    }

    private void UpdateShellButton()
    {
        butShell.Content = ShellIntegration.IsRegistered() ? "Remove from Explorer menu" : "Add to Explorer menu";
    }
}