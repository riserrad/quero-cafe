# Changelog

> **Idioma:** [English (en-US)](../../CHANGELOG.md) | Português (pt-BR)

Todas as mudanças notáveis deste projeto serão documentadas neste arquivo.

O formato segue o padrão [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/) e este projeto adota o [Versionamento Semântico](https://semver.org/lang/pt-BR/).

## [Não lançado]

### Adicionado

- `-t` / `--tempo` / `--time` aceitam unidades `h`, `m` e `s` (ex.: `30m`, `1h30m`); números puros continuam sendo segundos.
- `--until <HH:MM>` mantém o sistema acordado até um horário local (amanhã, se já passou).
- O horário de término é exibido na inicialização.
- `--display` mantém o sistema e a tela acordados sem enviar teclas `F15` (protetor de tela, bloqueio por inatividade e status Ausente ainda podem ocorrer).
- `--ac-only` encerra a sessão quando o computador usa a bateria. `--min-battery <percentual>` permite o uso da bateria até o nível de carga escolhido.

### Alterado

- Durações acima de 30 dias agora são rejeitadas com código de saída `2`.

## [1.0.1] - 2026-12-11

### Adicionado

- Interface de linha de comando internacionalizada com suporte a Inglês (`en-US`) e Português Brasileiro (`pt-BR`), incluindo texto de ajuda, mensagens de status, erros de sintaxe/execução e descrições das solicitações de energia do Windows (`NativePower.AwakeSession`).
- Detecção automática do idioma de exibição do sistema operacional (`pt-BR` quando o Windows estiver em `pt-BR`; `en-US` nos demais idiomas).
- Configuração persistente de idioma do usuário em `%APPDATA%\quero-cafe\config.ini` por meio de `--set-lang <pt-BR|en-US|auto>`.
- Sobrescrita temporária de idioma por execução via `--lang <pt-BR|en-US>` e variável de ambiente `QUERO_CAFE_LANG` (precedência: `--lang` > `QUERO_CAFE_LANG` > configuração salva > idioma de exibição do Windows).
- Aliases em inglês `--strong` (para `--forte`) e `--time` (para `--tempo`).

### Alterado

- `uninstall.ps1 -RemoveBin` agora também remove `%APPDATA%\quero-cafe\config.ini` quando existente.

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
