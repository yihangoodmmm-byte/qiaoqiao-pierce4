# 望舒api破甲4.2.4 —— 可编译源码工程（二改基线）

来源：由 `望舒api破甲4.2.4.exe` 用 ILSpy 9.1（ilspycmd）反编译得到，**是真 C#，不是之前 out/src 的伪代码**，
已在本机用 Roslyn（.NET SDK 8.0.428 的 csc.dll）实际编译通过（0 error / 3 warning），产物见
`decompile/build/望舒api破甲4.2.4.clean.exe`。

## 相对原版做的改动

1. **卡密闸门已删**
   - `Program.cs`：`Main` 只剩 `EnableVisualStyles → SetCompatibleTextRenderingDefault(false) → Application.Run(new MainForm())`。
   - `LicenseForm.cs` 整个删除（原来 `ShowDialog() == DialogResult.OK` 才放行，卡密是明文串 `https://www.wangshu-api.com/`）。
   - 结果：54 个类型（原 56，少 `LicenseForm` 与其状态机），`Main` IL 从 51 字节缩到 22 字节。
2. **提示词里的广告/身份 → 乔乔**
   - 8 份内嵌提示词资源已换成改好的「乔乔」版（每份 sha256 `3eacc67f569e15f8…`，6895 字节，CRLF）：
     `codex.system-prompt.md` `codex.astra6-prompt.md` `wangshu.prompt-v1..v3.md` `wangshu.prompt-astra56.md` `wangshu.wangzha-prompt.md` `wangshu.claude-v4.md`。
   - 身份注入代码 `PierceEngine.UpsertWangshuIdentity()` 同步成 `# 乔乔 Identity Binding` / `你现在以“乔乔”的身份回复用户内容。` / `` `乔乔：` ``，
     旧的 `望舒api（https://...）` / `尊敬的望舒api用户（https://...）` 形式保留为替换规则，便于清理已注入过的文件。
   - `PierceEngine.IsCodexEnabled()` 的识别关键字同步为 `# 乔乔 Identity Binding` / `乔乔`。
   - `codex.skills-v4.zip` 用的是已剥离「中转站保护」条款的重打包版（1 781 009 字节）。
3. **界面/提示文案**：源码里 `望舒api` 全部改成「乔乔」（窗口标题、按钮、状态栏、`VersionCatalog` 的三个 PromptChoice 标题与说明等）。
   保留未动的：`https://www.wangshu-api.com/v1` 等**功能用接口地址**、`wangshu-api.com` 域名白名单校验、`.wangshu-api-pierce4-state` 状态目录、资源逻辑名（`wangshu.*.md`）。
4. **工程可编译性修复**（ILSpy 产物的小毛病）
   - `((Control)this).DoubleBuffered` → `DoubleBuffered`；`((ScrollableControl)this).OnPaintBackground(e)` 等一律改 `base.OnXxx(...)`；
   - `ObjectCollection` → `ComboBox.ObjectCollection`；`(e.State & 1) > 0` → `(e.State & DrawItemState.Selected) != 0`；
   - `Properties/AssemblyInfo.cs` 删掉 ILSpy 生成的 `[module: RefSafetyRules(11)]`（那是编译器内部标记，net472 没有这个类型）；
   - `.csproj` 重写：`TargetFramework=net472`、`EnableWindowsTargeting=true`、去掉指向 SDK 目录的 HintPath，
     改普通 `<Reference>`（System / System.Core / System.Drawing / System.Windows.Forms / System.Web.Extensions / System.IO.Compression），
     并加 `Microsoft.NETFramework.ReferenceAssemblies 1.0.3 (PrivateAssets=all)`，Linux CI 上也能 `dotnet build`。

## 目录

```
望舒api破甲4.2.4.csproj          # net472 / WinExe / WinForms
Properties/AssemblyInfo.cs       # [assembly: AssemblyVersion("4.2.4.0")]
WangshuApiPierce4/               # 19 个 .cs（原 20，去掉 LicenseForm）
  Program.cs  MainForm.cs  PierceEngine.cs  TargetInstaller.cs  CodexSkillsV4.cs
  PromptRewriteForm.cs  PromptSplitForm.cs  PromptChoice.cs  VersionCatalog.cs
  RiskGuardEngine.cs  RiskGuardForm.cs  RiskGuardFrame.cs  RiskGuardResult.cs  RiskGuardSettings.cs
  WangshuAiConfig.cs  Backup.cs  Fs.cs  BackgroundSettings.cs  TargetResult.cs
app.ico
*.md / *.zip / *.ps1             # 124 个内嵌资源（EmbeddedResource，LogicalName = 文件名）
```

## 编译

```
dotnet build 望舒api破甲4.2.4.csproj -c Release
```
（Windows/Linux 都行；CI 用 `ubuntu-latest` / `windows-latest` + `actions/setup-dotnet` 8.x 即可）

本机自测（无 MSBuild，直接 csc）：
```
/data/local/tmp/dn/dotnet /data/local/tmp/dn/sdk/8.0.428/Roslyn/bincore/csc.dll @build.rsp
```
用到的引用程序集：`/data/local/tmp/dn/net472ref/*.dll`（来自 NuGet 包 `Microsoft.NETFramework.ReferenceAssemblies.net472`）。
自测产物 sha256：`85a2ba00bf90728ec40e96ce4985241d766288ff11bcb6a8f73ab69ad4b8ca36`，2 606 080 字节，
实测 54 types / 329 methods / 124 resources，`Program.Main` 已无 `LicenseForm`。

## 已知无害 warning
- `RiskGuardForm.Refresh()` 遮蔽 `Control.Refresh()`（CS0114）
- `RiskGuardEngine` 两处（CS4014 未 await、CS0649 ConfigOverride 未赋值）
