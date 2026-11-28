# 从源码构建

插件必须引用 **目标 ClassIsland 本体自带的 dll**，不能用 NuGet 上的插件 SDK 包编译
（NuGet 包版本与真机脱节，装到真机会报 `FileNotFoundException`）。所以构建前要先准备 dll。

从 v1.1.0 起，**只打一个包，同时兼容 2.1.0.1 稳定版和 2.1.2.0 预览版**：
用 `net8.0-windows` + 稳定版（2.1.0.1）的 dll 引用编译，靠 .NET 向前兼容在 net10 预览版上也能加载（已实测）。

## 1. 准备环境

- **.NET SDK**：需要 .NET 8 SDK（或更高，高版本 SDK 也能编译 net8 目标）。
- **Python 3**：只用来把编译结果打成 `.cipx`（`pack.py`）。

## 2. 准备引用 dll

在 **ClassIsland 2.1.0.1 稳定版安装目录**里，找到下面 4 个文件，拷到本目录的
`ref\ClassIsland\`（该目录已在 `.gitignore` 里，不会上传）：

- `ClassIsland.Core.dll`（版本 2.1.0.1）
- `Microsoft.Extensions.Hosting.Abstractions.dll`（8.0.0.0）
- `Microsoft.Extensions.DependencyInjection.Abstractions.dll`（10.0.0.0）
- `CommunityToolkit.Mvvm.dll`

目标框架与依赖版本（已固定在 csproj，无需改）：

| 项 | 值 |
|---|---|
| TargetFramework | `net8.0-windows` |
| Avalonia | 11.3.17（ExcludeAssets=runtime，用本体自带的） |
| 引用 dll 来源 | ClassIsland 2.1.0.1 稳定版 |

## 3. 编译打包

双击 `build.bat`：它会检查目标框架 → `dotnet build -c Release` → `python pack.py`，
产物在 `cipx\ClassIslandDeviceDot.cipx`。这一个包装到 2.1.0.1 和 2.1.2.0 上都能用。

也可以手动指定 dll 目录（不建 `ref` 时用这个）：

```
dotnet build -c Release -p:ClassIslandDir="D:\ClassIsland\app-2.1.0.1-0"
python pack.py
```

## 4. 兼容性说明

插件用低版本（net8 / Avalonia 11 / Core 2.1.0.1）引用编译，在两个版本上的加载都已实测：

- 2.1.0.1 稳定版：程序集版本完全匹配。
- 2.1.2.0 预览版（net10 / Avalonia 12 / Core 2.1.2.0）：.NET 运行时向前兼容加载高版本程序集，日志确认插件成功加载。

如果未来 ClassIsland 出现破坏性 API 变更导致不兼容，再拆成两个目标框架分别编译。
