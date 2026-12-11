## Resumo

<!-- Descreva o que foi alterado e por quê. -->

## Issue relacionada

<!-- Ex: Closes #12 -->

## Checklist

- [ ] `powershell -ExecutionPolicy Bypass -File .\build.ps1 -Test` compilou com `/warnaserror+` e todos os testes passaram
- [ ] Compatibilidade com **C# 5** (`.NET Framework 4.x`) e **zero dependências externas** preservadas
- [ ] Arquivos mantidos em UTF-8 (sem BOM) e quebras de linha `LF`
- [ ] `--help` (`src/Program.cs`), documentação padrão em `en-US` (`README.md`, `CHANGELOG.md`), contrapartes em `docs/pt-BR/` e `tests/QueroCafeTests.cs` atualizados (quando aplicável)
