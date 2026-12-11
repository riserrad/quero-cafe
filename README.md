# quero-cafe

Utilitário de linha de comando para Windows equivalente ao `caffeinate` do macOS.

## Uso

```powershell
# Modo padrão (equivale a caffeinate -i): impede suspensão do sistema por ociosidade
quero-cafe

# Modo forte (equivale a caffeinate -disu):
# - Impede suspensão do sistema e da tela (SetThreadExecutionState + PowerCreateRequest)
# - Acorda a tela / reinicia o timer de ociosidade
# - Envia um pulso sutil de atividade (tecla F15 via SendInput a cada 59s) para evitar bloqueio e status Ausente
quero-cafe --forte

# Com tempo limite em segundos (ex: 1 hora = 3600s)
quero-cafe --forte -t 3600
quero-cafe -t 1800
```

## Opções

- `(sem opções)`: impede a suspensão do sistema por ociosidade (`-i`).
- `--forte`: equivale a `caffeinate -disu` + pulso periódico com tecla `F15` a cada 59s.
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
