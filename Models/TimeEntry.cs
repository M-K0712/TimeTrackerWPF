using System;

namespace TimeTrackerWPF.Models;

/// <summary>
/// 作業時間の記録
/// </summary>
public class TimeEntry
{
    public int Id { get; set; }
    public string TaskName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public TimeSpan Duration { get; set; }
    public string Status { get; set; } = "Completed"; // Running, Paused, Completed
    public DateTime Date { get; set; }

    /// <summary>
    /// 表示用の経過時間（HH:mm:ss形式）
    /// </summary>
    public string DurationString => $"{(int)Duration.TotalHours:D2}:{Duration.Minutes:D2}:{Duration.Seconds:D2}";

    /// <summary>
    /// 表示用の開始時刻（HH:mm形式）
    /// </summary>
    public string StartTimeString => StartTime.ToString("HH:mm");

    /// <summary>
    /// 表示用の終了時刻（HH:mm形式）
    /// </summary>
    public string EndTimeString => EndTime?.ToString("HH:mm") ?? "-";
}
