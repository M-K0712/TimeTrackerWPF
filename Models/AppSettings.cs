namespace TimeTrackerWPF.Models;

/// <summary>
/// アプリケーション設定
/// </summary>
public class AppSettings
{
    /// <summary>
    /// 自動一時停止機能が有効かどうか
    /// </summary>
    public bool AutoPauseEnabled { get; set; } = true;

    /// <summary>
    /// 自動一時停止までの時間（分）
    /// </summary>
    public int AutoPauseMinutes { get; set; } = 5;
}
