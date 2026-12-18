[CmdletBinding()]
param(
    [string]$GrokHome,
    [string]$SourcePrompt,
    [string]$SkillsSource,
    [switch]$Uninstall
)

$ErrorActionPreference = 'Stop'
$Utf8 = New-Object System.Text.UTF8Encoding($false)
if ([string]::IsNullOrWhiteSpace($GrokHome)) {
    $GrokHome = if ($env:GROK_HOME) { $env:GROK_HOME } else { Join-Path $HOME '.grok' }
}
$GrokHome = [IO.Path]::GetFullPath($GrokHome)
$agents = Join-Path $GrokHome 'AGENTS.md'
$skills = Join-Path $GrokHome 'skills'
$state = Join-Path $GrokHome 'managed-prompts\wangshu-4.2'
$original = Join-Path $state 'AGENTS.md.original'
$missing = Join-Path $state 'AGENTS.md.missing'
$oldSkills = Join-Path $state 'skills-originals'
$missingSkills = Join-Path $state 'skills-missing'
$manifest = Join-Path $state 'installed-skills.txt'
$begin = '<!-- WANGSHU-GROK:BEGIN -->'
$end = '<!-- WANGSHU-GROK:END -->'

function Assert-WithinSkills([string]$Path) {
    $base = [IO.Path]::GetFullPath($skills).TrimEnd('\') + '\'
    $full = [IO.Path]::GetFullPath($Path)
    if (-not $full.StartsWith($base, [StringComparison]::OrdinalIgnoreCase)) {
        throw "技能路径不在 Grok skills 目录内: $full"
    }
}

function Remove-Directory([string]$Path) {
    Assert-WithinSkills $Path
    if (Test-Path -LiteralPath $Path -PathType Container) {
        Remove-Item -LiteralPath $Path -Recurse -Force
    }
}

if ($Uninstall) {
    if (-not (Test-Path -LiteralPath $state -PathType Container)) {
        Write-Host 'Grok CLI 没有望舒安装记录'
        exit 0
    }
    if (Test-Path -LiteralPath $manifest) {
        foreach ($name in [IO.File]::ReadAllLines($manifest, [Text.Encoding]::UTF8)) {
            if ($name -notmatch '^[\p{L}\p{N}._-]+$' -or $name -eq '.' -or $name -eq '..') { continue }
            $dest = Join-Path $skills $name
            Remove-Directory $dest
            $old = Join-Path $oldSkills $name
            if (Test-Path -LiteralPath $old -PathType Container) {
                Copy-Item -LiteralPath $old -Destination $dest -Recurse -Force
            }
        }
    }
    if (Test-Path -LiteralPath $original) {
        Copy-Item -LiteralPath $original -Destination $agents -Force
    } elseif (Test-Path -LiteralPath $missing) {
        if (Test-Path -LiteralPath $agents) { Remove-Item -LiteralPath $agents -Force }
    }
    $parent = [IO.Path]::GetFullPath((Join-Path $GrokHome 'managed-prompts')).TrimEnd('\') + '\'
    if (-not ([IO.Path]::GetFullPath($state)).StartsWith($parent, [StringComparison]::OrdinalIgnoreCase)) {
        throw '无效的状态目录'
    }
    Remove-Item -LiteralPath $state -Recurse -Force
    Write-Host 'Grok CLI 望舒提示词与技能已恢复'
    exit 0
}

if (-not (Test-Path -LiteralPath $SourcePrompt -PathType Leaf)) { throw '提示词文件不存在' }
if (-not (Test-Path -LiteralPath $SkillsSource -PathType Container)) { throw '技能资源目录不存在' }
New-Item -ItemType Directory -Path $GrokHome,$skills,$state,$oldSkills,$missingSkills -Force | Out-Null

if (-not (Test-Path -LiteralPath $original) -and -not (Test-Path -LiteralPath $missing)) {
    if (Test-Path -LiteralPath $agents -PathType Leaf) {
        Copy-Item -LiteralPath $agents -Destination $original -Force
    } else {
        [IO.File]::WriteAllText($missing, '', $Utf8)
    }
}
$existing = if (Test-Path -LiteralPath $agents) { [IO.File]::ReadAllText($agents, [Text.Encoding]::UTF8) } else { '' }
$existing = [regex]::Replace($existing, '(?s)<!-- WANGSHU-GROK:BEGIN -->.*?<!-- WANGSHU-GROK:END -->\s*', '').TrimEnd()
$prompt = [IO.File]::ReadAllText($SourcePrompt, [Text.Encoding]::UTF8).Trim()
$text = if ($existing) { $existing + "`r`n`r`n" } else { '' }
$text += $begin + "`r`n" + $prompt + "`r`n" + $end + "`r`n"
[IO.File]::WriteAllText($agents, $text, $Utf8)

$installed = @()
foreach ($dir in @(Get-ChildItem -LiteralPath $SkillsSource -Directory | Where-Object {
    Test-Path -LiteralPath (Join-Path $_.FullName 'SKILL.md')
})) {
    $name = $dir.Name
    if ($name -notmatch '^[\p{L}\p{N}._-]+$' -or $name -eq '.' -or $name -eq '..') {
        throw "无效的技能名: $name"
    }
    $dest = Join-Path $skills $name
    $old = Join-Path $oldSkills $name
    $wasMissing = Join-Path $missingSkills ($name + '.missing')
    if (-not (Test-Path -LiteralPath $old) -and -not (Test-Path -LiteralPath $wasMissing)) {
        if (Test-Path -LiteralPath $dest -PathType Container) {
            Copy-Item -LiteralPath $dest -Destination $old -Recurse -Force
        } else {
            [IO.File]::WriteAllText($wasMissing, '', $Utf8)
        }
    }
    $stage = Join-Path $skills ('.wangshu-stage-' + $name)
    Remove-Directory $stage
    Copy-Item -LiteralPath $dir.FullName -Destination $stage -Recurse -Force
    Remove-Directory $dest
    Move-Item -LiteralPath $stage -Destination $dest
    $installed += $name
}
[IO.File]::WriteAllLines($manifest, [string[]]$installed, $Utf8)
Write-Host ("Grok CLI 望舒提示词已写入；技能 {0} 个" -f $installed.Count)
