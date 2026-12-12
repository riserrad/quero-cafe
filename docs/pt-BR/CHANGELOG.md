# Changelog

> **Idioma:** [English (en-US)](../../CHANGELOG.md) | Português (pt-BR)

Todas as mudanças notáveis deste projeto serão documentadas neste arquivo.

O formato segue o padrão [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/) e este projeto adota o [Versionamento Semântico](https://semver.org/lang/pt-BR/).

## [1.0.0] - 2026-12-10

### Adicionado

- Utilitário CLI nativo para Windows (`quero-cafe.exe`) compilado com o `.NET Framework 4.x`, sem dependências externas.
- Modo padrão (`quero-cafe`): impede a suspensão do sistema por ociosidade via `SetThreadExecutionState` e `PowerCreateRequest`.
- Modo forte (`--forte`): mantém sistema e tela acordados, reinicia o timer de ociosidade da tela e envia pulso periódico com a tecla `F15` via `SendInput` a cada 59s.
- Opção de duração `-t` / `--tempo <segundos>` (com suporte a valores decimais e formato `=`).
- Opções `-h` / `--help` e `-v` / `--version`.
- Tratamento limpo de encerramento (`Ctrl+C` e eventos de console) liberando os requests de energia na thread principal.
- Scripts `build.ps1`, `install.ps1` e `uninstall.ps1`.
- Suíte de testes unitários, Win32 e E2E (`tests/QueroCafeTests.cs`).
- Workflows do GitHub Actions para CI (`ci.yml`), publicação automatizada no GitHub Releases (`release.yml`) e publicação no WinGet (`winget.yml`).
- Metadados Win32/PE de versão e produto (`src/AssemblyInfo.cs`) incorporados em `quero-cafe.exe`.
- Gerador de manifestos WinGet (`packaging/winget/New-WingetManifest.ps1`) para `riserrad.quero-cafe`.
