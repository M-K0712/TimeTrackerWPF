using System.Windows;
using TimeTrackerWPF.ViewModels;

namespace TimeTrackerWPF;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }

    /// <summary>
    /// 履歴ボタンクリックイベント
    /// </summary>
    private void HistoryButton_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is MainViewModel viewModel)
        {
            var historyWindow = new HistoryWindow(viewModel.TodayEntries)
            {
                Owner = this
            };
            historyWindow.Show();
        }
    }

    /// <summary>
    /// 設定ボタンクリックイベント
    /// </summary>
    private void SettingsButton_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is MainViewModel viewModel)
        {
            var settingsWindow = new SettingsWindow(viewModel.Settings)
            {
                Owner = this
            };

            if (settingsWindow.ShowDialog() == true && settingsWindow.ResultSettings != null)
            {
                viewModel.Settings = settingsWindow.ResultSettings;
                viewModel.SaveSettingsCommand.Execute(null);
            }
        }
    }
}