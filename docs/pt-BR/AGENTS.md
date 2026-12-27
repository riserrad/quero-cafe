# Guia para Agentes — quero-cafe

> **Idioma:** [English (en-US)](../../AGENTS.md) | Português (pt-BR)

Utilitário de linha de comando nativo para Windows (`quero-cafe.exe`) compilado com o `csc.exe` integrado do `.NET Framework 4.x`, sem dependências externas.

## Mapa do repositório

- `src/AssemblyInfo.cs`: metadados Win32/PE do assembly (mantenha os atributos de versão sincronizados com `Program.Version`).
- `src/Localization.cs`: enum de idioma (`AppLanguage`), detecção do idioma de exibição do Windows (`pt-BR` vs `en-US`) e resolução de precedência.
- `src/UserConfig.cs`: persistência da preferência de idioma do usuário em `%APPDATA%\quero-cafe\config.ini`.
- `src/Messages.cs`: catálogo centralizado de mensagens localizadas da CLI, ajuda, erros e APIs de energia (`pt-BR` e `en-US`).
- `src/CliOptions.cs`: parser de argumentos da CLI (`--forte`/`--strong`, `--display`, `-t`/`--tempo`/`--time`, `--until`, `--lang`, `--set-lang`, `-h`/`--help`, `-v`/`--version`).
- `src/NativePower.cs`: declarações P/Invoke das APIs Win32 (`SetThreadExecutionState`, `PowerCreateRequest`, `PowerSetRequest`, `PowerClearRequest`, `SendInput`, `SetConsoleCtrlHandler`) e a classe `AwakeSession`.
- `src/Program.cs`: ponto de entrada, tratamento de encerramento (`Ctrl+C` e eventos de console), persistência de idioma e constante `Version`.
- `tests/QueroCafeTests.cs`: suíte de testes unitários, nativos (Win32) e end-to-end (E2E).
- `build.ps1`: compilação do executável e dos testes (com `/warnaserror+`).
- `install.ps1`: compila o projeto e adiciona `bin\` ao `PATH` do usuário.
- `uninstall.ps1`: remove `bin\` do `PATH` do usuário (e opcionalmente apaga `bin\` e o `config.ini` salvo com `-RemoveBin`).
- `packaging/winget/New-WingetManifest.ps1`: gera e valida os manifestos do WinGet para `riserrad.quero-cafe`.
- `CHANGELOG.md`: histórico de alterações por versão.
- `docs/pt-BR/`: versões em português (`pt-BR`) das documentações do projeto.

## Restrições técnicas obrigatórias

1. **C# 5 apenas**: o `csc.exe` do `.NET Framework 4.x` suporta no máximo C# 5. **Não** use recursos de C# 6+ (como interpolação `$"..."`, `?.`, `??=`, `out var`, `using var`, `nameof` ou expression-bodied members).
2. **Zero dependências externas**: não introduza pacotes NuGet, SDKs externos nem pré-requisitos além do Windows e `.NET Framework 4.x`.
3. **Encoding e console**:
   - Mantenha todos os arquivos em UTF-8 (sem BOM, quebras de linha LF), conforme `.editorconfig`.
   - Compile sempre com `/codepage:65001 /utf8output` (já configurado em `build.ps1`).
   - **Não** sobrescreva `Console.OutputEncoding` em runtime, evitando mojibake no PowerShell 5.1 / CMD.
4. **Invariantes Win32 (`src/NativePower.cs`)**:
   - `InputUnion` para `SendInput` deve manter `MOUSEINPUT`, `KEYBDINPUT` e `HARDWAREINPUT` (`sizeof(INPUT)` = `40` bytes em x64 e `28` bytes em x86).
   - `SetThreadExecutionState` possui afinidade de thread: adquirir e limpar (`ES_CONTINUOUS`) na **mesma thread principal**.
   - O delegate passado para `SetConsoleCtrlHandler` deve permanecer em um campo `static` durante toda a execução para não ser coletado pelo GC.
   - Falhas de `SendInput` (ex.: sessão restrita ou UIPI) devem registrar apenas um aviso não-fatal em `stderr` e manter as APIs de energia ativas.

## Convenções de produto

- **Idioma**: textos da CLI e mensagens de erro suportam `pt-BR` e `en-US` (`--lang` > `QUERO_CAFE_LANG` > `%APPDATA%\quero-cafe\config.ini` > idioma de exibição do Windows, usando `pt-BR` para `pt-BR` e `en-US` nos demais casos). A documentação do projeto adota inglês (`en-US`) como idioma padrão na raiz do repositório, mantendo versões equivalentes em `pt-BR` em `docs/pt-BR/` (e templates localizados em `.github/`).
- **Códigos de saída**:
  - `0`: execução concluída, interrupção limpa (`Ctrl+C`), `--help` ou `--version`.
  - `2`: erro de sintaxe ou valor inválido nos argumentos da linha de comando.
  - `1`: erro inesperado em runtime.
- **Independência**: mantenha o utilitário autocontido, sem referenciar ferramentas ou plataformas de terceiros nos textos e na documentação.

## Comandos canônicos e critério de pronto

- **Compilar e testar**:
  ```powershell
  powershell -ExecutionPolicy Bypass -File .\build.ps1 -Test
  ```
- **Instalar no `PATH` do usuário**:
  ```powershell
  powershell -ExecutionPolicy Bypass -File .\install.ps1
  ```

Toda alteração em `src/` ou `tests/` só está pronta quando:
1. Compila sem erros nem warnings (`/warnaserror+`) e passa em todos os testes de `build.ps1 -Test`.
2. Novas opções ou mudanças de comportamento atualizam `PrintHelp()` em `src/Program.cs`, a documentação em `en-US` na raiz (`README.md`, etc.), suas contrapartes em `docs/pt-BR/` e `tests/QueroCafeTests.cs`.
