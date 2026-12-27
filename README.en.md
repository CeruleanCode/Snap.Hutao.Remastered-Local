<div align="center">
  <img src="res/HutaoLogo/HutaoRepoBanner.png" alt="Snap Hutao Remastered Banner" width="100%">
</div>

<div align="center">
  <h1>Snap Hutao Remastered · Local Offline Edition</h1>
  <p>A local offline branch of the Hutao toolbox for Windows — removing dependencies on Hutao official servers while keeping the everyday game tools.</p>
</div>

<div align="center">

![Platform](https://img.shields.io/badge/platform-Windows%20x64-0078D4?style=flat-square)
![.NET](https://img.shields.io/badge/.NET-11-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![License](https://img.shields.io/github/license/CeruleanCode/Snap.Hutao.Remastered-Local?style=flat-square)
![Latest Release](https://img.shields.io/github/v/release/CeruleanCode/Snap.Hutao.Remastered-Local?style=flat-square)
![Downloads](https://img.shields.io/github/downloads/CeruleanCode/Snap.Hutao.Remastered-Local/total.svg?style=flat-square)

[中文](README.md) | **English**

</div>

---

## 🏢 About This Project

This project is maintained by the open-source organization **[CeruleanCode](https://github.com/CeruleanCode)** — an open-source organization built on vibe coding. CeruleanCode keeps provenance clear: branches based on upstream projects state their source and contributors, and changes focus on interaction details, platform adaptation and stability.

- **Upstream**: built from the community-archived `upstream-final`, originating from [DGP Studio](https://github.com/DGP-Studio)'s Hutao toolbox (Snap Hutao) and [SnapHutaoRemasteringProject](https://github.com/SnapHutaoRemasteringProject)'s Snap.Hutao.Remastered. Original code, documentation and art assets remain the copyright of their upstream authors. This project follows the [MIT License](LICENSE) and retains upstream copyright notices.
- **Independence**: this is an independent, unofficial branch with no affiliation to the upstream official team or to miHoYo / HoYoverse.
- **Disclaimer**: as with the original project, no guarantee is made regarding the safety, reliability or account security of any feature. Use at your own risk.

## 📖 Introduction

Snap Hutao is an open-source Genshin Impact toolbox under the MIT license, designed for modern Windows to improve the desktop gaming experience. This repository's **Local Offline Edition** keeps that goal while removing dependencies on Hutao official servers, so core features work offline.

### What the Local Offline Edition changes

- Removes / hides dependencies on Hutao official servers: Hutao passport accounts, wish cloud sync, Hutao cloud announcements, guides, statistics upload, online updates, online wallpapers and telemetry.
- Bundles metadata with the application (15 languages); no first-run network fetch is required.
- Keeps the announcement entry on the home page (local / in-game announcements and the event calendar, without Hutao cloud announcements) and keeps the Spiral Abyss / Imaginarium Theater navigation. Those two pages drop Hutao cloud upload and statistics tabs, keeping personal records and official game-record refresh.
- Image sources prefer the official image CDN; when official images are missing, the Enka mirror fills the gap; otherwise a local placeholder is used or the icon is hidden.
- When running elevated, the notification host is created directly with the Explorer token instead of launching `explorer.exe`, avoiding interception by security software while keeping Toast notifications.

## 🚀 Download & Installation

Download the latest version from [GitHub Releases](https://github.com/CeruleanCode/Snap.Hutao.Remastered-Local/releases/latest):

| File | Description |
| --- | --- |
| `Snap.Hutao.Remastered-<version>-Setup.exe` | Inno Setup installer; requires administrator privileges |
| `Snap.Hutao.Remastered-<version>-win-x64-portable.zip` | Portable package: unzip and run `Install.cmd` to install to `%LOCALAPPDATA%\Programs\SnapHutaoRemastered`, or run `Snap.Hutao.Remastered.exe` directly |
| `SHA256SUMS.txt` | SHA-256 checksums of the files above |

- Requirements: Windows 10 19041+ / Windows 11 (x64). The .NET runtime is bundled; no separate installation is needed.
- Installers are currently **unsigned**, so Windows SmartScreen may warn about an unknown publisher; verify against `SHA256SUMS.txt` before allowing it.
- Unzip the portable package to a normal folder before running it. Do not run it directly from a folder carrying the Low integrity label, or you may hit `SQLite Error 8: attempt to write a readonly database`.

## 🗑️ Uninstallation

- Installed version: go to Settings → Apps → Installed apps, find Snap Hutao Remastered and uninstall it (shortcut: `Win+X` opens Installed apps).
- Portable package: run `Uninstall.cmd` in the extracted folder (or `powershell -NoProfile -ExecutionPolicy Bypass -File .\Uninstall.ps1`).

The user data folder `%LOCALAPPDATA%\SnapHutaoRemastered` is kept by default; if it is no longer needed, remove it together with the portable package via `Uninstall.ps1 -PurgeData`. Image caches and similar data are removed on uninstall.

## 🛠️ Build & Local Development

- Toolchain: .NET 11 SDK on Windows x64; the app is a WinUI 3 desktop application (`net11.0-windows10.0.26100.0`, self-contained).
- See [LOCAL-BUILD.md](LOCAL-BUILD.md) (Chinese) for build, deployment and packaging details:
  - Local build: `dotnet build src/Snap.Hutao.Remastered/Snap.Hutao.Remastered/Snap.Hutao.Remastered.csproj -c Release -p:Platform=x64 --no-restore`
  - Build and run directly: `scripts/Deploy-Local.ps1 -Launch` (build output goes to `buildings/` at the repository root, one subfolder per project)
  - Package a release: `scripts/Package-Local.ps1`; output goes to `artifacts/release/` and is copied to the repository root `dist/` (installer, portable ZIP and `SHA256SUMS.txt`).
- Repository layout: `src/Snap.Hutao.Remastered` holds the app and test projects, `src/Snap.Hutao.Plugin.SDK` the plugin SDK, `Installer/` the installer and portable scripts, and `scripts/` the build and release scripts.

## 🔌 Plugin Development

Plugin SDK 2.0 exposes the plugin contract through Windows Runtime interfaces and supports in-process native plugins written in C# Native AOT or C++/WinRT. The repository includes contracts, sample plugins and Visual Studio templates:

- [Plugin SDK README](src/Snap.Hutao.Plugin.SDK/README.md)
- [Sample plugins](src/Snap.Hutao.Plugin.SDK/samples) (C# AOT, C++ compiled, C++ Core)
- [Project templates](src/Snap.Hutao.Plugin.SDK/templates)

## 🧩 Game Content Delivery (Island)

Game injection (UnlockerIsland) and other game content are delivered by [CeruleanCode/Snap.ContentDelivery](https://github.com/CeruleanCode/Snap.ContentDelivery):

- The client reads a per-game-version `manifest.json` from the fixed repository and verifies its ECDSA P-256 signature plus each file's SHA-256 and size before injecting; any verification failure aborts injection.
- The current manifest targets game 7.3.0; for 7.4 and later, check that repository's manifest and updates.
- `Snap.Hutao.Remastered.FullTrust.exe` in the manifest is a third-party binary (source and license in that repository's `THIRD_PARTY_NOTICES.md`) and is not covered by this repository's MIT license.

## 🤝 Contributing & Feedback

- Open an issue: [CeruleanCode/Snap.Hutao.Remastered-Local/issues](https://github.com/CeruleanCode/Snap.Hutao.Remastered-Local/issues)
- Open a pull request: [CeruleanCode/Snap.Hutao.Remastered-Local/pulls](https://github.com/CeruleanCode/Snap.Hutao.Remastered-Local/pulls)
- Before submitting, run a local build and smoke-test with `scripts/Deploy-Local.ps1`.

## 🙏 Credits

- [DGP Studio](https://github.com/DGP-Studio) — original author of the Hutao toolbox
- [SnapHutaoRemasteringProject](https://github.com/SnapHutaoRemasteringProject) — upstream maintainer of Snap.Hutao.Remastered
- [HolographicHat](https://github.com/HolographicHat), [UIGF organization](https://uigf.org), [Scighost/Starward](https://github.com/Scighost/Starward)
- [画画的芦苇](https://space.bilibili.com/274422134) — project icon and banner artwork (copyright DGP Studio; see [res/HutaoLogo/README.md](res/HutaoLogo/README.md))
- The upstream project has received sponsorship and support from Sentry, Crowdin, SignPath and Greptile

## ⚙️ Tech Stack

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
  <p><strong>CeruleanCode</strong> · Making the software you open every day worth opening.</p>
  <p>© 2026 CeruleanCode · Unless otherwise stated, each project is released under the open-source license declared by its repository. This project is based on the upstream Hutao toolbox and follows the <a href="LICENSE">MIT License</a>.</p>
</div>
