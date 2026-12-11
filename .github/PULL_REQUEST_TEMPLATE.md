<!-- Versão em português disponível em .github/PULL_REQUEST_TEMPLATE/pt-br.md (use ?template=pt-br.md na URL do PR) -->

## Summary

<!-- Describe what was changed and why. -->

## Related Issue

<!-- e.g., Closes #12 -->

## Checklist

- [ ] `powershell -ExecutionPolicy Bypass -File .\build.ps1 -Test` compiled with `/warnaserror+` and all tests passed
- [ ] **C# 5** (`.NET Framework 4.x`) compatibility and **zero external dependencies** preserved
- [ ] Files kept in UTF-8 (without BOM) and `LF` line endings
- [ ] `--help` (`src/Program.cs`), `en-US` docs (`README.md`, `CHANGELOG.md`), `docs/pt-BR/` counterparts, and `tests/QueroCafeTests.cs` updated (when applicable)
