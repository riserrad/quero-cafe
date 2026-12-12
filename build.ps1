param(
    [switch]$Test
)

$ErrorActionPreference = "Stop"

$cscCandidates = @(
    "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe",
    "C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe"
)

$cscPath = $cscCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $cscPath) {
    throw "Compilador csc.exe do .NET Framework 4.x não encontrado."
}

$rootDir = $PSScriptRoot
$binDir = Join-Path $rootDir "bin"
$exePath = Join-Path $binDir "quero-cafe.exe"

if (-not (Test-Path $binDir)) {
    New-Item -ItemType Directory -Path $binDir -Force | Out-Null
}

$srcFiles = @(
    (Join-Path $rootDir "src\AssemblyInfo.cs"),
    (Join-Path $rootDir "src\Localization.cs"),
    (Join-Path $rootDir "src\UserConfig.cs"),
    (Join-Path $rootDir "src\Messages.cs"),
    (Join-Path $rootDir "src\CliOptions.cs"),
    (Join-Path $rootDir "src\NativePower.cs"),
    (Join-Path $rootDir "src\Program.cs")
)

Write-Host "Compilando quero-cafe.exe com $cscPath..."
& $cscPath /nologo /optimize+ /warnaserror+ /platform:anycpu /codepage:65001 /utf8output /target:exe /out:$exePath @srcFiles
if ($LASTEXITCODE -ne 0) {
    throw "Falha na compilação de quero-cafe.exe (código $LASTEXITCODE)."
}

Write-Host "Build concluído: $exePath"

if ($Test) {
    $testBinDir = Join-Path $rootDir "tests\bin"
    $testExePath = Join-Path $testBinDir "QueroCafeTests.exe"
    if (-not (Test-Path $testBinDir)) {
        New-Item -ItemType Directory -Path $testBinDir -Force | Out-Null
    }

    $testSrcFiles = @(
        (Join-Path $rootDir "src\Localization.cs"),
        (Join-Path $rootDir "src\UserConfig.cs"),
        (Join-Path $rootDir "src\Messages.cs"),
        (Join-Path $rootDir "src\CliOptions.cs"),
        (Join-Path $rootDir "src\NativePower.cs"),
        (Join-Path $rootDir "tests\QueroCafeTests.cs")
    )

    Write-Host "Compilando testes..."
    & $cscPath /nologo /warnaserror+ /platform:anycpu /codepage:65001 /utf8output /target:exe /out:$testExePath @testSrcFiles
    if ($LASTEXITCODE -ne 0) {
        throw "Falha na compilação dos testes (código $LASTEXITCODE)."
    }

    Write-Host "Executando testes..."
    & $testExePath $exePath
    if ($LASTEXITCODE -ne 0) {
        throw "Testes falharam (código $LASTEXITCODE)."
    }
}
