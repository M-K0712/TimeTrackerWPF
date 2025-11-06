using System.Windows;
using TimeTrackerWPF.Models;

namespace TimeTrackerWPF;

/// <summary>
/// 設定ウィンドウ
/// </summary>
public partial class SettingsWindow : Window
{
    /// <summary>
    /// 設定結果
    /// </summary>
    public AppSettings? ResultSettings { get; private set; }

    public SettingsWindow(AppSettings currentSettings)
    {
        InitializeComponent();

        // 現在の設定を読み込む
        AutoPauseCheckBox.IsChecked = currentSettings.AutoPauseEnabled;
        AutoPauseMinutesTextBox.Text = currentSettings.AutoPauseMinutes.ToString();
    }

    /// <summary>
    /// 保存ボタンクリック
    /// </summary>
    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        // 入力検証
        if (!int.TryParse(AutoPauseMinutesTextBox.Text, out int minutes) || minutes < 1 || minutes > 60)
        {
            MessageBox.Show("一時停止までの時間は1〜60分の範囲で入力してください。", "入力エラー",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // 設定を保存
        ResultSettings = new AppSettings
        {
            AutoPauseEnabled = AutoPauseCheckBox.IsChecked ?? false,
            AutoPauseMinutes = minutes
        };

        DialogResult = true;
        Close();
    }

    /// <summary>
    /// キャンセルボタンクリック
    /// </summary>
    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
