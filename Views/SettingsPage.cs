using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using ClassIsland.Core.Abstractions.Controls;
using ClassIsland.Core.Attributes;
using ClassIslandDeviceDot.Controls;
using ClassIslandDeviceDot.Services;

namespace ClassIslandDeviceDot.Views;

/// <summary>
/// 侧边栏设置页：在 ClassIsland【应用设置】窗口里以独立页面出现。
/// 用纯代码构建 UI，避免引入 XAML 编译配置（对 net8/net10 双目标更省心）。
/// </summary>
[SettingsPageInfo(
    "classisland.devicestatus.dot.settings",
    "设备占用指示点",
    "\uE412",
    "\uE412")]
public sealed class SettingsPage : SettingsPageBase
{
    private readonly DotSettings _draft;

    private TextBox _micColor = null!;
    private TextBox _camColor = null!;
    private NumericUpDown _pulseSeconds = null!;
    private NumericUpDown _idleRadius = null!;
    private NumericUpDown _dotRadius = null!;
    private NumericUpDown _pollInterval = null!;
    private CheckBox _showIcon = null!;
    private CheckBox _enableReminder = null!;
    private NumericUpDown _reminderSeconds = null!;
    private TextBlock _status = null!;

    public SettingsPage()
    {
        // 编辑副本，点"保存"才写盘；这样"取消"不会影响正在显示的效果
        var src = DotSettings.Current;
        _draft = new DotSettings
        {
            MicColor = src.MicColor,
            CamColor = src.CamColor,
            PulseSeconds = src.PulseSeconds,
            IdleRadius = src.IdleRadius,
            DotRadius = src.DotRadius,
            ShowIcon = src.ShowIcon,
            PollIntervalMs = src.PollIntervalMs,
            EnableReminder = src.EnableReminder,
            ReminderSeconds = src.ReminderSeconds
        };

        BuildUi();
    }

    private void BuildUi()
    {
        var root = new StackPanel
        {
            Spacing = 14,
            Margin = new Thickness(0, 0, 0, 24)
        };

        root.Children.Add(new TextBlock
        {
            Text = "橙点 = 麦克风，绿点 = 摄像头。占用时弹出，弹完缩回小圆点，释放后消失。",
            TextWrapping = TextWrapping.Wrap,
            Opacity = 0.8,
            Margin = new Thickness(0, 0, 0, 6)
        });

        root.Children.Add(SectionTitle("外观"));
        root.Children.Add(ColorRow("麦克风颜色（橙）", _micColor = NewTextBox(_draft.MicColor)));
        root.Children.Add(ColorRow("摄像头颜色（绿）", _camColor = NewTextBox(_draft.CamColor)));
        root.Children.Add(CheckRow("弹出时显示设备图标", _showIcon = new CheckBox
        {
            IsChecked = _draft.ShowIcon,
            VerticalAlignment = VerticalAlignment.Center
        }));

        root.Children.Add(SectionTitle("动画与大小"));
        root.Children.Add(NumberRow("弹出动画时长（秒）", _pulseSeconds = NewNumber(
            _draft.PulseSeconds, 0.3, 10, 0.1)));
        root.Children.Add(NumberRow("小圆点半径", _idleRadius = NewNumber(
            _draft.IdleRadius, 1.5, 6, 0.1)));
        root.Children.Add(NumberRow("弹出大圆点半径", _dotRadius = NewNumber(
            _draft.DotRadius, 2, 12, 0.1)));
        root.Children.Add(NumberRow("占用检测间隔（毫秒）", _pollInterval = NewNumber(
            _draft.PollIntervalMs, 200, 5000, 50)));

        root.Children.Add(SectionTitle("占用提醒"));
        root.Children.Add(CheckRow("设备占用时弹出 ClassIsland 提醒", _enableReminder = new CheckBox
        {
            IsChecked = _draft.EnableReminder,
            VerticalAlignment = VerticalAlignment.Center
        }));
        root.Children.Add(NumberRow("提醒显示时长（秒）", _reminderSeconds = NewNumber(
            _draft.ReminderSeconds, 1, 30, 0.5)));
        root.Children.Add(new TextBlock
        {
            Text = "麦克风占用提示「麦克风正在占用」，摄像头占用提示「摄像头正在占用」；两者同时占用时合并提示「摄像头与麦克风正在占用」。",
            TextWrapping = TextWrapping.Wrap,
            Opacity = 0.6,
            Margin = new Thickness(0, 2, 0, 0)
        });

        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 12,
            Margin = new Thickness(0, 10, 0, 0)
        };
        var save = new Button { Content = "保存" };
        save.Click += (_, _) => Save();
        var reset = new Button { Content = "恢复默认" };
        reset.Click += (_, _) => Reset();
        buttons.Children.Add(save);
        buttons.Children.Add(reset);
        root.Children.Add(buttons);

        _status = new TextBlock
        {
            TextWrapping = TextWrapping.Wrap,
            Opacity = 0.7,
            Margin = new Thickness(0, 8, 0, 0)
        };
        root.Children.Add(_status);
        root.Children.Add(new TextBlock
        {
            Text = "配置文件：" + DotSettings.ConfigFilePath,
            TextWrapping = TextWrapping.Wrap,
            Opacity = 0.5,
            Margin = new Thickness(0, 4, 0, 0)
        });

        Content = new ScrollViewer { Content = root };
    }

    private void Save()
    {
        try
        {
            _draft.MicColor = _micColor.Text ?? "";
            _draft.CamColor = _camColor.Text ?? "";
            _draft.PulseSeconds = (double)(_pulseSeconds.Value ?? 1.6m);
            _draft.IdleRadius = (double)(_idleRadius.Value ?? 3.0m);
            _draft.DotRadius = (double)(_dotRadius.Value ?? 6.5m);
            _draft.PollIntervalMs = (int)(_pollInterval.Value ?? 650m);
            _draft.ShowIcon = _showIcon.IsChecked == true;
            _draft.EnableReminder = _enableReminder.IsChecked == true;
            _draft.ReminderSeconds = (double)(_reminderSeconds.Value ?? 4.0m);

            _draft.Save();
            DotSettings.Reload();
            DeviceDotControl.NotifySettingsChanged();

            _status.Text = "已保存，立即生效。";
            _status.Foreground = Brushes.Green;
        }
        catch (Exception e)
        {
            _status.Text = "保存失败：" + e.Message;
            _status.Foreground = Brushes.Red;
        }
    }

    private void Reset()
    {
        var d = new DotSettings();
        _micColor.Text = d.MicColor;
        _camColor.Text = d.CamColor;
        _pulseSeconds.Value = (decimal)d.PulseSeconds;
        _idleRadius.Value = (decimal)d.IdleRadius;
        _dotRadius.Value = (decimal)d.DotRadius;
        _pollInterval.Value = (decimal)d.PollIntervalMs;
        _showIcon.IsChecked = d.ShowIcon;
        _enableReminder.IsChecked = d.EnableReminder;
        _reminderSeconds.Value = (decimal)d.ReminderSeconds;
        _status.Text = "已载入默认值，点“保存”生效。";
        _status.Foreground = Brushes.Orange;
    }

    private static TextBlock SectionTitle(string text) => new()
    {
        Text = text,
        FontWeight = FontWeight.SemiBold,
        FontSize = 14,
        Margin = new Thickness(0, 8, 0, 0)
    };

    private static DockPanel ColorRow(string label, TextBox box) => Row(label, box);

    private static DockPanel NumberRow(string label, NumericUpDown num) => Row(label, num);

    private static DockPanel CheckRow(string label, CheckBox check)
    {
        var panel = new DockPanel { LastChildFill = true };
        var text = new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center, Width = 190 };
        DockPanel.SetDock(text, Dock.Left);
        panel.Children.Add(text);
        panel.Children.Add(check);
        return panel;
    }

    private static DockPanel Row(string label, Control control)
    {
        var panel = new DockPanel { LastChildFill = true };
        var text = new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center, Width = 190 };
        DockPanel.SetDock(text, Dock.Left);
        panel.Children.Add(text);
        control.VerticalAlignment = VerticalAlignment.Center;
        panel.Children.Add(control);
        return panel;
    }

    private static TextBox NewTextBox(string text) => new() { Text = text, Width = 140, HorizontalAlignment = HorizontalAlignment.Left };

    private static NumericUpDown NewNumber(double value, double min, double max, double step) => new()
    {
        Value = (decimal)value,
        Minimum = (decimal)min,
        Maximum = (decimal)max,
        Increment = (decimal)step,
        Width = 140,
        HorizontalAlignment = HorizontalAlignment.Left
    };
}
