using System.Collections.Generic;

namespace TimeTrackerWPF.Models;

/// <summary>
/// JSONファイルに保存するデータコンテナ
/// </summary>
public class TimeTrackerData
{
    public List<TimeEntry> Entries { get; set; } = new();
    public int NextId { get; set; } = 1;
    public AppSettings Settings { get; set; } = new();
}
