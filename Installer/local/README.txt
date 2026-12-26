胡桃工具箱（本地离线版）2.1.0.0
========================================

本包是胡桃工具箱的本地离线版 Windows x64 免安装包。
已移除/隐藏对胡桃官方服务器的依赖（账号、祈愿云、公告、攻略、统计上传、更新、
在线壁纸/图片、遥测等），元数据随程序内置（15 种语言）。

系统要求
--------
- Windows 10 19041 及以上 / Windows 11（x64）
- 无需安装 .NET 运行时（包内已自带）

安装（推荐）
------------
1. 将整个压缩包解压到一个普通目录（不要在压缩包内直接运行）。
2. 双击运行 Install.cmd。
   脚本会把程序复制到：
     %LOCALAPPDATA%\Programs\SnapHutaoRemastered
   并创建开始菜单、桌面快捷方式，注册 hutao:// 协议，然后启动程序。
3. 也可以在命令行运行：
     powershell -NoProfile -ExecutionPolicy Bypass -File .\Install.ps1
   加 -NoLaunch 可安装后不自动启动。

免安装直接运行
--------------
不运行 Install.cmd 也可以直接双击 Snap.Hutao.Remastered.exe 使用；
建议先解压到普通目录（不要放在 H:\mycode 等带有 Low 完整性标签的位置，
否则可能出现 SQLite Error 8: attempt to write a readonly database）。

卸载
----
运行 Uninstall.cmd（或 powershell -NoProfile -ExecutionPolicy Bypass -File .\Uninstall.ps1）。
用户数据目录 %LOCALAPPDATA%\SnapHutaoRemastered（含 Userdata.db）默认保留；
如需一并删除，运行 Uninstall.ps1 -PurgeData。

说明
----
- 本版本未进行代码签名，Windows SmartScreen 可能提示"未知发布者"。
- 游戏注入功能（UnlockerIsland）由 Snap.ContentDelivery 分发，客户端会校验
  ECDSA P-256 签名与 SHA-256 后再注入；校验失败不会注入。
- 游戏版本 7.3 可使用注入功能；7.4 起的适配情况以 Snap.ContentDelivery 的
  清单与更新文档为准。
