# Changelog

> **Language:** English (en-US) | [Português (pt-BR)](docs/pt-BR/CHANGELOG.md)

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

- `-t` / `--time` / `--tempo` accept `h`, `m` and `s` units (e.g., `30m`, `1h30m`); bare numbers remain seconds.
- `--until <HH:MM>` keeps the system awake until a local time (tomorrow if already passed).
- The resolved end time is printed at startup.
- `--display` keeps the system and display awake without sending `F15` keystrokes (the screen saver, idle lock and Away status may still apply).
- `--ac-only` stops the session on battery power. `--min-battery <percent>` allows battery use down to a chosen charge level.

### Changed

- Durations above 30 days are now rejected with exit code `2`.

## [1.0.1] - 2026-12-11

### Added

- Internationalized CLI interface supporting English (`en-US`) and Brazilian Portuguese (`pt-BR`), including help text, status messages, syntax/runtime errors, and Windows power request descriptions (`NativePower.AwakeSession`).
- Automatic OS display language detection (`pt-BR` when Windows is set to `pt-BR`; `en-US` for all other languages).
- Persistent user language configuration in `%APPDATA%\quero-cafe\config.ini` via `--set-lang <en-US|pt-BR|auto>`.
- Per-execution language overrides via `--lang <en-US|pt-BR>` and the `QUERO_CAFE_LANG` environment variable (precedence: `--lang` > `QUERO_CAFE_LANG` > saved config > Windows display language).
- English CLI flag aliases `--strong` (alias for `--forte`) and `--time` (alias for `--tempo`).

### Changed

- `uninstall.ps1 -RemoveBin` now also removes `%APPDATA%\quero-cafe\config.ini` when present.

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
