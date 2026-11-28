using ClassIsland.Core.Abstractions;
using ClassIsland.Core.Attributes;
using ClassIsland.Core.Extensions.Registry;
using ClassIslandDeviceDot.Services;
using ClassIslandDeviceDot.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ClassIslandDeviceDot;

[PluginEntrance]
public class Plugin : PluginBase
{
    public override void Initialize(HostBuilderContext context, IServiceCollection services)
    {
        services.AddComponent<DeviceDotComponent>();
        // 侧边栏【应用设置】里的设置页
        services.AddSettingsPage<SettingsPage>();
        // 设备占用提醒（ClassIsland 提醒主机）
        services.AddNotificationProvider<DeviceReminderProvider>();
    }
}
