Snap.Hutao.Remastered-Local 本会话修改记录（新会话交接文档）
==============================================================
生成时间：2026-12-26 23:30（Asia/Shanghai）
仓库：H:/mycode/Snap.Hutao.Remastered-Local
远程：https://github.com/CeruleanCode/Snap.Hutao.Remastered-Local.git（分支 main）
git 身份：having5548 <125118486+having5548@users.noreply.github.com>；core.autocrlf=false（写文件注意保留原换行风格）
当前 HEAD：9e1ef56（docs: rewrite README...），已推送 origin/main，工作区干净。
本文件是未跟踪的会话笔记，不入库、不提交。

一、360 误报修复：提升权限下的通知宿主不再启动 explorer.exe
------------------------------------------------------------
背景与根因：
  360 安全大脑拦截提示「有程序试图利用系统资源管理器(explorer.exe)入侵」，风险程序是 Snap.Hutao.Remastered.exe。
  全项目唯一启动 explorer.exe 的位置：src/Snap.Hutao.Remastered/Snap.Hutao.Remastered/Core/LifeCycle/InterProcess/ToastNotificationHostClient.cs（原 196-201 行附近）。
  原实现 TryStartHost：在 %TEMP% 创建临时快捷方式 SnapHutaoToastHost.<pid>.lnk（FileSystem.CreateLink，参数 --toast-host <pid> "<PrivateNamedPipe.ActivationName>"），再用 explorer.exe 打开该快捷方式以拉起通知宿主进程。
  之所以绕道 explorer：提升（管理员）进程不能直接注册 AppUserModelId 的 AppNotification，需要普通用户令牌的宿主进程来发 toast。
  实测确认：宿主进程 PID 20732 的 ParentProcessId = explorer 的 PID，360 拦截对象就是这条链。app 进程 PID 8668 为提升进程（AutoRestartAsAdmin 生效）。

实现方式（提交 e65901c "fix: start toast host without launching explorer.exe"，2 files, +97/-33）：
  改用 Win32 API 直接以 explorer 的令牌创建宿主进程：
    GetShellWindow() 拿到 explorer 窗口句柄 → GetWindowThreadProcessId 拿 PID → OpenProcess + OpenProcessToken 拿 explorer 主令牌 → DuplicateTokenEx 复制为 Primary 令牌 → CreateProcessWithTokenW 用该令牌直接创建宿主进程（普通用户完整性，可注册 toast）。
  NativeMethods.txt 新增：CreateProcessWithTokenW、DuplicateTokenEx、GetShellWindow（保持 sorted；清理该文件会破坏 CsWin32 依赖类型导致构建失败，勿乱删）。
  临时快捷方式（.lnk）逻辑全部删除。管道/激活名不变：Snap.Hutao.Remastered.Startup-<用户SID>。
  调用注意：primaryToken 转 (nint)；PROCESS_CREATION_FLAGS 是仓库自定义 uint 枚举（Snap.Hutao.Remastered.Win32.System.Threading）；CREATE_PROCESS_LOGON_FLAGS 是 CsWin32 枚举，均需转 uint。

验证情况：
  非提升探针 artifacts/toast-pinvoke-probe.ps1 确认 P/Invoke 绑定正确：GetShellWindow 返回有效句柄、OpenProcess/OpenProcessToken/DuplicateTokenEx 全部成功；普通令牌调 CreateProcessWithTokenW 返回 1314 ERROR_PRIVILEGE_NOT_HELD（普通令牌缺 SeImpersonatePrivilege，符合预期——提升后的 app 进程才有该特权）。
  提升实例的端到端验证未做（弹 UAC 需用户确认，当时未批准）。360 是否仍误报、toast 是否正常显示，待用户实测。
  新构建已复制到 %LOCALAPPDATA%SnapHutaoRemastered-Testapp-toastfix（exe mtime 2026-12-26 20:49:33，3473 文件）；测试前需先退出旧实例。旧测试实例（app PID 8668 旧构建 + host PID 20732）当时仍在运行（提升进程，Stop-Process 会被拒绝）。

构建备忘：
  构建命令：dotnet build -c Release -p:Platform=x64 --no-restore -nodeReuse:false（在仓库 src/Snap.Hutao.Remastered/Snap.Hutao.Remastered 下）。
  构建必须纯后台无窗口方式运行。win_bash 里不要用 timeout 命令（会命中 Windows 的 timeout.exe）。
  构建失败时出现约 200 条 WMC9999/WMC0001 是级联假象，看第一条真实错误。

二、打包发版 v2.1.1.0 + dist 输出目录
------------------------------------------------------------
需求（用户）：打包发版；在项目文件夹下新建 dist 文件夹，今后输出的安装包都复制一份到 dist。

实现（提交 0f121a8 "build: copy release installers to dist and bump version to 2.1.1.0"）：
  scripts/Package-Local.ps1：产物除输出到 artifacts/release/（gitignore）外，同时复制一份到仓库根 dist/（.gitignore:457 /dist/ 规则）。
  src/Snap.Hutao.Remastered/Snap.Hutao.Remastered/Package.appxmanifest 的 Identity Version 升到 2.1.1.0（打包脚本默认读取该版本，可用 -Version 覆盖；注意 Installer/installer.iss 里还有个默认 1.19.4.0，脚本会传 /dMyAppVersion 覆盖，无需改它）。
  LOCAL-BUILD.md 更新了发版说明。

产物（artifacts/release 与 dist 各一份且一致）：
  Snap.Hutao.Remastered-2.1.1.0-Setup.exe           166,917,702 B  sha256 f6e644a7…
  Snap.Hutao.Remastered-2.1.1.0-win-x64-portable.zip 249,050,043 B  sha256 9020a5c5…
  SHA256SUMS.txt                                    225 B

发布：tag v2.1.1.0 已推 origin；GitHub Release 已创建（标题「胡桃工具箱 2.1.1.0（本地离线版）」，gh release create v2.1.1.0 dist/* --notes-file）。Release assets 即上述三个文件。
发版流程参考：powershell -ExecutionPolicy Bypass -File scripts/Package-Local.ps1 → git tag v<版本> → git push origin main 与 v<版本> → gh release create v<版本> dist/*。

三、README 重写 + 新增 README.en.md（提交 9e1ef56）
------------------------------------------------------------
需求（用户）：重写 README 指向本仓库，添加本组织（CeruleanCode）相关声明，修复 README 中无法显示的文本；GitHub README.md 用中文，英文放 README.en.md。

旧 README 的问题（全部修复）：
  1. banner 用 https://static.snaphutaorp.org/HutaoBanner.png，该域名无法访问（curl 000）→ 改为仓库内相对路径 res/HutaoLogo/HutaoRepoBanner.png（1280x640，已入库）。
  2. 三处 <b>…</sub> 标签错配 → 重写为徽章行。
  3. 徽章与链接指向上游 SnapHutaoRemasteringProject/Snap.Hutao.Remastered，该仓库已 404（徽章无法显示）→ 全部改指本仓库 CeruleanCode/Snap.Hutao.Remastered-Local。
  4. 顶部「Google Gemini Antigravity AI 托管维护」声明与事实不符 → 删除，替换为 CeruleanCode 组织声明。
  5. snaphutaorp.org 官网/插件文档/API（全站无法访问）、Crowdin 翻译、上游 Contribute、上游 Repobeats、上游 Star History（带 sealed_token）、上游赞助商表 → 删除或替换为本仓库对应内容。

新 README.md（中文，132 行）结构：
  - 横幅（相对路径本仓图）+ 标题「Snap Hutao Remastered · 本地离线版」。
  - 徽章行（均实测 200 可显示，shields.io style=flat-square，中文标签用 URL 编码）：platform Windows x64 / .NET 11 / 许可证 MIT / 最新版本 v2.1.1.0 / 下载量。
  - 语言切换：中文 | English(README.en.md)。
  - 关于本项目：CeruleanCode（https://github.com/CeruleanCode，Vibe Coding 开源组织，「来源写清楚」）；上游来源 DGP Studio 胡桃工具箱 + SnapHutaoRemasteringProject 的 Snap.Hutao.Remastered（社区归档 upstream-final）；MIT 许可并保留上游版权；独立非官方分支，与上游官方团队、米哈游/HoYoverse 无关联；免责声明。
  - 简介 + 本地离线版改动：移除/隐藏官方服务器依赖（通行证、祈愿云、胡桃云公告/攻略、统计上传、在线更新/壁纸、遥测）；元数据内置 15 种语言；首页保留公告入口与深渊/剧诗导航（两页移除胡桃云上传与统计页签）；图片源官方 CDN 优先 → Enka 镜像补缺 → 本地占位/隐藏图标；提升权限 toast 宿主不再经 explorer.exe。
  - 下载与安装（Releases 链接、三种文件说明、系统要求 Win10 19041+/Win11 x64、未签名 SmartScreen 提醒、Low 完整性目录 SQLite Error 8 提醒）、卸载（用户数据 %LOCALAPPDATA%SnapHutaoRemastered 默认保留，Uninstall.ps1 -PurgeData 才删）。
  - 构建与本地开发：LOCAL-BUILD.md；构建/部署/打包三条命令；仓库结构说明。
  - 插件开发：src/Snap.Hutao.Plugin.SDK/README.md、samples、templates（SDK 2.0，WinRT 接口，C# AOT 与 C++/WinRT）。
  - 游戏内容分发 Island：CeruleanCode/Snap.ContentDelivery（ECDSA P-256 签名 manifest 校验，当前面向游戏 7.3.0；FullTrust.exe 为第三方二进制，见该仓 THIRD_PARTY_NOTICES.md）。
  - 贡献与反馈（本仓 issues/pulls）、致谢（DGP Studio、SnapHutaoRemasteringProject、HolographicHat、UIGF、Starward、画画的芦苇 图标横幅版权）、技术栈列表、Star History（本仓库，无 sealed_token）。
  - 页脚：CeruleanCode 标语 + 版权声明。

README.en.md：与中文版逐节对应的英文版，顶部互相切换。

验证：
  两文件 UTF-8 无 BOM、CRLF、无控制字符/U+FFFD、HTML 标签配平（b/sub/p/div/picture/a）、所有本地相对链接存在、32 个 URL 全检（徽章/banner/Star History 均 200）。
  已抓取 GitHub 渲染后页面确认：README.md 与 README.en.md 均正常渲染，banner 与 7 张图（横幅+5 徽章+Star History）全部显示，正文无上游失效链接残留。
  提交 9e1ef56 已推 origin/main（2 files changed, 264 insertions, 191 deletions）。

四、本会话更早的改动（背景，均已包含在当前 HEAD）
------------------------------------------------------------
  3dd93e4  Local offline build of Snap Hutao Remastered（本地离线构建初始提交，基于社区归档 upstream-final）。
  4293957  build: add local packaging tooling for the 2.1.0.0 offline release（scripts/Package-Local.ps1、Installer/local 免安装 Install/Uninstall 脚本，v2.1.0.0 已发布）。
  b6c6354  feat: restore announcement/abyss navigation and load icons from official CDN with mirror fallback（恢复公告入口与深渊/剧诗导航；深渊/剧诗移除胡桃云上传与统计页签；图片源重构：ImageCache、ImageCacheDownloadOperation、StaticResourcesEndpoints 官方 CDN 优先 + Enka 镜像补缺 + 本地占位兜底）。
  e65901c  toast 宿主修复（见第一节）。
  0f121a8  dist 输出 + 版本 2.1.1.0（见第二节）。
  9e1ef56  README 重写（见第三节）。
  Release 时间线：v2.1.0.0（2026-12-26 08:54Z）→ v2.1.1.0（13:40Z，Latest）。
  v2.1.1.0 相对前一版：深渊/剧诗导航恢复、图片源链路、toast 宿主修复、dist 输出。

五、环境与约定备忘（新会话必读）
------------------------------------------------------------
  1. 面向用户的文案一律中文；README.md 中文、README.en.md 英文。
  2. 构建必须纯后台、无窗口运行；绝不自动关机（仅用户明确说关机才执行一次）。
  3. H:mycode 现为 Medium 完整性（不再 Low）：构建输出统一在仓库根目录 buildings/（已 gitignore），scripts/Deploy-Local.ps1 -Launch 直接从 buildings/ 启动。
  4. win_bash 路径写 /h/mycode/...；GBK 控制台打印非 ASCII 会 UnicodeEncodeError，先 export PYTHONIOENCODING=utf-8。
  5. dist/ 与 artifacts/ 均 gitignore，安装包两处各留一份。
  6. 提交身份固定 having5548 <125118486+having5548@users.noreply.github.com>；本仓 core.autocrlf=false。
  7. 提升实例 toast 端到端验证与 360 是否仍误报未完成，待用户实测（app-toastfix 目录有新构建）。
  8. 仓库主文档：LOCAL-BUILD.md（构建/部署/发版）、CLAUDE.md（项目契约，与代码冲突时以代码为准并同 PR 修文档）。
