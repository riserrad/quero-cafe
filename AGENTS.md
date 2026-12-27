# Agent Guide — quero-cafe

> **Language:** English (en-US) | [Português (pt-BR)](docs/pt-BR/AGENTS.md)

Native Windows command-line utility (`quero-cafe.exe`) compiled with the built-in `csc.exe` of `.NET Framework 4.x`, with zero external dependencies.

## Repository Map

- `src/AssemblyInfo.cs`: Win32/PE assembly metadata (keep version attributes synchronized with `Program.Version`).
- `src/Localization.cs`: language enum (`AppLanguage`), Windows display language detection (`pt-BR` vs `en-US`), and precedence resolution.
- `src/UserConfig.cs`: persistent user language preference stored in `%APPDATA%\quero-cafe\config.ini`.
- `src/Messages.cs`: localized CLI, help, error, and power request message catalog (`en-US` and `pt-BR`).
- `src/CliOptions.cs`: CLI argument parser (`--forte`/`--strong`, `--display`, `-t`/`--tempo`/`--time`, `--until`, `--lang`, `--set-lang`, `-h`/`--help`, `-v`/`--version`).
- `src/NativePower.cs`: Win32 API P/Invoke declarations (`SetThreadExecutionState`, `PowerCreateRequest`, `PowerSetRequest`, `PowerClearRequest`, `SendInput`, `SetConsoleCtrlHandler`) and the `AwakeSession` class.
- `src/Program.cs`: entry point, shutdown handling (`Ctrl+C` and console events), language configuration handling, and `Version` constant.
- `tests/QueroCafeTests.cs`: unit, native (Win32), and end-to-end (E2E) test suite.
- `build.ps1`: builds the executable and test suite (with `/warnaserror+`).
- `install.ps1`: builds the project and adds `bin\` to the user `PATH`.
- `uninstall.ps1`: removes `bin\` from the user `PATH` (and optionally deletes `bin\` and saved `config.ini` with `-RemoveBin`).
- `packaging/winget/New-WingetManifest.ps1`: generates and validates WinGet manifests for `riserrad.quero-cafe`.
- `CHANGELOG.md`: version history.
- `docs/pt-BR/`: Brazilian Portuguese (`pt-BR`) versions of the project documentation.

## Mandatory Technical Constraints

1. **C# 5 only**: `.NET Framework 4.x`'s `csc.exe` supports at most C# 5. **Do not** use C# 6+ features (such as string interpolation `$"..."`, `?.`, `??=`, `out var`, `using var`, `nameof`, or expression-bodied members).
2. **Zero external dependencies**: do not introduce NuGet packages, external SDKs, or prerequisites beyond Windows and `.NET Framework 4.x`.
3. **Encoding and console**:
   - Keep all files in UTF-8 (without BOM, LF line endings), per `.editorconfig`.
   - Always compile with `/codepage:65001 /utf8output` (already configured in `build.ps1`).
   - **Do not** override `Console.OutputEncoding` at runtime, to avoid mojibake in PowerShell 5.1 / CMD.
4. **Win32 invariants (`src/NativePower.cs`)**:
   - `InputUnion` for `SendInput` must retain `MOUSEINPUT`, `KEYBDINPUT`, and `HARDWAREINPUT` (`sizeof(INPUT)` = `40` bytes on x64 and `28` bytes on x86).
   - `SetThreadExecutionState` has thread affinity: acquire and clear (`ES_CONTINUOUS`) on the **same main thread**.
   - The delegate passed to `SetConsoleCtrlHandler` must remain in a `static` field for the entire execution so it is not collected by the GC.
   - `SendInput` failures (e.g., restricted session or UIPI) must log only a non-fatal warning to `stderr` and keep the power APIs active.

## Product Conventions

- **Language**: CLI texts and error messages support both `en-US` and `pt-BR` (`--lang` > `QUERO_CAFE_LANG` > `%APPDATA%\quero-cafe\config.ini` > Windows display language, using `pt-BR` for `pt-BR` and `en-US` otherwise). Project documentation uses English (`en-US`) as the default language at the repository root, with equivalent `pt-BR` versions maintained under `docs/pt-BR/` (and localized templates under `.github/`).
- **Exit codes**:
  - `0`: execution completed, clean interruption (`Ctrl+C`), `--help`, or `--version`.
  - `2`: syntax error or invalid value in command-line arguments.
  - `1`: unexpected runtime error.
- **Independence**: keep the utility self-contained, without referencing third-party tools or platforms in user-facing text or documentation.

## Canonical Commands and Definition of Done

- **Build and test**:
  ```powershell
  powershell -ExecutionPolicy Bypass -File .\build.ps1 -Test
  ```
- **Install into user `PATH`**:
  ```powershell
  powershell -ExecutionPolicy Bypass -File .\install.ps1
  ```

Any change in `src/` or `tests/` is only complete when:
1. It compiles with zero errors and zero warnings (`/warnaserror+`) and passes all tests in `build.ps1 -Test`.
2. New options or behavior changes update `PrintHelp()` in `src/Program.cs`, the `en-US` docs at the root (`README.md`, etc.), their `pt-BR` counterparts in `docs/pt-BR/`, and `tests/QueroCafeTests.cs`.
