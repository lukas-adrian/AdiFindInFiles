using System.Windows;
using AdiFindInFiles.ViewModel;

namespace AdiFindInFiles.View;

public partial class SettingsWindow : Window
{
    public SettingsWindow()
    {
        InitializeComponent();
    }

    private void ClearHistory_Click(object sender, RoutedEventArgs e)
    {
        (DataContext as vmSearch)?.DeleteHistory();
    }
}