# 源码构建与验证

需要《怪物火车2》、BepInEx 5、Trainworks Reloaded 0.8.0、Conductor 0.6.0 与 .NET 8 SDK。

```powershell
./build.ps1 -GameDir "D:/SteamLibrary/steamapps/common/Monster Train 2" -DotnetDir "含 sdk/Roslyn 与 packs/NETStandard.Library.Ref 的 .NET 8 目录"
```

`-DotnetDir` 指向的目录里必须有 `dotnet.exe`、`sdk/<版本>/Roslyn/bincore/csc.dll` 与 `packs/NETStandard.Library.Ref/<版本>/ref/netstandard2.1/*.dll`；脚本默认的 `../dotnet` 是相对工程目录的，换机器时务必显式传参。

DLL 输出到 `bin/Release/netstandard2.1/DevaClan.dll`。效果类按独立文件组织；早期那种合并大文件已废弃，不要再混回 src。

验证脚本：`validate.py`、`validate-patches.ps1`、`test-combat.ps1`、`test-localization.ps1`、`test-content-runtime.ps1`。`validate.py` 现在使用工程内的 `schema-0.8.0.json`；PowerShell 测试可传入 GameDir / DotnetDir。

`package.py` 使用现有 `VALIDATION-REPORT.json` 的通过结果和文件校验值打包。先运行 `validate.py`、三个 PowerShell 回归和 `validate-patches.ps1`，再运行 `make_report.py` 生成报告；之后若 DLL 或 JSON 再变化，需重新编译/验证/生成报告。输出 Windows、Thunderstore、源码 ZIP 及 SHA256 清单到上级目录，可用 `--output` 指定其他目录。已有 Thunderstore-ready 目录会先重命名备份。

**美术打包约定**：`package.py` 会优先使用输出目录下的 `textures/`（默认即 `发布母版/textures/`）作为包内全部美术素材；只有某张图在该目录缺失时才回退到工程 `textures/`。因此每次更新后只需把新美术放进 `发布母版/textures/`，再运行打包即可，不需要手动解压替换。

本次完整修改及游戏内待验收清单见 `PATCH-0.4.0.md`。托管测试不运行 Unity 场景，也不表示游戏实战已通过。
