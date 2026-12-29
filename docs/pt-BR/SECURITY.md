# Política de Segurança

> **Idioma:** [English (en-US)](../../SECURITY.md) | Português (pt-BR)

## Versões suportadas

| Versão | Suporte |
| ------ | ------- |
| 1.x    | Suportada |

## Como reportar uma vulnerabilidade

Por favor, **não** abra uma issue pública para relatar vulnerabilidades de segurança.

Em vez disso, utilize o recurso **Report a vulnerability** (Private Vulnerability Reporting) na aba **Security** deste repositório no GitHub, descrevendo:

- Versão afetada (`quero-cafe --version`);
- Passos para reproduzir o problema;
- Impacto esperado e eventual sugestão de mitigação.

Responderemos o mais rápido possível para confirmar o recebimento e coordenar a correção antes da divulgação pública.

## Escopo e transparência técnica

Para facilitar auditoria:

- O `quero-cafe.exe` é compilado exclusivamente a partir dos arquivos em `src/` usando o compilador nativo do `.NET Framework 4.x`, sem dependências externas.
- Não requer privilégios de administrador para uso normal.
- Não faz conexões de rede, não envia telemetria e não persiste dados em disco ou registro durante a execução.
- Atua apenas por meio de APIs nativas do Windows:
  - `SetThreadExecutionState` e `PowerCreateRequest` / `PowerSetRequest` / `PowerClearRequest` (`kernel32.dll`) para gerenciamento de energia;
  - `GetSystemPowerStatus` (`kernel32.dll`) consulta a fonte de alimentação e o nível da bateria para `--ac-only` e `--min-battery` sem alterar as configurações de energia.
  - `SendInput` (`user32.dll`) enviando apenas a tecla `VK_F15` periodicamente quando `--forte` está ativo.
- Os binários publicados no GitHub Releases acompanham `SHA256SUMS.txt` para verificação de integridade.
