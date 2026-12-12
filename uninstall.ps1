param(
    [switch]$RemoveBin
)

$ErrorActionPreference = "Stop"

$rootDir = $PSScriptRoot
$binDir = Join-Path $rootDir "bin"
$normalizedBin = $binDir.TrimEnd('\')

$currentUserPath = [Environment]::GetEnvironmentVariable("Path", "User")
$entries = @()
if (-not [string]::IsNullOrWhiteSpace($currentUserPath)) {
    $entries = $currentUserPath -split ';' | Where-Object { -not [string]::IsNullOrWhiteSpace($_) }
}

$filteredEntries = @()
$removedFromUserPath = $false
foreach ($entry in $entries) {
    if ($entry.TrimEnd('\').Equals($normalizedBin, [System.StringComparison]::OrdinalIgnoreCase)) {
        $removedFromUserPath = $true
    }
    else {
        $filteredEntries += $entry
    }
}

if ($removedFromUserPath) {
    $newUserPath = $filteredEntries -join ';'
    [Environment]::SetEnvironmentVariable("Path", $newUserPath, "User")
    Write-Host "Removido do PATH do usuário: $binDir"
}
else {
    Write-Host "Não estava presente no PATH do usuário: $binDir"
}

$sessionEntries = $env:Path -split ';' | Where-Object { -not [string]::IsNullOrWhiteSpace($_) }
$filteredSession = @()
foreach ($entry in $sessionEntries) {
    if (-not $entry.TrimEnd('\').Equals($normalizedBin, [System.StringComparison]::OrdinalIgnoreCase)) {
        $filteredSession += $entry
    }
}
$env:Path = $filteredSession -join ';'

if ($RemoveBin) {
    if (Test-Path $binDir) {
        Remove-Item -Path $binDir -Recurse -Force
        Write-Host "Diretório de binários removido: $binDir"
    }
    else {
        Write-Host "Diretório de binários já não existia: $binDir"
    }

    $appData = $env:APPDATA
    if ([string]::IsNullOrWhiteSpace($appData)) {
        $appData = [Environment]::GetFolderPath("ApplicationData")
    }

    if (-not [string]::IsNullOrWhiteSpace($appData)) {
        $configDir = Join-Path $appData "quero-cafe"
        $configFile = Join-Path $configDir "config.ini"
        if (Test-Path $configFile) {
            Remove-Item -Path $configFile -Force
            Write-Host "Arquivo de configuração removido: $configFile"
        }

        if ((Test-Path $configDir) -and ((Get-ChildItem -Path $configDir -Force | Measure-Object).Count -eq 0)) {
            Remove-Item -Path $configDir -Force
        }
    }
}

Write-Host "Desinstalação concluída."
