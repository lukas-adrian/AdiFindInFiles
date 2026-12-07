using System.Windows;
using FindInFiles.ViewModel;

namespace FindInFiles.View;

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