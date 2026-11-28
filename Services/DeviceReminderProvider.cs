using System;
using ClassIsland.Core.Abstractions.Services.NotificationProviders;
using ClassIsland.Core.Attributes;
using ClassIsland.Core.Models.Notification;

namespace ClassIslandDeviceDot.Services;

/// <summary>
/// ClassIsland 提醒提供方：设备被占用时弹出提醒。
/// 通过 <see cref="Raise"/> 被指示点控件调用（控件本身由组件 new 出来，
/// 无法直接注入服务，所以用静态桥接）。
/// </summary>
[NotificationProviderInfo(
    "8F3C2A91-6D47-4E0B-9A15-2C7E4F6B8D03",
    "设备占用提醒",
    "\uE412",
    "麦克风或摄像头被占用时弹出提醒，两个同时占用时合并提醒。")]
public sealed class DeviceReminderProvider : NotificationProviderBase
{
    private static DeviceReminderProvider? _instance;

    // 基类构造时默认 autoRegister=true，会自动注册到提醒主机
    public DeviceReminderProvider()
    {
        _instance = this;
    }

    /// <summary>
    /// 控件在状态跳变（空闲→占用）时调用。
    /// mic/cam 为当前占用状态，据此选文案：
    ///   都占用 → "摄像头与麦克风正在占用"
    ///   仅麦克风 → "麦克风正在占用"
    ///   仅摄像头 → "摄像头正在占用"
    /// </summary>
    public static void Raise(bool micBusy, bool camBusy)
    {
        var settings = DotSettings.Current;
        if (!settings.EnableReminder)
        {
            Log("提醒已关闭，跳过");
            return;
        }

        var provider = _instance;
        if (provider is null)
        {
            Log("提醒提供方尚未初始化，跳过");
            return;
        }

        string maskText;
        string bodyText;
        if (micBusy && camBusy)
        {
            maskText = "设备占用提醒";
            bodyText = "摄像头与麦克风正在占用";
        }
        else if (micBusy)
        {
            maskText = "麦克风占用提醒";
            bodyText = "麦克风正在占用";
        }
        else if (camBusy)
        {
            maskText = "摄像头占用提醒";
            bodyText = "摄像头正在占用";
        }
        else
        {
            return;
        }

        var duration = TimeSpan.FromSeconds(Math.Clamp(settings.ReminderSeconds, 1, 30));

        try
        {
            provider.ShowNotification(new NotificationRequest
            {
                MaskContent = NotificationContent.CreateTwoIconsMask(maskText, rightIcon: "\uE412"),
                OverlayContent = NotificationContent.CreateRollingTextContent(bodyText, duration, 1),
                RequestNotificationSettings =
                {
                    IsSettingsEnabled = true,
                    IsSpeechEnabled = false,
                    IsNotificationSoundEnabled = false,
                    IsNotificationEffectEnabled = false,
                    IsNotificationTopmostEnabled = false
                }
            });
            Log("已发出提醒：" + bodyText);
        }
        catch (Exception ex)
        {
            Log("发送提醒失败：" + ex.GetType().Name + " " + ex.Message);
        }
    }

    private static void Log(string message)
    {
        try
        {
            System.IO.File.AppendAllText(
                System.IO.Path.Combine(System.IO.Path.GetTempPath(), "classisland-device-dot.log"),
                DateTime.Now.ToString("HH:mm:ss.fff") + " " + message + Environment.NewLine);
        }
        catch
        {
            // 日志失败绝不影响提醒
        }
    }
}
