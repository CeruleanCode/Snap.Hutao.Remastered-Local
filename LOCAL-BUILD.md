# 本地离线版构建与运行说明

本目录是基于社区归档 upstream-final 的本地离线版，已移除/隐藏胡桃官方服务器依赖（账号、祈愿云、公告、攻略、统计上传、更新、在线壁纸/图片、遥测等），本地元数据位于 `Resource/Snap.Metadata/Genshin`（15 种语言）。

## 构建

```powershell
dotnet build src/Snap.Hutao.Remastered/Snap.Hutao.Remastered/Snap.Hutao.Remastered.csproj -c Release -p:Platform=x64 --no-restore
```

## 运行（必须部署到工作区之外）

`H:\mycode` 带有 Windows Low 完整性标签。直接运行 `bin` 下的 exe 会得到 Low 完整性进程，无法写入默认数据目录 `%LOCALAPPDATA%\SnapHutaoRemastered\Userdata.db`（Medium），首次写库（例如通过 `hutao://launch` 快捷方式启动游戏）会报 `SQLite Error 8: 'attempt to write a readonly database'`。

因此请用脚本部署后再运行：

```powershell
powershell -ExecutionPolicy Bypass -File scripts/Deploy-Local.ps1 -Launch
```

脚本会重新构建（可用 `-NoBuild` 跳过），并复制 Release 输出到 `%LOCALAPPDATA%\Programs\SnapHutaoRemastered`。从该位置启动后，程序会自动把 `hutao://` 协议和开始菜单快捷方式指向这个 Medium 完整性的 exe。

## Island 内容分发

- 仓库：https://github.com/CeruleanCode/Snap.ContentDelivery
- 客户端固定该仓库，按游戏版本读取 `manifest.json`，验证 ECDSA P-256 签名（内嵌公钥）以及 FullTrust / UnlockerIsland DLL 的 SHA-256 与大小后才注入；校验失败不会注入。
- 仓库内含 `FullTrust.exe`（来源 zh8416/Snap.ContentDelivery 提交 d4dbbe89，无公开源码，见 THIRD_PARTY_NOTICES.md）与 7.3.0 UnlockerIsland DLL（zh8416 CI artifact 17685536703，源码提交 e25782b65fb492e05e143e881cb5254a5541d2ef）。

## 发版（打包）

```powershell
powershell -ExecutionPolicy Bypass -File scripts/Package-Local.ps1
```

- 版本号默认读取 `Package.appxmanifest` 的 `Identity Version`（当前 2.1.1.0），可用 `-Version` 覆盖。
- 产物输出到 `artifacts\release\`（已 gitignore），并同时复制一份到仓库根目录的 `dist\`（同样已 gitignore，作为对外分发的安装包存放处）：
  - `Snap.Hutao.Remastered-<版本>-Setup.exe`：Inno Setup 安装程序（需本机有 Inno Setup 6/7 的 `ISCC.exe`；未做代码签名，安装需要管理员权限）。
  - `Snap.Hutao.Remastered-<版本>-win-x64-portable.zip`：免安装包。解压后运行 `Install.cmd` 安装到 `%LOCALAPPDATA%\Programs\SnapHutaoRemastered`（创建快捷方式并注册 `hutao://`），或直接运行 `Snap.Hutao.Remastered.exe`。
  - `SHA256SUMS.txt`：两个产物的 SHA-256 校验和。以上三个文件在 `artifacts\release\` 与 `dist\` 各有一份。
- `-SkipBuild` 复用已有 Release 输出；`-NoInstaller` 只生成免安装包；`-NoPortable` 只生成安装程序。
- 发布到私有仓：`git tag v<版本>`、`git push origin v<版本>`，再用 `gh release create v<版本> dist\* --title "胡桃工具箱 <版本>（本地离线版）" --notes-file <说明文件>`。
