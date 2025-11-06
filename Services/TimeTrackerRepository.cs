using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using TimeTrackerWPF.Models;

namespace TimeTrackerWPF.Services;

/// <summary>
/// 作業時間データの永続化とCRUD操作を管理するリポジトリ
/// </summary>
public class TimeTrackerRepository
{
    private readonly string _filePath;
    private TimeTrackerData _data;

    public TimeTrackerRepository()
    {
        // %USERPROFILE%\Documents\TimeTracker\data.json
        var documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        var appFolder = Path.Combine(documentsPath, "TimeTracker");

        // フォルダが存在しない場合は作成
        if (!Directory.Exists(appFolder))
        {
            Directory.CreateDirectory(appFolder);
        }

        _filePath = Path.Combine(appFolder, "data.json");
        _data = new TimeTrackerData();

        LoadFromJson();
    }

    /// <summary>
    /// JSONファイルからデータを読み込む
    /// </summary>
    private void LoadFromJson()
    {
        try
        {
            if (File.Exists(_filePath))
            {
                var json = File.ReadAllText(_filePath);
                _data = JsonSerializer.Deserialize<TimeTrackerData>(json) ?? new TimeTrackerData();
            }
            else
            {
                _data = new TimeTrackerData();
                SaveToJson();
            }
        }
        catch (Exception ex)
        {
            _data = new TimeTrackerData();
            throw new Exception($"JSONファイルの読み込みに失敗しました: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// JSONファイルにデータを保存
    /// </summary>
    private void SaveToJson()
    {
        try
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            var json = JsonSerializer.Serialize(_data, options);
            File.WriteAllText(_filePath, json);
        }
        catch (Exception ex)
        {
            throw new Exception($"JSONファイルの保存に失敗しました: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 今日の作業記録を取得
    /// </summary>
    public List<TimeEntry> GetTodayEntries()
    {
        var today = DateTime.Today;
        return _data.Entries
            .Where(e => e.Date.Date == today)
            .OrderByDescending(e => e.StartTime)
            .ToList();
    }

    /// <summary>
    /// 作業記録を追加
    /// </summary>
    public void Add(TimeEntry entry)
    {
        entry.Id = _data.NextId;
        entry.Date = DateTime.Today;
        _data.Entries.Add(entry);
        _data.NextId++;
        SaveToJson();
    }

    /// <summary>
    /// 作業記録を更新
    /// </summary>
    public void Update(TimeEntry entry)
    {
        var existing = _data.Entries.FirstOrDefault(e => e.Id == entry.Id);
        if (existing == null)
        {
            throw new Exception($"ID {entry.Id} の記録が見つかりません。");
        }

        existing.TaskName = entry.TaskName;
        existing.StartTime = entry.StartTime;
        existing.EndTime = entry.EndTime;
        existing.Duration = entry.Duration;
        existing.Status = entry.Status;

        SaveToJson();
    }

    /// <summary>
    /// アプリ設定を取得
    /// </summary>
    public AppSettings GetSettings()
    {
        return _data.Settings;
    }

    /// <summary>
    /// アプリ設定を保存
    /// </summary>
    public void SaveSettings(AppSettings settings)
    {
        _data.Settings = settings;
        SaveToJson();
    }
}
