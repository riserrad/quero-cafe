# Contributing to quero-cafe

> **Language:** English (en-US) | [Português (pt-BR)](docs/pt-BR/CONTRIBUTING.md)

Thank you for your interest in contributing! All improvements, fixes, and suggestions are welcome.

Before getting started, please also read our [Code of Conduct](CODE_OF_CONDUCT.md) and the technical guide in [AGENTS.md](AGENTS.md).

## Development Environment

This project uses no package managers or external SDKs: it compiles directly with the `csc.exe` compiler built into Windows (`.NET Framework 4.x`).

```powershell
# Clone the repository
git clone https://github.com/riserrad/quero-cafe.git
cd quero-cafe

# Compile and run all tests
powershell -ExecutionPolicy Bypass -File .\build.ps1 -Test
```

## Project Technical Constraints

1. **C# 5 compatibility**: the `.NET Framework 4.x` compiler supports at most C# 5. Do not use syntax from newer versions (`$"..."`, `?.`, `??=`, `out var`, `using var`, `nameof`, expression-bodied members).
2. **Zero external dependencies**: do not add NuGet packages or third-party libraries.
3. **Encoding and console**:
   - Keep all files in UTF-8 without BOM and `LF` line endings (per [.editorconfig](.editorconfig)).
   - Always compile via `build.ps1` (`/codepage:65001 /utf8output /warnaserror+`).
   - Do not override `Console.OutputEncoding` at runtime.
4. **Win32 invariants (`src/NativePower.cs`)**:
   - Preserve the full union in `INPUT` (`MOUSEINPUT`, `KEYBDINPUT`, and `HARDWAREINPUT`).
   - Acquire and clear `SetThreadExecutionState` on the same main thread.
   - Keep the `SetConsoleCtrlHandler` delegate in a `static` field.

## How to Open Issues

- Use the templates available in `.github/ISSUE_TEMPLATE/` to report bugs or propose enhancements.
- In bug reports, include the output of `quero-cafe --version`, your Windows version, and steps to reproduce.

## How to Submit Pull Requests

1. Create a small, focused branch for your change.
2. Ensure `powershell -ExecutionPolicy Bypass -File .\build.ps1 -Test` passes with no errors or warnings.
3. If you change command-line options or user-visible behavior, update:
   - `PrintHelp()` in `src/Program.cs`
   - The default `en-US` documentation at the root (`README.md`, `CHANGELOG.md` under `[Unreleased]` or the corresponding version, etc.) and their `pt-BR` counterparts under `docs/pt-BR/`
   - `tests/QueroCafeTests.cs`
4. Open a Pull Request clearly describing the problem solved and the tests executed.
