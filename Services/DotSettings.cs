using System;
using System.IO;
using System.Text.Json;

namespace ClassIslandDeviceDot.Services;

/// <summary>
/// 插件全局设置（侧边栏设置页编辑，存到插件配置目录 settings.json）。
/// 控件每次绘制读取当前实例，改动即时生效，无需重启 ClassIsland。
/// </summary>
public sealed class DotSettings
{
    private static readonly string ConfigDir =
        Path.Combine(AppContext.BaseDirectory, "data", "Config", "Plugins", "classisland.devicestatus.dot");

    private static readonly string SettingsFile = Path.Combine(ConfigDir, "settings.json");

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        WriteIndented = true
    };

    /// <summary>麦克风圆点颜色（#RRGGBB）。</summary>
    public string MicColor { get; set; } = "#FF8A1F";

    /// <summary>摄像头圆点颜色（#RRGGBB）。</summary>
    public string CamColor { get; set; } = "#22C55E";

    /// <summary>弹出动画时长（秒）。</summary>
    public double PulseSeconds { get; set; } = 1.6;

    /// <summary>占用时常驻小圆点半径。</summary>
    public double IdleRadius { get; set; } = 3.0;

    /// <summary>弹出时大圆点最大半径。</summary>
    public double DotRadius { get; set; } = 6.5;

    /// <summary>弹出时是否显示设备图标。</summary>
    public bool ShowIcon { get; set; } = true;

    /// <summary>设备占用轮询间隔（毫秒）。</summary>
    public int PollIntervalMs { get; set; } = 650;

    /// <summary>是否在设备被占用时弹出 ClassIsland 提醒。</summary>
    public bool EnableReminder { get; set; } = true;

    /// <summary>提醒显示时长（秒）。</summary>
    public double ReminderSeconds { get; set; } = 4.0;

    private static DotSettings? _current;

    /// <summary>当前生效的设置（进程内单例，首次访问从磁盘加载）。</summary>
    public static DotSettings Current
    {
        get
        {
            if (_current is null)
            {
                _current = Load();
            }
            return _current;
        }
    }

    /// <summary>从磁盘重新加载（设置页保存后调用）。</summary>
    public static DotSettings Reload()
    {
        _current = Load();
        return _current;
    }

    private static DotSettings Load()
    {
        try
        {
            if (File.Exists(SettingsFile))
            {
                var json = File.ReadAllText(SettingsFile);
                var s = JsonSerializer.Deserialize<DotSettings>(json, JsonOpts);
                if (s is not null)
                {
                    s.Sanitize();
                    return s;
                }
            }
        }
        catch (Exception e)
        {
            Log("加载设置失败：" + e.GetType().Name + " " + e.Message);
        }
        return new DotSettings();
    }

    /// <summary>保存到磁盘并设为当前实例。</summary>
    public void Save()
    {
        Sanitize();
        try
        {
            Directory.CreateDirectory(ConfigDir);
            File.WriteAllText(SettingsFile, JsonSerializer.Serialize(this, JsonOpts));
            _current = this;
            Log("设置已保存：" + SettingsFile);
        }
        catch (Exception e)
        {
            Log("保存设置失败：" + e.GetType().Name + " " + e.Message);
            throw;
        }
    }

    /// <summary>配置目录路径（设置页显示给用户）。</summary>
    public static string ConfigFilePath => SettingsFile;

    private void Sanitize()
    {
        MicColor = NormalizeColor(MicColor, "#FF8A1F");
        CamColor = NormalizeColor(CamColor, "#22C55E");
        PulseSeconds = Math.Clamp(PulseSeconds, 0.3, 10);
        IdleRadius = Math.Clamp(IdleRadius, 1.5, 6);
        DotRadius = Math.Clamp(DotRadius, IdleRadius + 0.5, 12);
        PollIntervalMs = Math.Clamp(PollIntervalMs, 200, 5000);
        ReminderSeconds = Math.Clamp(ReminderSeconds, 1, 30);
    }

    private static string NormalizeColor(string? value, string fallback)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return fallback;
        }
        var s = value.Trim().TrimStart('#');
        if (s.Length != 6)
        {
            return fallback;
        }
        foreach (var c in s)
        {
            if (!Uri.IsHexDigit(c))
            {
                return fallback;
            }
        }
        return "#" + s.ToUpperInvariant();
    }

    private static void Log(string message)
    {
        try
        {
            File.AppendAllText(
                Path.Combine(Path.GetTempPath(), "classisland-device-dot.log"),
                DateTime.Now.ToString("HH:mm:ss.fff") + " " + message + Environment.NewLine);
        }
        catch
        {
            // 日志失败绝不影响功能
        }
    }
}
