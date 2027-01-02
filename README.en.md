<div align="center">
  <img src="res/HutaoLogo/HutaoRepoBanner.png" alt="Snap Hutao Remastered Banner" width="100%">
</div>

<div align="center">
  <h1>Snap Hutao Remastered · Local Offline Edition</h1>
  <p>A local offline branch of the Hutao toolbox for Windows — no Hutao official servers, everyday game tools kept.</p>

![Platform](https://img.shields.io/badge/platform-Windows%20x64-0078D4?style=flat-square)
![License](https://img.shields.io/github/license/CeruleanCode/Snap.Hutao.Remastered-Local?style=flat-square)
![Latest Release](https://img.shields.io/github/v/release/CeruleanCode/Snap.Hutao.Remastered-Local?style=flat-square)

[中文](README.md) | **English**
</div>

---

## About

Snap Hutao is an open-source (MIT) Windows game toolbox. This repository is the **Local Offline Edition** maintained by [CeruleanCode](https://github.com/CeruleanCode): it removes dependencies on Hutao official servers and keeps the common game tools working offline.

- **Upstream**: based on the community-archived `upstream-final`, from [DGP Studio](https://github.com/DGP-Studio)'s Snap Hutao and [SnapHutaoRemasteringProject](https://github.com/SnapHutaoRemasteringProject)'s Snap.Hutao.Remastered, under the [MIT License](LICENSE).
- **Independence**: an unofficial branch with no affiliation to the upstream team or to miHoYo / HoYoverse.
- **Disclaimer**: no guarantee is made regarding safety, reliability or account security; use at your own risk.

### What's different in the Local Offline Edition

- Removes / hides Hutao server dependencies: passport accounts, wish cloud sync, Hutao cloud announcements, guides, statistics upload, online updates, wallpapers and telemetry.
- Bundles metadata (15 languages); no first-run network fetch.
- Prefers the official image CDN, falls back to the Enka mirror, then a local placeholder.
- Keeps Toast notifications, the announcement entry, and personal / official game records on the Spiral Abyss and Imaginarium Theater pages.

## Download & Installation

Download the latest release from [GitHub Releases](https://github.com/CeruleanCode/Snap.Hutao.Remastered-Local/releases/latest):

| File | Description |
| --- | --- |
| `Snap.Hutao.Remastered-<version>-Setup.exe` | Inno Setup installer; requires administrator privileges |
| `SHA256SUMS.txt` | SHA-256 checksums of the files above |

- Requirements: Windows 10 19041+ / Windows 11 (x64). The .NET runtime is bundled.
- Installers are **unsigned**, so Windows SmartScreen may warn about an unknown publisher; verify against `SHA256SUMS.txt`.

## Uninstallation

Go to Settings → Apps → Installed apps and uninstall Snap Hutao Remastered. Uninstall asks whether to remove user data and cache (`%LOCALAPPDATA%\SnapHutaoRemastered`).

## Build

Requires the .NET 11 SDK on Windows x64; see [LOCAL-BUILD.md](LOCAL-BUILD.md) (Chinese) for details.

- Local build: `dotnet build src/Snap.Hutao.Remastered/Snap.Hutao.Remastered/Snap.Hutao.Remastered.csproj -c Release -p:Platform=x64 --no-restore`
- Run and package: `scripts/Deploy-Local.ps1 -Launch`, `scripts/Package-Local.ps1`

For plugin development see the [Plugin SDK README](src/Snap.Hutao.Plugin.SDK/README.md) ([samples](src/Snap.Hutao.Plugin.SDK/samples), [templates](src/Snap.Hutao.Plugin.SDK/templates)).

## Feedback & Credits

Issues and suggestions: [Issues](https://github.com/CeruleanCode/Snap.Hutao.Remastered-Local/issues). Thanks to [DGP Studio](https://github.com/DGP-Studio), [SnapHutaoRemasteringProject](https://github.com/SnapHutaoRemasteringProject) and all upstream contributors.

---

<div align="center">
  <p><strong>CeruleanCode</strong></p>
  <p>Based on upstream Hutao toolbox, under the <a href="LICENSE">MIT License</a>.</p>
</div>
