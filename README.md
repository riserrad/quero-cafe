# quero-cafe

Utilitário de linha de comando para manter o Windows acordado.

## Uso

```powershell
# Modo padrão: impede suspensão do sistema por ociosidade
quero-cafe

# Modo forte:
# - Impede suspensão do sistema e da tela (SetThreadExecutionState + PowerCreateRequest)
# - Acorda a tela / reinicia o timer de ociosidade
# - Envia um pulso sutil de atividade (tecla F15 via SendInput a cada 59s) para evitar bloqueio e status Ausente
quero-cafe --forte

# Com tempo limite em segundos (ex: 1 hora = 3600s)
quero-cafe --forte -t 3600
quero-cafe -t 1800
```

## Opções

- `(sem opções)`: impede a suspensão do sistema por ociosidade.
- `--forte`: impede a suspensão do sistema e da tela, acorda a tela e envia um pulso periódico com a tecla `F15` a cada 59s para evitar bloqueio por inatividade e status Ausente.
- `-t`, `--tempo <segundos>`: encerra automaticamente após a duração informada.
- `-h`, `--help`: exibe a ajuda.
- `-v`, `--version`: exibe a versão.

## Build, Testes e Instalação

Usa apenas o compilador C# nativo do Windows (`.NET Framework 4.x`, sem dependências externas):

```powershell
# Compilar e rodar os testes
powershell -ExecutionPolicy Bypass -File .\build.ps1 -Test

# Compilar e adicionar bin\ ao PATH do usuário
powershell -ExecutionPolicy Bypass -File .\install.ps1
```
