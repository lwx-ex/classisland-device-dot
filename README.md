# 设备占用指示点

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

给 [ClassIsland](https://classisland.tech/) 主界面加一个小指示器：**橙点 = 麦克风，绿点 = 摄像头**。

![预览](preview.png)

- 平时不占用时，什么都不显示；
- 一旦有程序开始用麦克风或摄像头，对应那个点弹出放大成彩色大圆点，带黑色图标；
- 弹一下之后缩回成不带图标的小圆点，表示设备仍在占用中；
- 设备释放后，小圆点也一起消失。

两个设备互不干扰，各自独立显示状态。

设备被占用时还会弹出 ClassIsland 提醒：

- 只有麦克风占用 → 「麦克风正在占用」
- 只有摄像头占用 → 「摄像头正在占用」
- 两个同时占用 → 合并为一条「摄像头与麦克风正在占用」

提醒只在设备从空闲变为占用时触发一次，不会反复打扰。首次使用需在【应用设置】→【提醒】里
把「设备占用提醒」设为启用（ClassIsland 默认关闭新提醒提供方）。

## 它怎么知道设备被占用了

两个数据源互相补位，都不需要驱动、注入或管理员权限：

1. **Windows 隐私记录（ConsentStore）** —— 和任务栏"摄像头正在使用"图标同一个数据源，判定与系统一致：

   ```
   HKCU\SOFTWARE\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\
       {microphone|webcam}\...\LastUsedTimeStart / LastUsedTimeStop
   ```

2. **Windows Camera Frame Server 服务** —— 相机开流时该服务必然 RUNNING。
   某些 Win11（含 Dev 预览版）相机不写隐私记录，就靠它兜底。

为了避免程序崩溃后残留的"伪占用"，还做了两道保险：

1. `LastUsedTimeStart` 超过 24 小时的一律忽略；
2. 5 分钟内的新鲜记录直接信任，陈旧记录才用 exe 是否还在运行去验活。

## 安装

1. 从 Releases 下载对应版本的 `.cipx`；
2. 打开 ClassIsland →【应用设置】→【插件】→ 从文件安装；
   （找不到入口的话，把 `.cipx` 解压成同名文件夹，放到 `<ClassIsland 安装目录>\data\Plugins\`）
3. 重启 ClassIsland；
4. 【应用设置】→【组件】，把「设备占用指示」拖到主界面上即可。

### 一个包通吃

从 v1.1.0 起只出一个 `.cipx`，同时支持：

| ClassIsland | 运行时 | 状态 |
|---|---|---|
| 2.1.2.0 技术预览版（2.2 Misha DP3） | .NET 10 / Avalonia 12 | 已实测加载 ✅ |
| 2.1.0.1 稳定版 | .NET 8 / Avalonia 11 | 已实测加载 ✅ |

插件用 .NET 8 目标编译，靠 .NET 向前兼容在两个版本上都能加载，不用再纠结选哪个包。旧版 `ClassIslandDeviceDot_net8_OLD.cipx` 可忽略。

### 设置

装好后，在【应用设置】侧边栏会出现「设备占用指示点」页面，可以调整：

- 麦克风 / 摄像头圆点颜色
- 弹出动画时长、大小圆点半径
- 是否显示设备图标
- 占用检测间隔
- 是否弹出占用提醒、提醒显示时长

改动保存后立即生效，配置存在插件目录的 `settings.json`。

## 从源码构建

见 [BUILD.md](BUILD.md)：准备引用 dll + 双击 `build.bat` 一步打包。
插件必须引用目标 ClassIsland 自带的 dll，不能用 NuGet SDK 包编译。

## 兼容性

- ClassIsland 2.1.0.1（稳定版）/ 2.1.2.0（技术预览版）
- Windows 10 1903 及以上 / Windows 11

## 许可

[MIT](LICENSE) © 2026 lwx-ex
