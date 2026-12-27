<div align="center">
  <img src="res/HutaoLogo/HutaoRepoBanner.png" alt="Snap Hutao Remastered Banner" width="100%">
</div>

<div align="center">
  <h1>Snap Hutao Remastered · 本地离线版</h1>
  <p>面向 Windows 的胡桃工具箱本地离线分支 —— 移除对胡桃官方服务器的依赖，保留常用的游戏工具。</p>
</div>

<div align="center">

![Platform](https://img.shields.io/badge/platform-Windows%20x64-0078D4?style=flat-square)
![.NET](https://img.shields.io/badge/.NET-11-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![License](https://img.shields.io/github/license/CeruleanCode/Snap.Hutao.Remastered-Local?style=flat-square&label=%E8%AE%B8%E5%8F%AF%E8%AF%81)
![Latest Release](https://img.shields.io/github/v/release/CeruleanCode/Snap.Hutao.Remastered-Local?style=flat-square&label=%E6%9C%80%E6%96%B0%E7%89%88%E6%9C%AC)
![Downloads](https://img.shields.io/github/downloads/CeruleanCode/Snap.Hutao.Remastered-Local/total.svg?style=flat-square&label=%E4%B8%8B%E8%BD%BD%E9%87%8F)

**中文** | [English](README.en.md)

</div>

---

## 🏢 关于本项目

本项目由开源组织 **[CeruleanCode](https://github.com/CeruleanCode)** 维护。CeruleanCode 是一个以氛围编程（Vibe Coding）为方法的开源组织，坚持「来源写清楚」：基于上游的分支会明确标注来源与贡献者，改动集中在交互细节、平台适配与稳定性。

- **上游来源**：本仓库基于社区归档的 `upstream-final` 构建，源自 [DGP Studio](https://github.com/DGP-Studio) 的胡桃工具箱（Snap Hutao）与 [SnapHutaoRemasteringProject](https://github.com/SnapHutaoRemasteringProject) 的 Snap.Hutao.Remastered。原始代码、文档与美术资源的版权归上游作者所有，本项目遵循 [MIT 许可证](LICENSE) 并保留上游版权声明。
- **独立性**：本项目是独立的非官方分支，与上游官方团队、米哈游 / HoYoverse 均无关联。
- **免责声明**：与原项目一样，本项目不对功能的安全性、可靠性或账号安全作任何保证，使用风险由使用者自行承担。

## 📖 简介

胡桃工具箱是一款以 MIT 协议开源的原神工具箱，专为现代 Windows 平台设计，旨在改善桌面端玩家的游戏体验。本仓库的**本地离线版**在保留这一目标的前提下，移除了对胡桃官方服务器的依赖，核心功能可离线使用。

### 本地离线版做了什么

- 移除 / 隐藏对胡桃官方服务器的依赖：胡桃通行证账号、祈愿云同步、胡桃云公告、攻略、统计上传、在线更新、在线壁纸、遥测等。
- 元数据随程序内置（15 种语言），无需首次联网拉取。
- 首页保留公告入口（本地 / 游戏内公告与活动日历，不含胡桃云公告），并保留「深渊」「剧诗」导航；这两个页面移除了胡桃云上传与统计页签，保留个人记录与官方游戏记录刷新。
- 图片源改为官方图片 CDN 优先，官方缺失时使用 Enka 镜像补缺，仍无图时使用本地占位图或隐藏图标。
- 提升权限运行时，通知宿主改为直接以资源管理器令牌创建，不再启动 `explorer.exe`，避免被安全软件拦截；Toast 通知功能保留。

## 🚀 下载与安装

从 [GitHub Releases](https://github.com/CeruleanCode/Snap.Hutao.Remastered-Local/releases/latest) 下载最新版本：

| 文件 | 说明 |
| --- | --- |
| `Snap.Hutao.Remastered-<版本>-Setup.exe` | Inno Setup 安装程序，安装需要管理员权限 |
| `Snap.Hutao.Remastered-<版本>-win-x64-portable.zip` | 免安装包：解压后运行 `Install.cmd` 安装到 `%LOCALAPPDATA%\Programs\SnapHutaoRemastered`，或直接运行 `Snap.Hutao.Remastered.exe` |
| `SHA256SUMS.txt` | 上述文件的 SHA-256 校验和 |

- 系统要求：Windows 10 19041 及以上 / Windows 11（x64）。程序自带 .NET 运行时，无需另装。
- 当前安装包**未进行代码签名**，Windows SmartScreen 可能提示“未知发布者”，请核对 `SHA256SUMS.txt` 后放行。
- 免安装包建议解压到普通目录再运行；请勿直接放在带 Low 完整性标签的目录，否则可能遇到 `SQLite Error 8: attempt to write a readonly database`。

## 🗑️ 卸载

- 安装版：前往「设置 → 应用 → 安装的应用」，找到 Snap Hutao Remastered 卸载（快捷键 `Win+X` 打开「安装的应用」）。
- 免安装包：运行解压目录中的 `Uninstall.cmd`（或 `powershell -NoProfile -ExecutionPolicy Bypass -File .\Uninstall.ps1`）。

用户数据目录 `%LOCALAPPDATA%\SnapHutaoRemastered` 默认保留；如确认不再需要，可在卸载免安装包时使用 `Uninstall.ps1 -PurgeData` 一并删除。图片缓存等数据随卸载自动删除。

## 🛠️ 构建与本地开发

- 构建环境：.NET 11 SDK、Windows x64；项目为 WinUI 3 桌面应用（`net11.0-windows10.0.26100.0`，自包含）。
- 构建、部署与打包说明见 [LOCAL-BUILD.md](LOCAL-BUILD.md)：
  - 本地构建：`dotnet build src/Snap.Hutao.Remastered/Snap.Hutao.Remastered/Snap.Hutao.Remastered.csproj -c Release -p:Platform=x64 --no-restore`
  - 构建并直接运行：`scripts/Deploy-Local.ps1 -Launch`（构建输出在仓库根目录 `buildings/`，每个项目一个子目录）
  - 打包发版：`scripts/Package-Local.ps1`，产物输出到 `artifacts/release/`，并同时复制一份到仓库根目录 `dist/`（安装程序、免安装 ZIP 与 `SHA256SUMS.txt`）。
- 仓库结构：`src/Snap.Hutao.Remastered` 为主程序与测试工程，`src/Snap.Hutao.Plugin.SDK` 为插件 SDK，`Installer/` 为安装器与免安装包脚本，`scripts/` 为构建与发版脚本。

## 🔌 插件开发

插件 SDK 2.0 通过 Windows Runtime 接口暴露插件契约，支持 C# Native AOT 与 C++/WinRT 编写的进程内原生插件，仓库内包含契约定义、示例插件与 Visual Studio 项目模板：

- [插件 SDK 说明](src/Snap.Hutao.Plugin.SDK/README.md)
- [示例插件](src/Snap.Hutao.Plugin.SDK/samples)（C# AOT、C++ 编译、C++ Core）
- [项目模板](src/Snap.Hutao.Plugin.SDK/templates)

## 🧩 游戏内容分发（Island）

游戏注入（UnlockerIsland）等游戏内容由 [CeruleanCode/Snap.ContentDelivery](https://github.com/CeruleanCode/Snap.ContentDelivery) 分发：

- 客户端从固定仓库读取按游戏版本维护的 `manifest.json`，校验 ECDSA P-256 签名及文件的 SHA-256 与大小后才注入；校验失败不会注入。
- 当前清单面向游戏 7.3.0；7.4 及之后的适配情况以该仓库的清单与更新为准。
- 清单中的 `Snap.Hutao.Remastered.FullTrust.exe` 为第三方二进制（来源与许可见该仓库的 `THIRD_PARTY_NOTICES.md`），不适用本仓库的 MIT 许可。

## 🤝 贡献与反馈

- 提交 Issue：[CeruleanCode/Snap.Hutao.Remastered-Local/issues](https://github.com/CeruleanCode/Snap.Hutao.Remastered-Local/issues)
- 提交 Pull Request：[CeruleanCode/Snap.Hutao.Remastered-Local/pulls](https://github.com/CeruleanCode/Snap.Hutao.Remastered-Local/pulls)
- 提交前建议先运行一次本地构建与 `scripts/Deploy-Local.ps1` 冒烟验证。

## 🙏 致谢

- [DGP Studio](https://github.com/DGP-Studio) —— 胡桃工具箱原作者
- [SnapHutaoRemasteringProject](https://github.com/SnapHutaoRemasteringProject) —— Snap.Hutao.Remastered 上游维护方
- [HolographicHat](https://github.com/HolographicHat)、[UIGF organization](https://uigf.org)、[Scighost/Starward](https://github.com/Scighost/Starward)
- [画画的芦苇](https://space.bilibili.com/274422134) —— 项目图标与横幅绘制（版权归 DGP Studio，详见 [res/HutaoLogo/README.md](res/HutaoLogo/README.md)）
- 上游项目曾获 Sentry、Crowdin、SignPath、Greptile 等赞助与支持

## ⚙️ 使用的技术栈

- [CommunityToolkit/dotnet](https://github.com/CommunityToolkit/dotnet)
- [CommunityToolkit/Labs-Windows](https://github.com/CommunityToolkit/Labs-Windows)
- [CommunityToolkit/Windows](https://github.com/CommunityToolkit/Windows)
- [dotnet/efcore](https://github.com/dotnet/efcore)
- [dotnet/runtime](https://github.com/dotnet/runtime)
- [ghost1372/DevWinUI](https://github.com/ghost1372/DevWinUI)
- [microsoft/vs-validation](https://github.com/microsoft/vs-validation)
- [microsoft/WindowsAppSDK](https://github.com/microsoft/WindowsAppSDK)
- [microsoft/microsoft-ui-xaml](https://github.com/microsoft/microsoft-ui-xaml)
- [quartznet/quartznet](https://github.com/quartznet/quartznet)

## ⭐ Star History

<a href="https://www.star-history.com/?repos=CeruleanCode%2FSnap.Hutao.Remastered-Local&type=date&legend=top-left">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="https://api.star-history.com/chart?repos=CeruleanCode/Snap.Hutao.Remastered-Local&type=date&theme=dark&legend=top-left" />
    <source media="(prefers-color-scheme: light)" srcset="https://api.star-history.com/chart?repos=CeruleanCode/Snap.Hutao.Remastered-Local&type=date&legend=top-left" />
    <img alt="Star History Chart" src="https://api.star-history.com/chart?repos=CeruleanCode/Snap.Hutao.Remastered-Local&type=date&legend=top-left" />
  </picture>
</a>

---

<div align="center">
  <p><strong>CeruleanCode</strong> · 把每天打开的软件，做到不将就。</p>
  <p>© 2026 CeruleanCode · 除特别说明外，各项目按其仓库声明的开源许可发布。本项目基于上游胡桃工具箱，遵循 <a href="LICENSE">MIT 许可证</a>。</p>
</div>
