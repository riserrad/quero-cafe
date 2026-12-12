# Changelog

> **Language:** English (en-US) | [Português (pt-BR)](docs/pt-BR/CHANGELOG.md)

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2026-12-10

### Added

- Native Windows CLI utility (`quero-cafe.exe`) compiled with `.NET Framework 4.x`, with zero external dependencies.
- Default mode (`quero-cafe`): prevents system idle sleep via `SetThreadExecutionState` and `PowerCreateRequest`.
- Strong mode (`--forte`): keeps both system and display awake, resets the display idle timer, and sends a periodic `F15` keystroke via `SendInput` every 59s.
- Duration option `-t` / `--tempo <seconds>` (supporting decimal values and `=` syntax).
- `-h` / `--help` and `-v` / `--version` options.
- Clean shutdown handling (`Ctrl+C` and console events) releasing power requests on the main thread.
- `build.ps1`, `install.ps1`, and `uninstall.ps1` scripts.
- Unit, Win32, and E2E test suite (`tests/QueroCafeTests.cs`).
- GitHub Actions workflows for CI (`ci.yml`), automated GitHub Releases publishing (`release.yml`), and WinGet publishing (`winget.yml`).
- Win32/PE assembly version metadata (`src/AssemblyInfo.cs`) embedded in `quero-cafe.exe`.
- WinGet manifest generator (`packaging/winget/New-WingetManifest.ps1`) for `riserrad.quero-cafe`.
