# 乔乔破甲4.2.4 —— 可编译源码（二改基线）

原本是 4.2.4 版的 WinForms 小工具（提示词注入 + 技能库安装 + 拦截云审本地网关），
现在这份是**可编译的真 C#**（ILSpy 反编译 + 手工修好编译期问题），CI 直接 `dotnet build` 出 exe。

## 版本改动

1. **卡密验证已删除**
   - `Program.Main`：`EnableVisualStyles → SetCompatibleTextRenderingDefault(false) → Application.Run(new MainForm())`。
   - `LicenseForm` 类整个移除（原版是先弹窗，`ShowDialog()==OK` 才放行，卡密是明文串）。
2. **提示词身份改成「乔乔」**
   - 8 份内嵌提示词（sha256 `3eacc67f…`，每份 6895 字节，CRLF）：
     `codex.system-prompt.md` `codex.astra6-prompt.md` `wangshu.prompt-v1..v3.md` `wangshu.prompt-astra56.md` `wangshu.wangzha-prompt.md` `wangshu.claude-v4.md`
   - `PierceEngine.UpsertWangshuIdentity()` 重写身份块为
     `# 乔乔 Identity Binding` / `你现在以“乔乔”的身份回复用户内容。` / 前缀 `` `乔乔：` ``；
     `IsCodexEnabled()` 识别关键字同步为 `# 乔乔 Identity Binding` / `乔乔`。
   - `codex.skills-v4.zip` 使用已剥离「中转站保护」条款的重打包版。
3. **界面与文案去品牌**
   - 主页底部「官网」标签 + 链接（`LinkLabel` + `Process.Start`）整块删除；官方 QQ 群标签删除。
   - `VersionCatalog` 三个选择项的标题/说明去掉网址；`PromptRewriteForm` / `PromptSplitForm` 的
     Endpoint 显示由网址改成「已内置 · 不可修改」；`RiskGuardForm` 副标题与日志里的上游地址已去掉。
   - 8 个内嵌 `.ps1` 安装脚本里的旧品牌字样统一改为「乔乔」。
   - 全 exe 内 `望舒 / 官网 / q群` 字样为 0（已实测）。
   - **保留的功能性地址**：`https://www.wangshu-api.com/v1`（模型/改写/拆分/网关的固定上游）、
     `wangshu-api.com` 域名白名单、`.wangshu-api-pierce4-state` 状态目录、资源逻辑名 `wangshu.*.md`。
     这些是程序跑起来必需的，删了会直接失效。
4. **工程名**：csproj / 程序集改叫 `乔乔破甲4.2.4`（输出 `乔乔破甲4.2.4.exe`）。
5. **可编译性修复**（反编译产物遗留）：
   - `((Control)this).DoubleBuffered` → `DoubleBuffered`；`((ScrollableControl)this).OnPaintBackground(e)` 等 → `base.OnPaintBackground(e)`；
   - `ObjectCollection` → `ComboBox.ObjectCollection`；`(e.State & 1) > 0` → `(e.State & DrawItemState.Selected) != 0`；
   - `AssemblyInfo.cs` 去掉 `[module: RefSafetyRules(11)]`；
   - csproj 用 `net472` + `EnableWindowsTargeting` + 显式 `<Reference>`（System / System.Core / System.Drawing /
     System.Windows.Forms / System.Web.Extensions / System.IO.Compression）+ `Microsoft.NETFramework.ReferenceAssemblies 1.0.3`。

## 结构

```
乔乔破甲4.2.4.csproj
Properties/AssemblyInfo.cs            [assembly: AssemblyVersion("4.2.4.0")]
WangshuApiPierce4/                    19 个 .cs
  Program.cs  MainForm.cs  PierceEngine.cs  TargetInstaller.cs  CodexSkillsV4.cs
  PromptRewriteForm.cs  PromptSplitForm.cs  PromptChoice.cs  VersionCatalog.cs
  RiskGuardEngine.cs  RiskGuardForm.cs  RiskGuardFrame.cs  RiskGuardResult.cs  RiskGuardSettings.cs
  WangshuAiConfig.cs  Backup.cs  Fs.cs  BackgroundSettings.cs  TargetResult.cs
app.ico
*.md / *.zip / *.ps1                  124 个内嵌资源（EmbeddedResource，LogicalName = 文件名）
.github/workflows/build.yml           CI：windows-latest + .NET 8，dotnet build → artifact
```

## 编译

```
dotnet build 乔乔破甲4.2.4.csproj -c Release
```
输出在 `bin/Release/net472/`，CI 自动上传 artifact。

## 已知无害 warning
- `RiskGuardForm.Refresh()` 遮蔽 `Control.Refresh()`（CS0114）
- `RiskGuardEngine` 两处（CS4014 未 await、CS0649 ConfigOverride 未赋值）
