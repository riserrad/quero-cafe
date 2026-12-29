using System;

namespace QueroCafe
{
    public static class Messages
    {
        public static string MissingTimeValue(string flag, AppLanguage lang)
        {
            if (lang == AppLanguage.PtBr)
            {
                return string.Format("A opção '{0}' exige uma duração (ex: {0} 3600, {0} 30m, {0} 1h30m).", flag);
            }

            return string.Format("Option '{0}' requires a duration (e.g., {0} 3600, {0} 30m, {0} 1h30m).", flag);
        }

        public static string InvalidTimeValue(string flag, string rawValue, AppLanguage lang)
        {
            if (lang == AppLanguage.PtBr)
            {
                return string.Format("Valor inválido para '{0}': '{1}'. Informe segundos (ex: 3600) ou unidades h/m/s (ex: 1h30m), acima de zero e até 720h (30 dias).", flag, rawValue);
            }

            return string.Format("Invalid value for '{0}': '{1}'. Provide seconds (e.g., 3600) or h/m/s units (e.g., 1h30m), above zero and up to 720h (30 days).", flag, rawValue);
        }

        public static string InvalidMinBattery(AppLanguage lang)
        {
            return lang == AppLanguage.PtBr
                ? "A opção '--min-battery' exige um número inteiro de 1 a 99."
                : "Option '--min-battery' requires an integer from 1 to 99.";
        }

        public static string MissingUntilValue(string flag, AppLanguage lang)
        {
            if (lang == AppLanguage.PtBr)
            {
                return string.Format("A opção '{0}' exige um horário no formato HH:MM (ex: {0} 18:30).", flag);
            }

            return string.Format("Option '{0}' requires a time in HH:MM format (e.g., {0} 18:30).", flag);
        }

        public static string InvalidUntilValue(string flag, string rawValue, AppLanguage lang)
        {
            if (lang == AppLanguage.PtBr)
            {
                return string.Format("Horário inválido para '{0}': '{1}'. Use HH:MM no formato 24 horas (00:00 a 23:59).", flag, rawValue);
            }

            return string.Format("Invalid time for '{0}': '{1}'. Use 24-hour HH:MM (00:00 to 23:59).", flag, rawValue);
        }

        public static string TimeUntilCombinedError(AppLanguage lang)
        {
            if (lang == AppLanguage.PtBr)
            {
                return "As opções '--tempo' e '--until' não podem ser combinadas.";
            }

            return "Options '--time' and '--until' cannot be combined.";
        }

        public static string MissingLangValue(string flag, AppLanguage lang)
        {
            if (lang == AppLanguage.PtBr)
            {
                return string.Format("A opção '{0}' exige um idioma (valores aceitos: pt-BR, en-US).", flag);
            }

            return string.Format("Option '{0}' requires a language (supported values: en-US, pt-BR).", flag);
        }

        public static string InvalidLangValue(string flag, string rawValue, AppLanguage lang)
        {
            if (lang == AppLanguage.PtBr)
            {
                return string.Format("Idioma inválido para '{0}': '{1}'. Valores aceitos: pt-BR, en-US.", flag, rawValue);
            }

            return string.Format("Invalid language for '{0}': '{1}'. Supported values: en-US, pt-BR.", flag, rawValue);
        }

        public static string MissingSetLangValue(string flag, AppLanguage lang)
        {
            if (lang == AppLanguage.PtBr)
            {
                return string.Format("A opção '{0}' exige um idioma (valores aceitos: pt-BR, en-US, auto).", flag);
            }

            return string.Format("Option '{0}' requires a language (supported values: en-US, pt-BR, auto).", flag);
        }

        public static string InvalidSetLangValue(string flag, string rawValue, AppLanguage lang)
        {
            if (lang == AppLanguage.PtBr)
            {
                return string.Format("Idioma inválido para '{0}': '{1}'. Valores aceitos: pt-BR, en-US, auto.", flag, rawValue);
            }

            return string.Format("Invalid language for '{0}': '{1}'. Supported values: en-US, pt-BR, auto.", flag, rawValue);
        }

        public static string SetLangCombinedError(AppLanguage lang)
        {
            if (lang == AppLanguage.PtBr)
            {
                return "A opção '--set-lang' não pode ser combinada com opções de execução ou '--lang'.";
            }

            return "Option '--set-lang' cannot be combined with execution options or '--lang'.";
        }

        public static string UnknownOption(string arg, AppLanguage lang)
        {
            if (lang == AppLanguage.PtBr)
            {
                return string.Format("Opção desconhecida: '{0}'. Use --help para ver as opções.", arg);
            }

            return string.Format("Unknown option: '{0}'. Use --help to see available options.", arg);
        }

        public static string UsageLine(AppLanguage lang)
        {
            if (lang == AppLanguage.PtBr)
            {
                return "Uso: quero-cafe [--display | --forte] [-t <duração> | --until <HH:MM>] [--ac-only] [--min-battery <1-99>]";
            }

            return "Usage: quero-cafe [--display | --strong] [-t <duration> | --until <HH:MM>] [--ac-only] [--min-battery <1-99>]";
        }

        public static string LanguageSaved(AppLanguage savedLang)
        {
            if (savedLang == AppLanguage.PtBr)
            {
                return string.Format("Idioma configurado para: {0}.", Localization.ToCode(savedLang));
            }

            return string.Format("Language set to: {0}.", Localization.ToCode(savedLang));
        }

        public static string LanguageResetAuto(AppLanguage activeOsLang)
        {
            if (activeOsLang == AppLanguage.PtBr)
            {
                return string.Format("Idioma redefinido para detecção automática do sistema (atual: {0}).", Localization.ToCode(activeOsLang));
            }

            return string.Format("Language reset to automatic OS detection (current: {0}).", Localization.ToCode(activeOsLang));
        }

        public static string SendInputUnavailableWarning(int win32Error, AppLanguage lang)
        {
            if (lang == AppLanguage.PtBr)
            {
                return string.Format(
                    "Aviso: pulso de atividade (SendInput) indisponível (Win32 {0}); mantendo apenas APIs de energia.",
                    win32Error);
            }

            return string.Format(
                "Warning: activity pulse (SendInput) unavailable (Win32 {0}); keeping power APIs active only.",
                win32Error);
        }

        public static string[] StartupBannerLines()
        {
            return new string[]
            {
                "         ++-+**%@@@@%%*",
                "       #=+=+*#@@@@@@@##*+                  %#%@@",
                "       ::--::-+*#*++++**=                   *+==+*",
                "      -.=-:::::+#:..:==+=.                   %+::+@",
                "      .-=====-=%#+*+=**+-.               *+*+==+#@@@#",
                "      .=----:....:-+++++-.               #=::-=*#%%@%%",
                "      -......   :=-.:.:-==                %+-:::-=+*#%",
                "       :...       .:-:..-                   --::::::-*",
                "       :.... ...::----..                    ==-:::::-*",
                "       ....::--==+=:::..                    *+-:::::-+",
                "::..............::......:::                 --:::::::=",
                "........................::-:--:-:           :::::::::=",
                "............::.::..::::::::::..:::::::      -::::::::=",
                "..............:.....:::::::......::::::::::.:::::::::-",
                ".................::::::::...................::::::::::",
                "........       Q U E R O   C A F É É É !       .......",
                "...........:::::::::::::....................::::::::::"
            };
        }

        public static string StartupModeLabel(AwakeMode mode, AppLanguage lang)
        {
            bool ptBr = lang == AppLanguage.PtBr;
            switch (mode)
            {
                case AwakeMode.Strong:
                    return ptBr
                        ? "Modo forte ativo (--forte): impedindo suspensão do sistema, da tela e simulando atividade periódica."
                        : "Strong mode active (--strong): preventing system and display sleep, and simulating periodic activity.";
                case AwakeMode.Display:
                    return ptBr
                        ? "Modo tela ativo (--display): impedindo suspensão do sistema e da tela."
                        : "Display mode active (--display): preventing system and display sleep.";
                default:
                    return ptBr
                        ? "Modo padrão ativo: impedindo suspensão do sistema por ociosidade."
                        : "Default mode active: preventing system idle sleep.";
            }
        }

        public static string StartupDurationLine(string formattedSeconds, AppLanguage lang)
        {
            if (lang == AppLanguage.PtBr)
            {
                return string.Format("Duração configurada: {0}s. Pressione Ctrl+C para encerrar antes.", formattedSeconds);
            }

            return string.Format("Configured duration: {0}s. Press Ctrl+C to stop earlier.", formattedSeconds);
        }

        public static string StartupEndTimeLine(string formattedEndTime, AppLanguage lang)
        {
            if (lang == AppLanguage.PtBr)
            {
                return string.Format("Término previsto: {0}.", formattedEndTime);
            }

            return string.Format("Ends at: {0}.", formattedEndTime);
        }

        public static string StartupUntilNextDayLine(string requestedTime, AppLanguage lang)
        {
            if (lang == AppLanguage.PtBr)
            {
                return string.Format("O horário {0} já passou hoje; usando o de amanhã.", requestedTime);
            }

            return string.Format("{0} has already passed today; using tomorrow.", requestedTime);
        }

        public static string StartupStopPrompt(AppLanguage lang)
        {
            if (lang == AppLanguage.PtBr)
            {
                return "Pressione Ctrl+C para encerrar.";
            }

            return "Press Ctrl+C to stop.";
        }

        public static string StoppedInterrupted(AppLanguage lang)
        {
            if (lang == AppLanguage.PtBr)
            {
                return "quero-cafe encerrado.";
            }

            return "quero-cafe stopped.";
        }

        public static string StoppedOnBattery(bool acOnly, int percent, AppLanguage lang)
        {
            if (lang == AppLanguage.PtBr)
            {
                return acOnly
                    ? "Computador na bateria. quero-cafe encerrado (--ac-only)."
                    : string.Format("Bateria em {0}%. quero-cafe encerrado (--min-battery).", percent);
            }

            return acOnly
                ? "Running on battery. quero-cafe stopped (--ac-only)."
                : string.Format("Battery at {0}%. quero-cafe stopped (--min-battery).", percent);
        }

        public static string StoppedTimeout(AppLanguage lang)
        {
            if (lang == AppLanguage.PtBr)
            {
                return "Tempo concluído. quero-cafe encerrado.";
            }

            return "Time completed. quero-cafe stopped.";
        }

        public static string RuntimeError(string message, AppLanguage lang)
        {
            if (lang == AppLanguage.PtBr)
            {
                return string.Format("Erro: {0}", message);
            }

            return string.Format("Error: {0}", message);
        }

        public static string PowerRequestReason(AwakeMode mode, AppLanguage lang)
        {
            bool ptBr = lang == AppLanguage.PtBr;
            switch (mode)
            {
                case AwakeMode.Strong:
                    return ptBr
                        ? "quero-cafe --forte: mantendo sistema e tela acordados"
                        : "quero-cafe --strong: keeping system and display awake";
                case AwakeMode.Display:
                    return ptBr
                        ? "quero-cafe --display: mantendo sistema e tela acordados"
                        : "quero-cafe --display: keeping system and display awake";
                default:
                    return ptBr
                        ? "quero-cafe: mantendo sistema acordado"
                        : "quero-cafe: keeping system awake";
            }
        }

        public static string PowerApiFailure(AppLanguage lang)
        {
            if (lang == AppLanguage.PtBr)
            {
                return "Não foi possível ativar o bloqueio de suspensão nas APIs de energia do Windows.";
            }

            return "Could not enable sleep prevention via Windows power APIs.";
        }

        public static string[] HelpLines(AppLanguage lang)
        {
            if (lang == AppLanguage.PtBr)
            {
                return new string[]
                {
                    "quero-cafe - Mantém o Windows acordado pela linha de comando",
                    "",
                    "Uso:",
                    "  quero-cafe [opções]",
                    "",
                    "Opções:",
                    "  (sem opções)              Impede a suspensão do sistema por ociosidade.",
                    "  --display                 Impede suspensão do sistema e da tela, sem pulso de teclado.",
                    "                            Protetor de tela, bloqueio por inatividade e status Ausente",
                    "                            ainda podem ocorrer.",
                    "  --forte, --strong         Impede suspensão do sistema e da tela, acorda a tela e envia",
                    "                            pulso sutil de atividade (tecla F15 a cada 59s) para evitar",
                    "                            bloqueio por inatividade e status Ausente.",
                    "  -t, --tempo, --time <dur> Encerra após a duração: segundos (3600) ou h/m/s (30m, 1h30m).",
                    "  --until <HH:MM>           Encerra no horário informado (24h); se já passou, amanhã.",
                    "                            Não pode ser combinada com -t.",
                    "  --ac-only                 Encerra quando o computador estiver na bateria.",
                    "  --min-battery <1-99>      Na bateria, encerra quando a carga atingir ou ficar abaixo",
                    "                            da porcentagem indicada.",
                    "  --lang <código>           Define o idioma apenas para esta execução (veja Idiomas",
                    "                            suportados abaixo).",
                    "  --set-lang <código|auto>  Salva o idioma padrão do usuário, ou 'auto' para seguir o Windows",
                    "                            (veja Idiomas suportados abaixo).",
                    "  -h, --help                Exibe esta ajuda.",
                    "  -v, --version             Exibe a versão.",
                    "",
                    "Idiomas suportados:",
                    "  pt-BR                     Português (Brasil)",
                    "  en-US                     Inglês (Estados Unidos)",
                    "  auto                      Automático - usa o idioma de exibição do Windows (apenas em --set-lang)",
                    "",
                    "Precedência de idioma:",
                    "  --lang > variável QUERO_CAFE_LANG > configuração salva > idioma do Windows",
                    "  (pt-BR se o Windows estiver em Português (Brasil); en-US nos demais idiomas).",
                    "",
                    "Exemplos:",
                    "  quero-cafe",
                    "  quero-cafe --display",
                    "  quero-cafe --forte",
                    "  quero-cafe --forte -t 1h30m",
                    "  quero-cafe --until 18:30",
                    "  quero-cafe --min-battery 20",
                    "  quero-cafe --set-lang en-US"
                };
            }

            return new string[]
            {
                "quero-cafe - Keeps Windows awake from the command line",
                "",
                "Usage:",
                "  quero-cafe [options]",
                "",
                "Options:",
                "  (no options)              Prevents system sleep due to idle timeout.",
                "  --display                 Prevents system and display sleep, with no keyboard pulse.",
                "                            The screen saver, idle lock and Away status may still apply.",
                "  --strong, --forte         Prevents system and display sleep, wakes the display, and sends",
                "                            a subtle activity pulse (F15 key every 59s) to prevent idle",
                "                            lock and Away status.",
                "  -t, --time, --tempo <dur> Exits after a duration: seconds (3600) or h/m/s (30m, 1h30m).",
                "  --until <HH:MM>           Exits at that 24-hour local time; tomorrow if already passed.",
                "                            Cannot be combined with -t.",
                "  --ac-only                 Exits when the computer is running on battery.",
                "  --min-battery <1-99>      On battery, exits at or below the specified percentage.",
                "  --lang <code>             Overrides the language for this execution only (see Supported",
                "                            Languages below).",
                "  --set-lang <code|auto>    Saves the default user language, or 'auto' to follow Windows",
                "                            (see Supported Languages below).",
                "  -h, --help                Displays this help message.",
                "  -v, --version             Displays the version.",
                "",
                "Supported Languages:",
                "  en-US                     English (United States)",
                "  pt-BR                     Portuguese (Brazil)",
                "  auto                      Automatic - uses the Windows display language (--set-lang only)",
                "",
                "Language Precedence:",
                "  --lang > QUERO_CAFE_LANG env var > saved config > Windows display language",
                "  (pt-BR if Windows is in Portuguese (Brazil); en-US for all other languages).",
                "",
                "Examples:",
                "  quero-cafe",
                "  quero-cafe --display",
                "  quero-cafe --strong",
                "  quero-cafe --strong -t 1h30m",
                "  quero-cafe --until 18:30",
                "  quero-cafe --min-battery 20",
                "  quero-cafe --set-lang pt-BR"
            };
        }
    }
}
