# quero-cafe

> **Idioma:** [English (en-US)](../../README.md) | Português (pt-BR)

![Plataforma: Windows](https://img.shields.io/badge/plataforma-Windows-0078D6?style=flat-square)
![Dependências: Zero](https://img.shields.io/badge/depend%C3%AAncias-zero-2EA44F?style=flat-square)
![Licença: MIT](https://img.shields.io/badge/licen%C3%A7a-MIT-blue?style=flat-square)

Utilitário de linha de comando leve e nativo para manter o Windows acordado sem depender de pacotes externos, runtimes extras ou privilégios de administrador.

## Recursos

- **Zero dependências**: compilado com o `.NET Framework 4.x` integrado ao próprio Windows.
- **CLI bilíngue (`pt-BR` / `en-US`)**: detecta automaticamente o idioma de exibição do Windows (`pt-BR` usa português; qualquer outro idioma usa `en-US`) e permite configurar ou sobrescrever o idioma.
- **Modo padrão**: impede a suspensão do sistema por ociosidade.
- **Modo tela (`--display`)**: impede a suspensão do sistema e da tela e acorda a tela, sem enviar teclas. Protetor de tela, bloqueio por inatividade e status Ausente ainda podem ocorrer.
- **Modo forte (`--forte` / `--strong`)**: impede a suspensão do sistema e da tela, acorda a tela e envia um pulso periódico sutil com a tecla `F15` a cada 59 segundos para evitar bloqueio por inatividade e status Ausente.
- **Tempo limite opcional (`-t` / `--tempo` / `--time`, ou `--until`)**: encerra automaticamente após uma duração ou em um horário.
- **Banner ASCII inspirado no meme**: exibe uma arte ASCII do meme "QUERO CAFÉÉÉ!" ao iniciar a sessão.
- **Encerramento limpo**: libera os requests de energia na thread principal ao finalizar o tempo ou ao pressionar `Ctrl+C`.

## Pré-requisitos

- Windows 10 ou 11 (`.NET Framework 4.x` já vem integrado ao sistema).
- PowerShell 5.1 ou posterior (para compilação local via scripts).

## Instalação

### Opção 1: Instalar via WinGet (recomendado)

```powershell
winget install riserrad.quero-cafe
```

Após a instalação, abra um novo terminal e use `quero-cafe` de qualquer diretório. Para atualizar futuramente:

```powershell
winget upgrade riserrad.quero-cafe
```

### Opção 2: Compilar a partir do código-fonte

```powershell
git clone https://github.com/riserrad/quero-cafe.git
cd quero-cafe
powershell -ExecutionPolicy Bypass -File .\install.ps1
```

O script compila `bin\quero-cafe.exe` e adiciona a pasta `bin\` ao `PATH` do usuário. Após isso, abra um novo terminal e use `quero-cafe` de qualquer diretório.

### Opção 3: Baixar binário pronto (GitHub Releases)

1. Baixe `quero-cafe.exe` e `SHA256SUMS.txt` na página de **Releases** do repositório.
2. Verifique a integridade do executável antes de usar:
   ```powershell
   Get-FileHash .\quero-cafe.exe -Algorithm SHA256
   Get-Content .\SHA256SUMS.txt
   ```
3. Coloque o `quero-cafe.exe` em uma pasta incluída no seu `PATH`.

## Uso

```powershell
# Modo padrão: impede suspensão do sistema por ociosidade
quero-cafe

# Modo tela: impede suspensão do sistema e da tela, sem teclas
# (protetor de tela, bloqueio por inatividade e status Ausente ainda podem ocorrer)
quero-cafe --display

# Modo forte: impede suspensão do sistema e da tela + pulso periódico com F15 a cada 59s
quero-cafe --forte
quero-cafe --strong

# Com duração: segundos puros ou unidades h/m/s
quero-cafe --forte -t 1h30m
quero-cafe -t 30m
quero-cafe -t 1800
quero-cafe --tempo=0.5

# Até um horário local (HH:MM, 24 horas)
quero-cafe --until 18:30

# Configuração de idioma e override por execução
quero-cafe --set-lang en-US
quero-cafe --set-lang pt-BR
quero-cafe --set-lang auto
quero-cafe --lang en-US --strong
```

## Opções

| Opção | Descrição |
| ----- | --------- |
| *(sem opções)* | Impede a suspensão do sistema por ociosidade. |
| `--display` | Impede suspensão do sistema e da tela e acorda a tela, sem enviar teclas. Protetor de tela, bloqueio por inatividade e status Ausente ainda podem ocorrer. `--forte` tem precedência se ambas forem usadas. |
| `--forte`, `--strong` | Impede suspensão do sistema e da tela, acorda a tela e envia pulso periódico com a tecla `F15` a cada 59s. |
| `-t`, `--tempo`, `--time <duração>` | Encerra automaticamente após a duração (veja [Durações e horário de término](#durações-e-horário-de-término)). |
| `--until <HH:MM>` | Encerra automaticamente nesse horário local. Não pode ser combinada com `-t`. |
| `--lang <código>` | Define o idioma da CLI apenas para esta execução (veja [Idioma](#idioma) abaixo). |
| `--set-lang <código\|auto>` | Salva o idioma padrão do usuário em `%APPDATA%\quero-cafe\config.ini`, ou `auto` para seguir o Windows (veja [Idioma](#idioma) abaixo). |
| `-h`, `--help` | Exibe a ajuda. |
| `-v`, `--version` | Exibe a versão. |

## Durações e horário de término

`-t` aceita segundos puros (`3600`, `0.5`) ou unidades inteiras `h`, `m` e `s`, nessa ordem (`2h`, `30m`, `1h30m`, `1h15s`). O valor deve ser maior que zero e de no máximo 30 dias (`720h`, ou `2592000` segundos).

`--until` recebe um horário local no formato 24 horas (`18:30`, `8:05`):

- Se esse horário já passou hoje (ou é o instante atual), vale o de amanhã, e a saída inicial avisa isso.
- O instante de término é fixado na inicialização e a sessão segue o relógio do sistema: se o computador ficou suspenso além desse instante, o `quero-cafe` encerra em até cerca de um minuto após retomar.
- Um horário pulado pelo horário de verão avança para o próximo horário válido; um horário repetido usa a próxima ocorrência.

Com qualquer uma das opções, o horário de término é exibido na inicialização.

## Idioma

### Idiomas suportados

| Código | Idioma |
| ------ | ------ |
| `pt-BR` | Português (Brasil) |
| `en-US` | Inglês (Estados Unidos) |
| `auto` | Automático — usa o idioma de exibição do Windows (apenas em `--set-lang`) |

### Precedência de idioma

O `quero-cafe` resolve o idioma ativo nesta ordem de precedência:

1. **`--lang <código>`**: sobrescreve o idioma apenas para a execução atual.
2. **Variável de ambiente `QUERO_CAFE_LANG`**: sobrescreve a configuração salva quando definida como `pt-BR` ou `en-US`.
3. **Configuração salva do usuário (`%APPDATA%\quero-cafe\config.ini`)**: definida com `quero-cafe --set-lang <código|auto>`.
4. **Idioma de exibição do Windows**: usa `pt-BR` se o Windows estiver em Português (Brasil), e `en-US` em qualquer outro idioma.

## Códigos de saída

| Código | Significado |
| ------ | ----------- |
| `0` | Execução concluída, interrupção limpa (`Ctrl+C`), `--help` ou `--version`. |
| `2` | Erro de sintaxe ou valor inválido nos argumentos da linha de comando. |
| `1` | Erro inesperado em tempo de execução. |

## Como funciona

O `quero-cafe` utiliza exclusivamente APIs nativas do Windows:

1. **`SetThreadExecutionState` (`kernel32.dll`)**: mantém o estado de execução contínuo (`ES_CONTINUOUS | ES_SYSTEM_REQUIRED` no modo padrão, adicionando `ES_DISPLAY_REQUIRED` nos modos `--display` e `--forte` / `--strong`).
2. **`PowerCreateRequest` / `PowerSetRequest` / `PowerClearRequest` (`kernel32.dll`)**: cria solicitações explícitas de energia (`PowerRequestSystemRequired`, `PowerRequestExecutionRequired` e, em `--display` e `--forte` / `--strong`, `PowerRequestDisplayRequired`) que são limpas ao encerrar.
3. **`SendInput` (`user32.dll`)**: apenas no modo `--forte` / `--strong` (nunca só com `--display`), envia a cada 59s um pressionamento virtual da tecla `F15` (tecla neutra que não interfere na digitação normal). Caso o ambiente restrinja `SendInput`, um aviso não-fatal é exibido em `stderr` e as APIs de energia continuam ativas.

## Build e Testes

```powershell
# Compilar e executar todos os testes (unitários, Win32 e E2E)
powershell -ExecutionPolicy Bypass -File .\build.ps1 -Test
```

## Desinstalação

```powershell
# Se instalado via WinGet
winget uninstall quero-cafe

# Se instalado a partir do código-fonte: remove bin\ do PATH do usuário
powershell -ExecutionPolicy Bypass -File .\uninstall.ps1

# Se instalado a partir do código-fonte: remove do PATH do usuário, apaga a pasta bin\ e remove o config.ini salvo
powershell -ExecutionPolicy Bypass -File .\uninstall.ps1 -RemoveBin
```

## Contribuindo

Contribuições são muito bem-vindas! Leia o guia em [CONTRIBUTING.md](CONTRIBUTING.md) e o [Código de Conduta](CODE_OF_CONDUCT.md).

## Segurança

Para relatar vulnerabilidades ou entender o escopo técnico de segurança, consulte [SECURITY.md](SECURITY.md).

## Licença

Distribuído sob a licença MIT. Veja [LICENSE](../../LICENSE) para mais detalhes.
