# quero-cafe

> **Language:** English (en-US) | [Português (pt-BR)](docs/pt-BR/README.md)

![Platform: Windows](https://img.shields.io/badge/platform-Windows-0078D6?style=flat-square)
![Dependencies: Zero](https://img.shields.io/badge/dependencies-zero-2EA44F?style=flat-square)
![License: MIT](https://img.shields.io/badge/license-MIT-blue?style=flat-square)

Lightweight, native command-line utility to keep Windows awake without relying on external packages, extra runtimes, or administrator privileges.

## Features

- **Zero dependencies**: compiled with the `.NET Framework 4.x` built into Windows.
- **Bilingual CLI (`en-US` / `pt-BR`)**: automatically detects the Windows display language (`pt-BR` uses Portuguese, any other language uses `en-US`) and lets users configure or override the language.
- **Default mode**: prevents the system from going to sleep due to idle timeout.
- **Display mode (`--display`)**: prevents both system and display sleep and wakes the display, without sending keystrokes. The screen saver, idle lock and Away status may still apply.
- **Strong mode (`--strong` / `--forte`)**: prevents both system and display sleep, wakes the display, and sends a subtle periodic `F15` keystroke every 59 seconds to prevent idle lock and Away status.
- **Optional timeout (`-t` / `--time` / `--tempo`, or `--until`)**: exits automatically after a duration or at a given time.
- **Meme-inspired ASCII banner**: displays a "QUERO CAFÉÉÉ!" ASCII art banner when starting an awake session.
- **Clean shutdown** releases power requests on the main thread when a timer expires, a battery limit is reached, or you press `Ctrl+C`.

## Prerequisites

- Windows 10 or 11 (`.NET Framework 4.x` is already included in the OS).
- PowerShell 5.1 or later (for building locally via scripts).

## Installation

### Option 1: Install via WinGet (recommended)

```powershell
winget install riserrad.quero-cafe
```

After installation, open a new terminal and run `quero-cafe` from any directory. To update later:

```powershell
winget upgrade riserrad.quero-cafe
```

### Option 2: Build from source

```powershell
git clone https://github.com/riserrad/quero-cafe.git
cd quero-cafe
powershell -ExecutionPolicy Bypass -File .\install.ps1
```

The script compiles `bin\quero-cafe.exe` and adds the `bin\` folder to your user `PATH`. Afterwards, open a new terminal and run `quero-cafe` from any directory.

### Option 3: Download prebuilt binary (GitHub Releases)

1. Download `quero-cafe.exe` and `SHA256SUMS.txt` from the repository's **Releases** page.
2. Verify the executable integrity before running it:
   ```powershell
   Get-FileHash .\quero-cafe.exe -Algorithm SHA256
   Get-Content .\SHA256SUMS.txt
   ```
3. Place `quero-cafe.exe` in a folder included in your `PATH`.

## Usage

```powershell
# Default mode: prevents system sleep on idle
quero-cafe

# Display mode: prevents system and display sleep, no keystrokes
# (screen saver, idle lock and Away status may still apply)
quero-cafe --display

# Strong mode: prevents system and display sleep + periodic F15 pulse every 59s
quero-cafe --strong
quero-cafe --forte

# With a duration: bare seconds, or h/m/s units
quero-cafe --strong -t 1h30m
quero-cafe -t 30m
quero-cafe -t 1800
quero-cafe --time=0.5

# Until a local time (24-hour HH:MM)
quero-cafe --until 18:30

# Stop when unplugged, or allow battery use down to 20%
quero-cafe --ac-only
quero-cafe --min-battery 20

# Language configuration and per-run override
quero-cafe --set-lang en-US
quero-cafe --set-lang pt-BR
quero-cafe --set-lang auto
quero-cafe --lang en-US --strong
```

## Options

| Option | Description |
| ------ | ----------- |
| *(no options)* | Prevents system sleep due to idle timeout. |
| `--display` | Prevents system and display sleep and wakes the display, without sending keystrokes. The screen saver, idle lock and Away status may still apply. `--strong` takes precedence if both are given. |
| `--strong`, `--forte` | Prevents system and display sleep, wakes the display, and sends a periodic `F15` keystroke every 59s. |
| `-t`, `--time`, `--tempo <duration>` | Exits automatically after the duration (see [Durations and end time](#durations-and-end-time)). |
| `--until <HH:MM>` | Exits automatically at that local time. Cannot be combined with `-t`. |
| `--ac-only` | Exits when the computer is running on battery power. Takes precedence over `--min-battery`. |
| `--min-battery <percent>` | On battery power, exits at or below the specified charge level. Use a whole number from 1 to 99, e.g. `--min-battery=20`. |
| `--lang <code>` | Overrides the CLI language for this execution only (see [Language](#language) below). |
| `--set-lang <code\|auto>` | Saves the default user language to `%APPDATA%\quero-cafe\config.ini`, or `auto` to follow Windows (see [Language](#language) below). |
| `-h`, `--help` | Displays help information. |
| `-v`, `--version` | Displays the version. |

## Durations and end time

`-t` accepts either bare seconds (`3600`, `0.5`) or whole `h`, `m` and `s` units, in that order (`2h`, `30m`, `1h30m`, `1h15s`). The value must be above zero and at most 30 days (`720h`, or `2592000` seconds).

`--until` takes a 24-hour local time (`18:30`, `8:05`):

- If that time has already passed today (or is the current instant), it means tomorrow, and the startup output says so.
- The end instant is fixed at startup, and the session follows the system clock: if the computer was suspended past that instant, `quero-cafe` exits within about a minute after resume.
- A time skipped by a daylight saving change moves to the next valid time; a repeated time uses its next occurrence.

With either option, the resolved end time is printed at startup.

## Battery protection

With either battery option, `quero-cafe` checks power at startup and at least once every 59 seconds. If the stop condition is met, it prints the reason, releases any power requests and exits with code `0`.

The session continues on AC power, even at low charge. If the computer has no battery or Windows cannot report the required power status, the check has no effect.

## Language

### Supported Languages

| Code | Language |
| ---- | -------- |
| `en-US` | English (United States) |
| `pt-BR` | Portuguese (Brazil) |
| `auto` | Automatic — uses the Windows display language (`--set-lang` only) |

### Language Precedence

`quero-cafe` resolves the active language in this order of precedence:

1. **`--lang <code>`**: overrides the language for the current execution.
2. **`QUERO_CAFE_LANG` environment variable**: overrides saved configuration when set to `en-US` or `pt-BR`.
3. **Saved user configuration (`%APPDATA%\quero-cafe\config.ini`)**: configured via `quero-cafe --set-lang <code|auto>`.
4. **Windows display language**: uses `pt-BR` when Windows is in Portuguese (Brazil), and `en-US` for any other display language.

## Exit Codes

| Code | Meaning |
| ---- | ------- |
| `0` | Execution completed, clean interruption (`Ctrl+C`), `--help`, or `--version`. |
| `2` | Syntax error or invalid value in command-line arguments. |
| `1` | Unexpected runtime error. |

## How It Works

`quero-cafe` relies exclusively on native Windows APIs:

1. **`SetThreadExecutionState` (`kernel32.dll`)**: maintains a continuous execution state (`ES_CONTINUOUS | ES_SYSTEM_REQUIRED` in default mode, adding `ES_DISPLAY_REQUIRED` in `--display` and `--strong` / `--forte` modes).
2. **`PowerCreateRequest` / `PowerSetRequest` / `PowerClearRequest` (`kernel32.dll`)**: creates explicit power requests (`PowerRequestSystemRequired`, `PowerRequestExecutionRequired`, and in `--display` and `--strong` / `--forte` modes `PowerRequestDisplayRequired`) that are cleared upon exit.
3. **`SendInput` (`user32.dll`)**: only in `--strong` / `--forte` mode (never with `--display` alone), sends a virtual `F15` keypress every 59s (a neutral key that does not interfere with normal typing). If the environment restricts `SendInput`, a non-fatal warning is printed to `stderr` and the power APIs remain active.
4. **`GetSystemPowerStatus` (`kernel32.dll`)** reads the power source and battery level only when `--ac-only` or `--min-battery` is set.

## Build and Tests

```powershell
# Compile and run all tests (unit, Win32, and E2E)
powershell -ExecutionPolicy Bypass -File .\build.ps1 -Test
```

## Uninstallation

```powershell
# If installed via WinGet
winget uninstall quero-cafe

# If installed from source: remove bin\ from the user PATH
powershell -ExecutionPolicy Bypass -File .\uninstall.ps1

# If installed from source: remove from the user PATH, delete bin\, and delete saved config.ini
powershell -ExecutionPolicy Bypass -File .\uninstall.ps1 -RemoveBin
```

## Contributing

Contributions are very welcome! Please read [CONTRIBUTING.md](CONTRIBUTING.md) and the [Code of Conduct](CODE_OF_CONDUCT.md).

## Security

To report vulnerabilities or understand the technical security scope, see [SECURITY.md](SECURITY.md).

## License

Distributed under the MIT License. See [LICENSE](LICENSE) for details.
