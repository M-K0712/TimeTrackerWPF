using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using TimeTrackerWPF.Models;

namespace TimeTrackerWPF
{
    public partial class HistoryWindow : Window
    {
        public string TotalTime { get; set; }

        public HistoryWindow(ObservableCollection<TimeEntry> entries)
        {
            InitializeComponent();

            HistoryDataGrid.ItemsSource = entries;

            // 合計時間を計算
            var totalDuration = TimeSpan.FromTicks(entries.Sum(e => e.Duration.Ticks));
            var hours = (int)totalDuration.TotalHours;
            var minutes = totalDuration.Minutes;
            TotalTime = $"{hours:D2}:{minutes:D2}";

            DataContext = this;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
