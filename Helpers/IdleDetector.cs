using System;
using System.Runtime.InteropServices;

namespace TimeTrackerWPF.Helpers;

/// <summary>
/// PCのアイドル時間を検出するヘルパークラス
/// </summary>
public static class IdleDetector
{
    [StructLayout(LayoutKind.Sequential)]
    private struct LASTINPUTINFO
    {
        public uint cbSize;
        public uint dwTime;
    }

    [DllImport("user32.dll")]
    private static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);

    /// <summary>
    /// 最後のPC操作からの経過時間（秒）を取得
    /// </summary>
    /// <returns>経過時間（秒）</returns>
    public static int GetIdleTimeInSeconds()
    {
        LASTINPUTINFO lastInputInfo = new LASTINPUTINFO();
        lastInputInfo.cbSize = (uint)Marshal.SizeOf(lastInputInfo);
        lastInputInfo.dwTime = 0;

        if (GetLastInputInfo(ref lastInputInfo))
        {
            uint idleTime = (uint)Environment.TickCount - lastInputInfo.dwTime;
            return (int)(idleTime / 1000);
        }

        return 0;
    }

    /// <summary>
    /// 最後のPC操作からの経過時間（分）を取得
    /// </summary>
    /// <returns>経過時間（分）</returns>
    public static int GetIdleTimeInMinutes()
    {
        return GetIdleTimeInSeconds() / 60;
    }
}
