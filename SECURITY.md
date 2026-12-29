# Security Policy

> **Language:** English (en-US) | [Português (pt-BR)](docs/pt-BR/SECURITY.md)

## Supported Versions

| Version | Supported |
| ------- | --------- |
| 1.x     | Supported |

## Reporting a Vulnerability

Please **do not** open a public issue to report security vulnerabilities.

Instead, use the **Report a vulnerability** (Private Vulnerability Reporting) feature under the **Security** tab of this GitHub repository, including:

- Affected version (`quero-cafe --version`);
- Steps to reproduce the issue;
- Expected impact and any suggested mitigation.

We will respond as quickly as possible to acknowledge receipt and coordinate a fix before public disclosure.

## Technical Scope and Transparency

To facilitate auditing:

- `quero-cafe.exe` is compiled exclusively from the source files in `src/` using the native `.NET Framework 4.x` compiler, with zero external dependencies.
- It does not require administrator privileges for normal use.
- It makes no network connections, sends no telemetry, and persists no data to disk or the registry during execution.
- It operates solely through native Windows APIs:
  - `SetThreadExecutionState` and `PowerCreateRequest` / `PowerSetRequest` / `PowerClearRequest` (`kernel32.dll`) for power management;
  - `GetSystemPowerStatus` (`kernel32.dll`) reads the power source and battery level for `--ac-only` and `--min-battery` without changing power settings.
  - `SendInput` (`user32.dll`) sending only the `VK_F15` key periodically when `--forte` is active.
- Binaries published on GitHub Releases include `SHA256SUMS.txt` for integrity verification.
