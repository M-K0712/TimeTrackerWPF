using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TimeTrackerWPF.Models;
using TimeTrackerWPF.Services;
using TimeTrackerWPF.Helpers;

namespace TimeTrackerWPF.ViewModels;

/// <summary>
/// メイン画面のViewModel
/// </summary>
public partial class MainViewModel : ObservableObject
{
    private readonly TimeTrackerRepository _repository;
    private readonly DispatcherTimer _timer;
    private readonly DispatcherTimer _idleCheckTimer;
    private DateTime _startTime;
    private TimeSpan _pausedDuration;

    /// <summary>
    /// タスク名
    /// </summary>
    [ObservableProperty]
    private string _taskName = string.Empty;

    /// <summary>
    /// 経過時間の表示
    /// </summary>
    [ObservableProperty]
    private string _elapsedTime = "00:00:00";

    /// <summary>
    /// 今日の作業履歴
    /// </summary>
    [ObservableProperty]
    private ObservableCollection<TimeEntry> _todayEntries;

    /// <summary>
    /// タイマー実行中かどうか
    /// </summary>
    [ObservableProperty]
    private bool _isRunning;

    /// <summary>
    /// 一時停止中かどうか
    /// </summary>
    [ObservableProperty]
    private bool _isPaused;

    /// <summary>
    /// ステータスメッセージ
    /// </summary>
    [ObservableProperty]
    private string _statusMessage = "準備完了";

    /// <summary>
    /// アプリケーション設定
    /// </summary>
    [ObservableProperty]
    private AppSettings _settings;

    public MainViewModel()
    {
        _repository = new TimeTrackerRepository();
        _todayEntries = new ObservableCollection<TimeEntry>();
        _settings = _repository.GetSettings();
        _pausedDuration = TimeSpan.Zero;

        // メインタイマー（1秒ごとに経過時間を更新）
        _timer = new DispatcherTimer(DispatcherPriority.Render)
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _timer.Tick += Timer_Tick;

        // アイドルチェックタイマー（10秒ごとにPC操作をチェック）
        _idleCheckTimer = new DispatcherTimer(DispatcherPriority.Background)
        {
            Interval = TimeSpan.FromSeconds(10)
        };
        _idleCheckTimer.Tick += IdleCheckTimer_Tick;

        LoadTodayData();
    }

    /// <summary>
    /// 今日のデータを読み込む
    /// </summary>
    private void LoadTodayData()
    {
        var entries = _repository.GetTodayEntries();
        TodayEntries = new ObservableCollection<TimeEntry>(entries);
        StatusMessage = $"今日の作業記録: {TodayEntries.Count} 件";
    }

    /// <summary>
    /// 開始コマンド
    /// </summary>
    [RelayCommand]
    private void Start()
    {
        if (string.IsNullOrWhiteSpace(TaskName))
        {
            StatusMessage = "タスク名を入力してください";
            return;
        }

        _startTime = DateTime.Now;
        _pausedDuration = TimeSpan.Zero;
        IsRunning = true;
        IsPaused = false;

        _timer.Start();
        if (Settings.AutoPauseEnabled)
        {
            _idleCheckTimer.Start();
        }

        StatusMessage = $"「{TaskName}」計測開始";
    }

    /// <summary>
    /// 停止コマンド
    /// </summary>
    [RelayCommand]
    private async Task StopAsync()
    {
        if (!IsRunning)
        {
            return;
        }

        _timer.Stop();
        _idleCheckTimer.Stop();

        // 記録を保存
        var entry = new TimeEntry
        {
            TaskName = TaskName,
            StartTime = _startTime,
            EndTime = DateTime.Now,
            Duration = DateTime.Now - _startTime - _pausedDuration,
            Status = "Completed"
        };

        var taskName = entry.TaskName;
        var durationString = entry.DurationString;

        // リセット（保存前に先にUIを更新）
        IsRunning = false;
        IsPaused = false;
        TaskName = string.Empty;
        ElapsedTime = "00:00:00";
        _pausedDuration = TimeSpan.Zero;

        // 非同期でデータ保存
        await Task.Run(() =>
        {
            _repository.Add(entry);
        });

        // UIスレッドでデータ再読み込み
        LoadTodayData();

        StatusMessage = $"「{taskName}」計測完了: {durationString}";
    }

    /// <summary>
    /// 一時停止コマンド
    /// </summary>
    [RelayCommand]
    private void Pause()
    {
        if (!IsRunning || IsPaused)
        {
            return;
        }

        _timer.Stop();
        IsPaused = true;
        StatusMessage = "一時停止中";
    }

    /// <summary>
    /// 再開コマンド
    /// </summary>
    [RelayCommand]
    private void Resume()
    {
        if (!IsRunning || !IsPaused)
        {
            return;
        }

        _timer.Start();
        IsPaused = false;
        StatusMessage = $"「{TaskName}」計測再開";
    }

    /// <summary>
    /// タイマーイベント（1秒ごと）
    /// </summary>
    private void Timer_Tick(object? sender, EventArgs e)
    {
        if (!IsPaused)
        {
            var elapsed = DateTime.Now - _startTime - _pausedDuration;
            ElapsedTime = $"{(int)elapsed.TotalHours:D2}:{elapsed.Minutes:D2}:{elapsed.Seconds:D2}";
        }
    }

    /// <summary>
    /// アイドルチェックタイマーイベント（10秒ごと）
    /// </summary>
    private async void IdleCheckTimer_Tick(object? sender, EventArgs e)
    {
        if (!Settings.AutoPauseEnabled || IsPaused)
        {
            return;
        }

        // 非同期でアイドル時間を取得
        int idleMinutes = await Task.Run(() => IdleDetector.GetIdleTimeInMinutes());

        if (idleMinutes >= Settings.AutoPauseMinutes)
        {
            // 自動一時停止（設定した閾値分のみ除外）
            _pausedDuration += TimeSpan.FromMinutes(Settings.AutoPauseMinutes);
            Pause();
            StatusMessage = $"自動一時停止（{Settings.AutoPauseMinutes}分間操作なしと判定）";
        }
    }

    /// <summary>
    /// 設定保存コマンド
    /// </summary>
    [RelayCommand]
    private async Task SaveSettingsAsync()
    {
        await Task.Run(() => _repository.SaveSettings(Settings));
        StatusMessage = "設定を保存しました";
    }
}
