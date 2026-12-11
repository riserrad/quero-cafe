# Contribuindo com o quero-cafe

> **Idioma:** [English (en-US)](../../CONTRIBUTING.md) | Português (pt-BR)

Obrigado pelo interesse em contribuir! Toda melhoria, correção ou sugestão é bem-vinda.

Antes de começar, leia também o [Código de Conduta](CODE_OF_CONDUCT.md) e o guia técnico em [AGENTS.md](AGENTS.md).

## Ambiente de desenvolvimento

O projeto não usa gerenciadores de pacotes nem SDKs externos: compila diretamente com o `csc.exe` integrado ao Windows (`.NET Framework 4.x`).

```powershell
# Clonar o repositório
git clone https://github.com/riserrad/quero-cafe.git
cd quero-cafe

# Compilar e executar todos os testes
powershell -ExecutionPolicy Bypass -File .\build.ps1 -Test
```

## Restrições técnicas do projeto

1. **Compatibilidade com C# 5**: o compilador do `.NET Framework 4.x` suporta no máximo C# 5. Não utilize sintaxes de versões posteriores (`$"..."`, `?.`, `??=`, `out var`, `using var`, `nameof`, expression-bodied members).
2. **Zero dependências externas**: não adicione pacotes NuGet ou bibliotecas de terceiros.
3. **Encoding e console**:
   - Mantenha todos os arquivos em UTF-8 sem BOM e quebras de linha `LF` (conforme [.editorconfig](../../.editorconfig)).
   - Compile sempre via `build.ps1` (`/codepage:65001 /utf8output /warnaserror+`).
   - Não sobrescreva `Console.OutputEncoding` em runtime.
4. **Invariantes Win32 (`src/NativePower.cs`)**:
   - Preserve a união completa em `INPUT` (`MOUSEINPUT`, `KEYBDINPUT` e `HARDWAREINPUT`).
   - Adquira e libere `SetThreadExecutionState` na mesma thread principal.
   - Mantenha o delegate de `SetConsoleCtrlHandler` em campo `static`.

## Como abrir Issues

- Use os formulários disponíveis em `.github/ISSUE_TEMPLATE/` para relatar bugs ou propor melhorias.
- Em relatos de bug, inclua a saída de `quero-cafe --version`, a versão do Windows e os passos para reproduzir.

## Como enviar Pull Requests

1. Crie uma branch pequena e focada para sua alteração.
2. Garanta que `powershell -ExecutionPolicy Bypass -File .\build.ps1 -Test` passe sem erros nem warnings.
3. Se alterar opções de linha de comando ou comportamento visível ao usuário, atualize:
   - `PrintHelp()` em `src/Program.cs`
   - As documentações padrão em `en-US` na raiz (`README.md`, `CHANGELOG.md` na seção `[Unreleased]` ou versão correspondente, etc.) e suas versões em `pt-BR` em `docs/pt-BR/`
   - `tests/QueroCafeTests.cs`
4. Abra o Pull Request descrevendo claramente o problema resolvido e os testes executados.
