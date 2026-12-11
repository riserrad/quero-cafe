$ErrorActionPreference = "Stop"

$rootDir = $PSScriptRoot
$buildScript = Join-Path $rootDir "build.ps1"
$binDir = Join-Path $rootDir "bin"
$exePath = Join-Path $binDir "quero-cafe.exe"

& $buildScript

if (-not (Test-Path $exePath)) {
    throw "Executável não encontrado após o build: $exePath"
}

$normalizedBin = $binDir.TrimEnd('\')
$currentUserPath = [Environment]::GetEnvironmentVariable("Path", "User")
$entries = @()
if (-not [string]::IsNullOrWhiteSpace($currentUserPath)) {
    $entries = $currentUserPath -split ';' | Where-Object { -not [string]::IsNullOrWhiteSpace($_) }
}

$alreadyInUserPath = $false
foreach ($entry in $entries) {
    if ($entry.TrimEnd('\').Equals($normalizedBin, [System.StringComparison]::OrdinalIgnoreCase)) {
        $alreadyInUserPath = $true
        break
    }
}

if (-not $alreadyInUserPath) {
    $newEntries = @($entries) + @($binDir)
    $newUserPath = $newEntries -join ';'
    [Environment]::SetEnvironmentVariable("Path", $newUserPath, "User")
    Write-Host "Adicionado ao PATH do usuário: $binDir"
}
else {
    Write-Host "Já estava presente no PATH do usuário: $binDir"
}

$sessionEntries = $env:Path -split ';' | Where-Object { -not [string]::IsNullOrWhiteSpace($_) }
$alreadyInSession = $false
foreach ($entry in $sessionEntries) {
    if ($entry.TrimEnd('\').Equals($normalizedBin, [System.StringComparison]::OrdinalIgnoreCase)) {
        $alreadyInSession = $true
        break
    }
}

if (-not $alreadyInSession) {
    $env:Path = "$binDir;$env:Path"
}

Write-Host "Instalação concluída. Novos terminais já reconhecerão o comando 'quero-cafe'."
