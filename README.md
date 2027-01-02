<div align="center">
  <img src="res/HutaoLogo/HutaoRepoBanner.png" alt="Snap Hutao Remastered Banner" width="100%">
</div>

<div align="center">
  <h1>Snap Hutao Remastered · 本地离线版</h1>
  <p>面向 Windows 的胡桃工具箱本地离线分支 —— 移除对胡桃官方服务器的依赖，保留常用的游戏工具。</p>

![Platform](https://img.shields.io/badge/platform-Windows%20x64-0078D4?style=flat-square)
![License](https://img.shields.io/github/license/CeruleanCode/Snap.Hutao.Remastered-Local?style=flat-square&label=%E8%AE%B8%E5%8F%AF%E8%AF%81)
![Latest Release](https://img.shields.io/github/v/release/CeruleanCode/Snap.Hutao.Remastered-Local?style=flat-square&label=%E6%9C%80%E6%96%B0%E7%89%88%E6%9C%AC)

**中文** | [English](README.en.md)
</div>

---

## 简介

胡桃工具箱（Snap Hutao）是一款以 MIT 协议开源的 Windows 游戏工具箱。本项目是由 [CeruleanCode](https://github.com/CeruleanCode) 维护的**本地离线版**：移除对胡桃官方服务器的依赖，保留常用的游戏工具，核心功能可离线使用。

- **来源**：基于社区归档 `upstream-final`，源自 [DGP Studio](https://github.com/DGP-Studio) 的胡桃工具箱与 [SnapHutaoRemasteringProject](https://github.com/SnapHutaoRemasteringProject) 的 Snap.Hutao.Remastered，遵循 [MIT 许可证](LICENSE)。
- **独立性**：本项目是独立的非官方分支，与上游官方团队及米哈游 / HoYoverse 均无关联。
- **免责声明**：不对功能的安全性、可靠性或账号安全作任何保证，使用风险由使用者自行承担。

### 本地离线版的特点

- 移除 / 隐藏对胡桃官方服务器的依赖：通行证账号、祈愿云同步、胡桃云公告、攻略、统计上传、在线更新、在线壁纸、遥测等。
- 元数据随程序内置（15 种语言），无需首次联网拉取。
- 图片优先使用官方 CDN，缺失时由 Enka 镜像补缺，仍无图时使用本地占位图。
- 保留 Toast 通知、公告入口，以及「深渊」「剧诗」的个人记录与官方游戏记录刷新。

## 下载与安装

从 [GitHub Releases](https://github.com/CeruleanCode/Snap.Hutao.Remastered-Local/releases/latest) 下载最新版本：

| 文件 | 说明 |
| --- | --- |
| `Snap.Hutao.Remastered-<版本>-Setup.exe` | Inno Setup 安装程序，安装需要管理员权限 |
| `SHA256SUMS.txt` | 上述文件的 SHA-256 校验和 |

- 系统要求：Windows 10 19041 及以上 / Windows 11（x64）。程序自带 .NET 运行时，无需另装。
- 安装包**未进行代码签名**，Windows SmartScreen 可能提示“未知发布者”，请核对校验和后放行。

## 卸载

在「设置 → 应用 → 安装的应用」中找到 Snap Hutao Remastered 并卸载。卸载时会询问是否同时删除用户数据和缓存；选择「是」将删除 `%LOCALAPPDATA%\SnapHutaoRemastered`，选择「否」则保留。

## 构建

需要 .NET 11 SDK（Windows x64），详细说明见 [LOCAL-BUILD.md](LOCAL-BUILD.md)。

- 本地构建：`dotnet build src/Snap.Hutao.Remastered/Snap.Hutao.Remastered/Snap.Hutao.Remastered.csproj -c Release -p:Platform=x64 --no-restore`
- 运行与打包：`scripts/Deploy-Local.ps1 -Launch`、`scripts/Package-Local.ps1`

插件开发见 [插件 SDK 说明](src/Snap.Hutao.Plugin.SDK/README.md)（含[示例插件](src/Snap.Hutao.Plugin.SDK/samples)与[项目模板](src/Snap.Hutao.Plugin.SDK/templates)）。

## 反馈与致谢

问题与建议请提交至 [Issues](https://github.com/CeruleanCode/Snap.Hutao.Remastered-Local/issues)。感谢 [DGP Studio](https://github.com/DGP-Studio)、[SnapHutaoRemasteringProject](https://github.com/SnapHutaoRemasteringProject) 及所有上游贡献者。

---

<div align="center">
  <p><strong>CeruleanCode</strong> · 把每天打开的软件，做到不将就。</p>
  <p>本项目基于上游胡桃工具箱，遵循 <a href="LICENSE">MIT 许可证</a>。</p>
</div>
