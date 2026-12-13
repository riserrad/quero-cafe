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
- **Strong mode (`--strong` / `--forte`)**: prevents both system and display sleep, wakes the display, and sends a subtle periodic `F15` keystroke every 59 seconds to prevent idle lock and Away status.
- **Optional timeout (`-t` / `--time` / `--tempo`)**: exits automatically after the configured duration.
- **Meme-inspired ASCII banner**: displays a "QUERO CAFÉÉÉ!" ASCII art banner when starting an awake session.
- **Clean shutdown**: releases power requests on the main thread when the timer finishes or when `Ctrl+C` is pressed.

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

# Strong mode: prevents system and display sleep + periodic F15 pulse every 59s
quero-cafe --strong
quero-cafe --forte

# With a timeout in seconds (e.g., 1 hour = 3600s, or 30 minutes = 1800s)
quero-cafe --strong -t 3600
quero-cafe -t 1800
quero-cafe --time=0.5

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
| `--strong`, `--forte` | Prevents system and display sleep, wakes the display, and sends a periodic `F15` keystroke every 59s. |
| `-t`, `--time`, `--tempo <sec>` | Sets the duration in seconds before exiting automatically (accepts integers or dot-separated decimals). |
| `--lang <code>` | Overrides the CLI language for this execution only (see [Language](#language) below). |
| `--set-lang <code\|auto>` | Saves the default user language to `%APPDATA%\quero-cafe\config.ini`, or `auto` to follow Windows (see [Language](#language) below). |
| `-h`, `--help` | Displays help information. |
| `-v`, `--version` | Displays the version. |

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

1. **`SetThreadExecutionState` (`kernel32.dll`)**: maintains a continuous execution state (`ES_CONTINUOUS | ES_SYSTEM_REQUIRED` in default mode, adding `ES_DISPLAY_REQUIRED` in `--strong` / `--forte` mode).
2. **`PowerCreateRequest` / `PowerSetRequest` / `PowerClearRequest` (`kernel32.dll`)**: creates explicit power requests (`PowerRequestSystemRequired`, `PowerRequestExecutionRequired`, and in `--strong` / `--forte` mode `PowerRequestDisplayRequired`) that are cleared upon exit.
3. **`SendInput` (`user32.dll`)**: only in `--strong` / `--forte` mode, sends a virtual `F15` keypress every 59s (a neutral key that does not interfere with normal typing). If the environment restricts `SendInput`, a non-fatal warning is printed to `stderr` and the power APIs remain active.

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
