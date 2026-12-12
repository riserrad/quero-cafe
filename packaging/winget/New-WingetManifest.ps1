param(
    [string]$Version = "1.0.0",
    [string]$Sha256,
    [string]$LocalExePath,
    [switch]$FromGitHubRelease,
    [string]$InstallerUrl,
    [string]$ReleaseDate,
    [string]$OutputRoot = (Join-Path $PSScriptRoot "out"),
    [switch]$Validate
)

$ErrorActionPreference = "Stop"

function Decode-UnicodeEscapes {
    param([string]$Text)
    return [regex]::Replace($Text, '\\u([0-9a-fA-F]{4})', {
        param($m)
        [string][char][Convert]::ToInt32($m.Groups[1].Value, 16)
    })
}

function Write-Utf8NoBomLf {
    param(
        [string]$Path,
        [string]$Content
    )
    $normalized = $Content -replace "`r`n", "`n"
    if (-not $normalized.EndsWith("`n")) {
        $normalized += "`n"
    }
    $utf8NoBom = New-Object System.Text.UTF8Encoding($false)
    [System.IO.File]::WriteAllText($Path, $normalized, $utf8NoBom)
}

if ($Version -notmatch '^\d+\.\d+\.\d+(-[0-9A-Za-z.-]+)?$') {
    throw "Invalid Version '$Version'. Expected semantic version like '1.0.0'."
}

$sourceCount = 0
if ($FromGitHubRelease) { $sourceCount++ }
if (-not [string]::IsNullOrWhiteSpace($Sha256)) { $sourceCount++ }
if (-not [string]::IsNullOrWhiteSpace($LocalExePath)) { $sourceCount++ }

if ($sourceCount -eq 0) {
    throw "Specify one SHA256 source: -FromGitHubRelease, -LocalExePath <path>, or -Sha256 <64-hex>."
}
if ($sourceCount -gt 1) {
    throw "Specify only one SHA256 source among -FromGitHubRelease, -LocalExePath, and -Sha256."
}

$resolvedUrl = if ([string]::IsNullOrWhiteSpace($InstallerUrl)) {
    "https://github.com/riserrad/quero-cafe/releases/download/v$Version/quero-cafe.exe"
}
else {
    $InstallerUrl.Trim()
}

$resolvedReleaseDate = $ReleaseDate
$resolvedSha256 = $null

if ($FromGitHubRelease) {
    [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
    $sumsUrl = "https://github.com/riserrad/quero-cafe/releases/download/v$Version/SHA256SUMS.txt"
    $sumsResp = Invoke-WebRequest -Uri $sumsUrl -UseBasicParsing -Headers @{ "User-Agent" = "quero-cafe-winget-manifest" }
    $sumsText = $sumsResp.Content
    if ($sumsText -is [byte[]]) {
        $sumsText = [System.Text.Encoding]::UTF8.GetString($sumsText)
    }

    foreach ($line in ($sumsText -split "`r?`n")) {
        if ($line -match '^\s*([0-9a-fA-F]{64})\s+\*?quero-cafe\.exe\s*$') {
            $resolvedSha256 = $matches[1]
            break
        }
    }

    if ([string]::IsNullOrWhiteSpace($resolvedSha256)) {
        throw "Could not find SHA256 entry for 'quero-cafe.exe' in $sumsUrl."
    }

    if ([string]::IsNullOrWhiteSpace($resolvedReleaseDate)) {
        try {
            $apiUrl = "https://api.github.com/repos/riserrad/quero-cafe/releases/tags/v$Version"
            $releaseMeta = Invoke-RestMethod -Uri $apiUrl -Headers @{ "User-Agent" = "quero-cafe-winget-manifest" }
            if ($releaseMeta.published_at) {
                $resolvedReleaseDate = ([DateTimeOffset]::Parse($releaseMeta.published_at)).UtcDateTime.ToString("yyyy-MM-dd")
            }
        }
        catch {
            Write-Warning "Could not fetch release published_at from GitHub API; falling back to UTC today."
        }
    }
}
elseif (-not [string]::IsNullOrWhiteSpace($Sha256)) {
    if ($Sha256.Trim() -notmatch '^[0-9a-fA-F]{64}$') {
        throw "Invalid -Sha256 '$Sha256'. Expected 64 hexadecimal characters."
    }
    $resolvedSha256 = $Sha256.Trim()
}
else {
    if (-not (Test-Path -LiteralPath $LocalExePath)) {
        throw "Local executable not found: $LocalExePath"
    }
    $resolvedSha256 = (Get-FileHash -LiteralPath $LocalExePath -Algorithm SHA256).Hash
}

$resolvedSha256 = $resolvedSha256.Trim().ToUpperInvariant()

if ([string]::IsNullOrWhiteSpace($resolvedReleaseDate)) {
    $resolvedReleaseDate = (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd")
}
if ($resolvedReleaseDate -notmatch '^\d{4}-\d{2}-\d{2}$') {
    throw "Invalid -ReleaseDate '$resolvedReleaseDate'. Expected format yyyy-MM-dd."
}

$manifestDir = Join-Path $OutputRoot ("manifests\r\riserrad\quero-cafe\" + $Version)
New-Item -ItemType Directory -Path $manifestDir -Force | Out-Null

$versionYaml = @'
# yaml-language-server: $schema=https://aka.ms/winget-manifest.version.1.12.0.schema.json

PackageIdentifier: riserrad.quero-cafe
PackageVersion: __VERSION__
DefaultLocale: en-US
ManifestType: version
ManifestVersion: 1.12.0
'@.Replace("__VERSION__", $Version)

$installerYaml = @'
# yaml-language-server: $schema=https://aka.ms/winget-manifest.installer.1.12.0.schema.json

PackageIdentifier: riserrad.quero-cafe
PackageVersion: __VERSION__
InstallerType: portable
Commands:
  - quero-cafe
ReleaseDate: __RELEASE_DATE__
Installers:
  - Architecture: neutral
    InstallerUrl: __INSTALLER_URL__
    InstallerSha256: __SHA256__
ManifestType: installer
ManifestVersion: 1.12.0
'@.Replace("__VERSION__", $Version).Replace("__RELEASE_DATE__", $resolvedReleaseDate).Replace("__INSTALLER_URL__", $resolvedUrl).Replace("__SHA256__", $resolvedSha256)

$defaultLocaleYaml = @'
# yaml-language-server: $schema=https://aka.ms/winget-manifest.defaultLocale.1.12.0.schema.json

PackageIdentifier: riserrad.quero-cafe
PackageVersion: __VERSION__
PackageLocale: en-US
Publisher: Ricardo Serradas
PublisherUrl: https://github.com/riserrad
PublisherSupportUrl: https://github.com/riserrad/quero-cafe/issues
Author: Ricardo Serradas
PackageName: quero-cafe
PackageUrl: https://github.com/riserrad/quero-cafe
License: MIT
LicenseUrl: https://github.com/riserrad/quero-cafe/blob/main/LICENSE
Copyright: Copyright (c) 2026 Ricardo Serradas
ShortDescription: Lightweight native Windows CLI utility to keep the system and display awake with zero dependencies.
Description: |-
  quero-cafe is a lightweight, native Windows command-line utility that prevents system and display sleep without external packages, extra runtimes, or administrator privileges.

  Features:
  - Default mode prevents system idle sleep using native Windows power APIs.
  - Strong mode (--forte) keeps both the system and display awake and sends a subtle periodic F15 activity pulse every 59 seconds.
  - Optional timeout (-t / --tempo) for automatic exit after the configured duration.
  - Clean shutdown via Ctrl+C or console close events.
Moniker: quero-cafe
Tags:
  - awake
  - cli
  - idle
  - keep-awake
  - power
  - sleep
  - utility
  - windows
ReleaseNotesUrl: https://github.com/riserrad/quero-cafe/releases/tag/v__VERSION__
ManifestType: defaultLocale
ManifestVersion: 1.12.0
'@.Replace("__VERSION__", $Version)

$ptBrTemplate = @'
# yaml-language-server: $schema=https://aka.ms/winget-manifest.locale.1.12.0.schema.json

PackageIdentifier: riserrad.quero-cafe
PackageVersion: __VERSION__
PackageLocale: pt-BR
Publisher: Ricardo Serradas
PublisherUrl: https://github.com/riserrad
PublisherSupportUrl: https://github.com/riserrad/quero-cafe/issues
Author: Ricardo Serradas
PackageName: quero-cafe
PackageUrl: https://github.com/riserrad/quero-cafe/blob/main/docs/pt-BR/README.md
ShortDescription: Utilit\u00e1rio CLI nativo e leve do Windows para manter o sistema e a tela acordados sem depend\u00eancias.
Description: |-
  quero-cafe \u00e9 um utilit\u00e1rio de linha de comando leve e nativo para Windows que impede a suspens\u00e3o do sistema e da tela sem depender de pacotes externos, runtimes extras ou privil\u00e9gios de administrador.

  Recursos:
  - Modo padr\u00e3o impede a suspens\u00e3o do sistema por ociosidade usando APIs nativas de energia do Windows.
  - Modo forte (--forte) mant\u00e9m sistema e tela acordados e envia um pulso peri\u00f3dico sutil com a tecla F15 a cada 59 segundos.
  - Tempo limite opcional (-t / --tempo) para encerramento autom\u00e1tico ap\u00f3s a dura\u00e7\u00e3o configurada.
  - Encerramento limpo ao pressionar Ctrl+C ou fechar o console.
Tags:
  - acordado
  - cli
  - energia
  - ociosidade
  - suspensao
  - utilitario
  - windows
ReleaseNotesUrl: https://github.com/riserrad/quero-cafe/releases/tag/v__VERSION__
ManifestType: locale
ManifestVersion: 1.12.0
'@.Replace("__VERSION__", $Version)

$ptBrLocaleYaml = Decode-UnicodeEscapes -Text $ptBrTemplate

Write-Utf8NoBomLf -Path (Join-Path $manifestDir "riserrad.quero-cafe.yaml") -Content $versionYaml
Write-Utf8NoBomLf -Path (Join-Path $manifestDir "riserrad.quero-cafe.installer.yaml") -Content $installerYaml
Write-Utf8NoBomLf -Path (Join-Path $manifestDir "riserrad.quero-cafe.locale.en-US.yaml") -Content $defaultLocaleYaml
Write-Utf8NoBomLf -Path (Join-Path $manifestDir "riserrad.quero-cafe.locale.pt-BR.yaml") -Content $ptBrLocaleYaml

Write-Host "WinGet manifests generated at: $manifestDir"
Write-Host "  InstallerUrl:    $resolvedUrl"
Write-Host "  InstallerSha256: $resolvedSha256"
Write-Host "  ReleaseDate:     $resolvedReleaseDate"

if ($Validate) {
    $wingetCmd = Get-Command winget -ErrorAction SilentlyContinue
    if (-not $wingetCmd) {
        throw "winget CLI not found in PATH; cannot run validation."
    }

    Write-Host "Running winget validate --manifest $manifestDir ..."
    & $wingetCmd.Source validate --manifest $manifestDir
    if ($LASTEXITCODE -ne 0) {
        throw "winget validate failed with exit code $LASTEXITCODE."
    }
}
