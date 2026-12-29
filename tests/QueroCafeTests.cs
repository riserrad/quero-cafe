using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace QueroCafe.Tests
{
    internal static class QueroCafeTests
    {
        private static int _passed;
        private static int _failed;

        private static int Main(string[] args)
        {
            string exePath = args.Length > 0 ? args[0] : Path.GetFullPath(@"bin\quero-cafe.exe");

            RunLocalizationTests();
            RunStartupBannerTests();
            RunUserConfigTests();
            RunCliOptionTests();
            RunBatteryGuardTests();
            RunDurationTests();
            RunUntilTests();
            RunNativePowerTests();
            RunEndToEndTests(exePath);

            Console.WriteLine();
            Console.WriteLine(string.Format("Resumo: {0} passaram, {1} falharam.", _passed, _failed));
            return _failed == 0 ? 0 : 1;
        }

        private static void RunLocalizationTests()
        {
            Assert(Localization.DetectOsLanguage("pt-BR") == AppLanguage.PtBr,
                "Localization: DetectOsLanguage('pt-BR') -> PtBr");
            Assert(Localization.DetectOsLanguage("PT-br") == AppLanguage.PtBr,
                "Localization: DetectOsLanguage('PT-br') -> PtBr");
            Assert(Localization.DetectOsLanguage("en-US") == AppLanguage.EnUs,
                "Localization: DetectOsLanguage('en-US') -> EnUs");
            Assert(Localization.DetectOsLanguage("pt-PT") == AppLanguage.EnUs,
                "Localization: DetectOsLanguage('pt-PT') -> EnUs");
            Assert(Localization.DetectOsLanguage("es-ES") == AppLanguage.EnUs,
                "Localization: DetectOsLanguage('es-ES') -> EnUs");
            Assert(Localization.DetectOsLanguage("") == AppLanguage.EnUs,
                "Localization: DetectOsLanguage('') -> EnUs");
            Assert(Localization.DetectOsLanguage((string)null) == AppLanguage.EnUs,
                "Localization: DetectOsLanguage(null) -> EnUs");

            AppLanguage parsed;
            Assert(Localization.TryParseLanguage("pt-BR", out parsed) && parsed == AppLanguage.PtBr,
                "Localization: TryParseLanguage('pt-BR')");
            Assert(Localization.TryParseLanguage("  pt-br ", out parsed) && parsed == AppLanguage.PtBr,
                "Localization: TryParseLanguage('  pt-br ')");
            Assert(Localization.TryParseLanguage("en-US", out parsed) && parsed == AppLanguage.EnUs,
                "Localization: TryParseLanguage('en-US')");
            Assert(Localization.TryParseLanguage("EN-US", out parsed) && parsed == AppLanguage.EnUs,
                "Localization: TryParseLanguage('EN-US')");
            Assert(!Localization.TryParseLanguage("pt", out parsed),
                "Localization: TryParseLanguage rejeita 'pt'");
            Assert(!Localization.TryParseLanguage("en", out parsed),
                "Localization: TryParseLanguage rejeita 'en'");
            Assert(!Localization.TryParseLanguage("pt-PT", out parsed),
                "Localization: TryParseLanguage rejeita 'pt-PT'");
            Assert(!Localization.TryParseLanguage("auto", out parsed),
                "Localization: TryParseLanguage rejeita 'auto'");
            Assert(!Localization.TryParseLanguage("", out parsed),
                "Localization: TryParseLanguage rejeita vazio");
            Assert(!Localization.TryParseLanguage(null, out parsed),
                "Localization: TryParseLanguage rejeita null");

            Assert(Localization.IsAutoKeyword("auto"), "Localization: IsAutoKeyword('auto')");
            Assert(Localization.IsAutoKeyword(" AUTO "), "Localization: IsAutoKeyword(' AUTO ')");
            Assert(!Localization.IsAutoKeyword("en-US"), "Localization: IsAutoKeyword rejeita 'en-US'");
            Assert(!Localization.IsAutoKeyword(""), "Localization: IsAutoKeyword rejeita vazio");

            CultureInfo ptBrCulture = CultureInfo.GetCultureInfo("pt-BR");
            CultureInfo enUsCulture = CultureInfo.GetCultureInfo("en-US");
            CultureInfo ptPtCulture = CultureInfo.GetCultureInfo("pt-PT");

            Assert(Localization.ResolveLanguage(AppLanguage.EnUs, "pt-BR", AppLanguage.PtBr, ptBrCulture) == AppLanguage.EnUs,
                "Localization: precedência CLI > Env > Config > OS");
            Assert(Localization.ResolveLanguage(null, "en-US", AppLanguage.PtBr, ptBrCulture) == AppLanguage.EnUs,
                "Localization: precedência Env > Config > OS");
            Assert(Localization.ResolveLanguage(null, "invalid", AppLanguage.PtBr, enUsCulture) == AppLanguage.PtBr,
                "Localization: Env inválido cai para Config");
            Assert(Localization.ResolveLanguage(null, "invalid", null, ptBrCulture) == AppLanguage.PtBr,
                "Localization: Env inválido e Config null cai para OS (pt-BR)");
            Assert(Localization.ResolveLanguage(null, null, null, ptPtCulture) == AppLanguage.EnUs,
                "Localization: OS pt-PT cai para EnUs");
            Assert(Localization.ResolveLanguage(null, null, AppLanguage.EnUs, ptBrCulture) == AppLanguage.EnUs,
                "Localization: Config EnUs sobrepõe OS pt-BR");

            string ptHelpText = string.Join("\n", Messages.HelpLines(AppLanguage.PtBr));
            Assert(ptHelpText.Contains("Idiomas suportados:")
                && ptHelpText.Contains("Português (Brasil)")
                && ptHelpText.Contains("Inglês (Estados Unidos)")
                && ptHelpText.Contains("veja Idiomas"),
                "Messages: HelpLines(PtBr) contém idiomas suportados");

            string enHelpText = string.Join("\n", Messages.HelpLines(AppLanguage.EnUs));
            Assert(enHelpText.Contains("Supported Languages:")
                && enHelpText.Contains("English (United States)")
                && enHelpText.Contains("Portuguese (Brazil)")
                && enHelpText.Contains("see Supported"),
                "Messages: HelpLines(EnUs) contém idiomas suportados");
        }

        private static void RunStartupBannerTests()
        {
            string[] lines = Messages.StartupBannerLines();
            Assert(lines != null && lines.Length == 17,
                "Messages: StartupBannerLines retorna 17 linhas");

            if (lines == null)
            {
                return;
            }

            bool hasCaption = false;
            bool allTrimmedAndBounded = true;
            bool portraitAsciiOnly = true;

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                if (line == null || line != line.TrimEnd() || line.Length > 80)
                {
                    allTrimmedAndBounded = false;
                }

                if (line != null && line.Contains("Q U E R O   C A F É É É !"))
                {
                    hasCaption = true;
                }
                else if (line != null && !line.Contains("Q U E R O"))
                {
                    for (int j = 0; j < line.Length; j++)
                    {
                        char c = line[j];
                        if (c < 32 || c > 126)
                        {
                            portraitAsciiOnly = false;
                            break;
                        }
                    }
                }
            }

            Assert(allTrimmedAndBounded, "Messages: StartupBannerLines sem espaços à direita e <= 80 colunas");
            Assert(hasCaption, "Messages: StartupBannerLines contém legenda 'Q U E R O   C A F É É É !'");
            Assert(portraitAsciiOnly, "Messages: StartupBannerLines retrato usa apenas ASCII 7-bit imprimível");
        }

        private static void RunUserConfigTests()
        {
            string tempRoot = Path.Combine(Path.GetTempPath(), "quero-cafe-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempRoot);
            try
            {
                string configPath = Path.Combine(Path.Combine(tempRoot, "quero-cafe"), "config.ini");

                Assert(UserConfig.TryLoadLanguage(configPath) == null,
                    "UserConfig: arquivo inexistente retorna null");

                UserConfig.SaveLanguage(configPath, AppLanguage.EnUs);
                Assert(File.Exists(configPath), "UserConfig: config.ini criado");
                Assert(UserConfig.TryLoadLanguage(configPath) == AppLanguage.EnUs,
                    "UserConfig: salva e lê en-US");

                byte[] bytes = File.ReadAllBytes(configPath);
                bool hasUtf8Bom = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
                Assert(!hasUtf8Bom, "UserConfig: config.ini gravado sem UTF-8 BOM");

                string rawText = Encoding.UTF8.GetString(bytes);
                Assert(rawText.Contains("lang=en-US") && !rawText.Contains("\r\n"),
                    "UserConfig: config.ini usa lang=en-US e LF");

                UserConfig.SaveLanguage(configPath, AppLanguage.PtBr);
                Assert(UserConfig.TryLoadLanguage(configPath) == AppLanguage.PtBr,
                    "UserConfig: atualiza para pt-BR");

                UserConfig.SaveLanguage(configPath, null);
                Assert(!File.Exists(configPath), "UserConfig: SaveLanguage(null) remove config.ini quando vazio");
                Assert(UserConfig.TryLoadLanguage(configPath) == null,
                    "UserConfig: retorna null após remoção");

                string customDir = Path.GetDirectoryName(configPath);
                Directory.CreateDirectory(customDir);
                File.WriteAllText(
                    configPath,
                    "# comment\n; another comment\nother=value\n  lang = fr-FR \n",
                    new UTF8Encoding(false));
                Assert(UserConfig.TryLoadLanguage(configPath) == null,
                    "UserConfig: valor inválido retorna null");

                UserConfig.SaveLanguage(configPath, AppLanguage.PtBr);
                string updatedContent = File.ReadAllText(configPath, new UTF8Encoding(false));
                Assert(updatedContent.Contains("other=value") && updatedContent.Contains("lang=pt-BR")
                    && UserConfig.TryLoadLanguage(configPath) == AppLanguage.PtBr,
                    "UserConfig: preserva outras chaves ao atualizar lang");

                UserConfig.SaveLanguage(configPath, null);
                Assert(File.Exists(configPath), "UserConfig: mantém config.ini quando há outras chaves");
                string afterAuto = File.ReadAllText(configPath, new UTF8Encoding(false));
                Assert(afterAuto.Contains("other=value") && !afterAuto.Contains("lang="),
                    "UserConfig: remove apenas lang quando há outras chaves");
            }
            finally
            {
                if (Directory.Exists(tempRoot))
                {
                    Directory.Delete(tempRoot, true);
                }
            }
        }

        private static void RunCliOptionTests()
        {
            CliOptions o1 = CliOptions.Parse(new string[0]);
            Assert(o1.ErrorMessage == null && !o1.Strong && !o1.TimeoutSeconds.HasValue && !o1.ShowHelp && !o1.ShowVersion
                && !o1.LanguageOverride.HasValue && !o1.HasSetLanguage,
                "CliOptions: argumentos vazios");

            CliOptions o2 = CliOptions.Parse(new string[] { "--forte" });
            Assert(o2.ErrorMessage == null && o2.Strong && !o2.TimeoutSeconds.HasValue,
                "CliOptions: --forte");

            CliOptions o2b = CliOptions.Parse(new string[] { "--strong" });
            Assert(o2b.ErrorMessage == null && o2b.Strong && !o2b.TimeoutSeconds.HasValue,
                "CliOptions: --strong");

            CliOptions o3 = CliOptions.Parse(new string[] { "-t", "60" });
            Assert(o3.ErrorMessage == null && !o3.Strong && o3.TimeoutSeconds.HasValue && Math.Abs(o3.TimeoutSeconds.Value - 60.0) < 0.0001,
                "CliOptions: -t 60");

            CliOptions o4 = CliOptions.Parse(new string[] { "-t", "0.5" });
            Assert(o4.ErrorMessage == null && o4.TimeoutSeconds.HasValue && Math.Abs(o4.TimeoutSeconds.Value - 0.5) < 0.0001,
                "CliOptions: -t 0.5");

            CliOptions o5 = CliOptions.Parse(new string[] { "--tempo", "120" });
            Assert(o5.ErrorMessage == null && o5.TimeoutSeconds.HasValue && Math.Abs(o5.TimeoutSeconds.Value - 120.0) < 0.0001,
                "CliOptions: --tempo 120");

            CliOptions o5b = CliOptions.Parse(new string[] { "--time", "120" });
            Assert(o5b.ErrorMessage == null && o5b.TimeoutSeconds.HasValue && Math.Abs(o5b.TimeoutSeconds.Value - 120.0) < 0.0001,
                "CliOptions: --time 120");

            CliOptions o6 = CliOptions.Parse(new string[] { "-t=30" });
            Assert(o6.ErrorMessage == null && o6.TimeoutSeconds.HasValue && Math.Abs(o6.TimeoutSeconds.Value - 30.0) < 0.0001,
                "CliOptions: -t=30");

            CliOptions o7 = CliOptions.Parse(new string[] { "--tempo=15" });
            Assert(o7.ErrorMessage == null && o7.TimeoutSeconds.HasValue && Math.Abs(o7.TimeoutSeconds.Value - 15.0) < 0.0001,
                "CliOptions: --tempo=15");

            CliOptions o7b = CliOptions.Parse(new string[] { "--time=15" });
            Assert(o7b.ErrorMessage == null && o7b.TimeoutSeconds.HasValue && Math.Abs(o7b.TimeoutSeconds.Value - 15.0) < 0.0001,
                "CliOptions: --time=15");

            CliOptions o8 = CliOptions.Parse(new string[] { "--forte", "-t", "10" });
            Assert(o8.ErrorMessage == null && o8.Strong && o8.TimeoutSeconds.HasValue && Math.Abs(o8.TimeoutSeconds.Value - 10.0) < 0.0001,
                "CliOptions: --forte -t 10");

            CliOptions o8b = CliOptions.Parse(new string[] { "--strong", "--time", "10" });
            Assert(o8b.ErrorMessage == null && o8b.Strong && o8b.TimeoutSeconds.HasValue && Math.Abs(o8b.TimeoutSeconds.Value - 10.0) < 0.0001,
                "CliOptions: --strong --time 10");

            CliOptions o9 = CliOptions.Parse(new string[] { "-t", "10", "--forte" });
            Assert(o9.ErrorMessage == null && o9.Strong && o9.TimeoutSeconds.HasValue && Math.Abs(o9.TimeoutSeconds.Value - 10.0) < 0.0001,
                "CliOptions: -t 10 --forte");

            CliOptions o10 = CliOptions.Parse(new string[] { "-h" });
            Assert(o10.ErrorMessage == null && o10.ShowHelp, "CliOptions: -h");

            CliOptions o11 = CliOptions.Parse(new string[] { "--help" });
            Assert(o11.ErrorMessage == null && o11.ShowHelp, "CliOptions: --help");

            CliOptions o12 = CliOptions.Parse(new string[] { "-v" });
            Assert(o12.ErrorMessage == null && o12.ShowVersion, "CliOptions: -v");

            CliOptions o13 = CliOptions.Parse(new string[] { "--version" });
            Assert(o13.ErrorMessage == null && o13.ShowVersion, "CliOptions: --version");

            CliOptions o14 = CliOptions.Parse(new string[] { "--invalido" });
            Assert(o14.ErrorMessage != null, "CliOptions: flag inválida");

            CliOptions o15 = CliOptions.Parse(new string[] { "-t" });
            Assert(o15.ErrorMessage != null, "CliOptions: -t sem valor");

            CliOptions o16 = CliOptions.Parse(new string[] { "-t", "0" });
            Assert(o16.ErrorMessage != null, "CliOptions: -t 0");

            CliOptions o17 = CliOptions.Parse(new string[] { "-t", "-5" });
            Assert(o17.ErrorMessage != null, "CliOptions: -t -5");

            CliOptions o18 = CliOptions.Parse(new string[] { "-t", "abc" });
            Assert(o18.ErrorMessage != null, "CliOptions: -t abc");

            CliOptions o19 = CliOptions.Parse(new string[] { "--lang", "en-US" });
            Assert(o19.ErrorMessage == null && o19.LanguageOverride == AppLanguage.EnUs, "CliOptions: --lang en-US");

            CliOptions o20 = CliOptions.Parse(new string[] { "--lang=pt-BR" });
            Assert(o20.ErrorMessage == null && o20.LanguageOverride == AppLanguage.PtBr, "CliOptions: --lang=pt-BR");

            CliOptions o21 = CliOptions.Parse(new string[] { "--lang" });
            Assert(o21.ErrorMessage != null, "CliOptions: --lang sem valor");

            CliOptions o22 = CliOptions.Parse(new string[] { "--lang", "fr-FR" });
            Assert(o22.ErrorMessage != null, "CliOptions: --lang fr-FR inválido");

            CliOptions o23 = CliOptions.Parse(new string[] { "--set-lang", "en-US" });
            Assert(o23.ErrorMessage == null && o23.HasSetLanguage && o23.SetLanguageValue == AppLanguage.EnUs,
                "CliOptions: --set-lang en-US");

            CliOptions o24 = CliOptions.Parse(new string[] { "--set-lang=pt-BR" });
            Assert(o24.ErrorMessage == null && o24.HasSetLanguage && o24.SetLanguageValue == AppLanguage.PtBr,
                "CliOptions: --set-lang=pt-BR");

            CliOptions o25 = CliOptions.Parse(new string[] { "--set-lang", "auto" });
            Assert(o25.ErrorMessage == null && o25.HasSetLanguage && !o25.SetLanguageValue.HasValue,
                "CliOptions: --set-lang auto");

            CliOptions o26 = CliOptions.Parse(new string[] { "--set-lang" });
            Assert(o26.ErrorMessage != null, "CliOptions: --set-lang sem valor");

            CliOptions o27 = CliOptions.Parse(new string[] { "--set-lang", "fr-FR" });
            Assert(o27.ErrorMessage != null, "CliOptions: --set-lang fr-FR inválido");

            CliOptions o28 = CliOptions.Parse(new string[] { "--set-lang", "en-US", "--forte" });
            Assert(o28.ErrorMessage != null, "CliOptions: --set-lang combinado com --forte falha");

            CliOptions o29 = CliOptions.Parse(new string[] { "--set-lang", "en-US", "--strong" });
            Assert(o29.ErrorMessage != null, "CliOptions: --set-lang combinado com --strong falha");

            CliOptions o30 = CliOptions.Parse(new string[] { "--set-lang", "en-US", "-t", "10" });
            Assert(o30.ErrorMessage != null, "CliOptions: --set-lang combinado com -t falha");

            CliOptions o31 = CliOptions.Parse(new string[] { "--set-lang", "en-US", "--lang", "pt-BR" });
            Assert(o31.ErrorMessage != null, "CliOptions: --set-lang combinado com --lang falha");

            CliOptions o32 = CliOptions.Parse(new string[] { "--invalido", "--lang", "en-US" }, AppLanguage.PtBr);
            Assert(o32.ErrorMessage != null && o32.ErrorMessage.Contains("Unknown option") && o32.EffectiveLanguage == AppLanguage.EnUs,
                "CliOptions: erro localizado com --lang en-US posterior");

            CliOptions o33 = CliOptions.Parse(new string[] { "--invalido", "--lang", "pt-BR" }, AppLanguage.EnUs);
            Assert(o33.ErrorMessage != null && o33.ErrorMessage.Contains("Opção desconhecida") && o33.EffectiveLanguage == AppLanguage.PtBr,
                "CliOptions: erro localizado com --lang pt-BR posterior");

            CliOptions o34 = CliOptions.Parse(new string[] { "-t", "--lang", "en-US" }, AppLanguage.PtBr);
            Assert(o34.ErrorMessage != null && o34.EffectiveLanguage == AppLanguage.PtBr && o34.ErrorMessage.Contains("Valor inválido"),
                "CliOptions: -t --lang não confunde valor de -t com flag --lang");

            CliOptions p1 = CliOptions.Parse(new string[] { "--display" });
            Assert(p1.ErrorMessage == null && p1.Display && !p1.Strong && p1.Mode == AwakeMode.Display,
                "CliOptions P1: --display");

            CliOptions p2 = CliOptions.Parse(new string[] { "--display", "--strong" });
            Assert(p2.ErrorMessage == null && p2.Display && p2.Strong && p2.Mode == AwakeMode.Strong,
                "CliOptions P2: --display --strong -> Strong");

            CliOptions p3 = CliOptions.Parse(new string[] { "--forte", "--display" });
            Assert(p3.ErrorMessage == null && p3.Display && p3.Strong && p3.Mode == AwakeMode.Strong,
                "CliOptions P3: --forte --display -> Strong");

            CliOptions p4 = CliOptions.Parse(new string[] { "--set-lang", "en-US", "--display" });
            Assert(p4.ErrorMessage != null, "CliOptions P4: --set-lang combinado com --display falha");

            CliOptions displayPt = CliOptions.Parse(new string[] { "--display", "--lang", "pt-BR" });
            Assert(displayPt.ErrorMessage == null && displayPt.Mode == AwakeMode.Display
                && displayPt.EffectiveLanguage == AppLanguage.PtBr,
                "CliOptions: --display --lang pt-BR");

            Assert(o1.Mode == AwakeMode.Default && o2.Mode == AwakeMode.Strong,
                "CliOptions: Mode padrão e forte");
        }

        private static void RunBatteryGuardTests()
        {
            Assert(!CliOptions.Parse(new string[0]).HasBatteryGuard, "Battery: desativada por padrão");
            CliOptions ac = CliOptions.Parse(new string[] { "--ac-only", "--display", "--until", "18:30" });
            Assert(ac.ErrorMessage == null && ac.AcOnly && ac.HasBatteryGuard && ac.Display && ac.Until.HasValue,
                "Battery: --ac-only com --display e --until");
            CliOptions min = CliOptions.Parse(new string[] { "--min-battery", "1", "--strong", "-t", "10" });
            Assert(min.ErrorMessage == null && min.MinBattery == 1 && min.HasBatteryGuard && min.Strong,
                "Battery: --min-battery 1 com --strong e -t");
            Assert(CliOptions.Parse(new string[] { "--min-battery=99" }).MinBattery == 99, "Battery: limite superior");
            Assert(CliOptions.Parse(new string[] { "--min-battery" }).ErrorMessage != null, "Battery: sem valor");
            foreach (string value in new string[] { "", "0", "100", "-1", "2.5", "20%", "abc", "9999999999" })
            {
                Assert(CliOptions.Parse(new string[] { "--min-battery=" + value }).ErrorMessage != null,
                    "Battery: rejeita --min-battery=" + value);
            }
            Assert(CliOptions.Parse(new string[] { "--set-lang", "auto", "--ac-only" }).ErrorMessage != null
                && CliOptions.Parse(new string[] { "--min-battery", "10", "--set-lang", "auto" }).ErrorMessage != null,
                "Battery: incompatível com --set-lang");

            NativePower.SYSTEM_POWER_STATUS status = new NativePower.SYSTEM_POWER_STATUS();
            Assert(System.Runtime.InteropServices.Marshal.SizeOf(status) == 12, "Battery: sizeof(SYSTEM_POWER_STATUS)");
            status.BatteryLifePercent = 20;
            Assert(!status.ShouldStop(false, null), "Battery: sem limite");
            Assert(status.ShouldStop(true, null) && status.ShouldStop(true, 10), "Battery: --ac-only tem prioridade");
            Assert(!status.ShouldStop(false, 19) && status.ShouldStop(false, 20) && status.ShouldStop(false, 21),
                "Battery: para no limite ou abaixo dele");
            status.ACLineStatus = 1;
            Assert(!status.ShouldStop(true, 30), "Battery: conectado à tomada");
            status.ACLineStatus = 255;
            Assert(!status.ShouldStop(true, 30), "Battery: alimentação desconhecida");
            status.ACLineStatus = 0;
            status.BatteryFlag = 128;
            Assert(!status.ShouldStop(true, 30), "Battery: sem bateria");
            status.BatteryFlag = 255;
            Assert(!status.ShouldStop(true, 30), "Battery: estado desconhecido");
            status.BatteryFlag = 0;
            status.BatteryLifePercent = 255;
            Assert(!status.ShouldStop(true, 30), "Battery: carga desconhecida");
        }

        private static void RunDurationTests()
        {
            AssertDuration("30s", 30.0);
            AssertDuration("30m", 1800.0);
            AssertDuration("2h", 7200.0);
            AssertDuration("1h30m", 5400.0);
            AssertDuration("1h30m15s", 5415.0);
            AssertDuration("1h15s", 3615.0);
            AssertDuration("90m", 5400.0);
            AssertDuration("1H30M", 5400.0);
            AssertDuration("3600", 3600.0);
            AssertDuration("720h", CliOptions.MaxTimeoutSeconds);
            AssertDuration("2592000", 2592000.0);

            CliOptions eq = CliOptions.Parse(new string[] { "--time=1h30m" });
            Assert(eq.ErrorMessage == null && eq.TimeoutSeconds == 5400.0, "Duration: --time=1h30m");

            string[] invalid = new string[]
            {
                "", "h", "m", "30x", "30m1h", "1h1h", "1.5h", "-30m", "1h 30m", "30m ", "30m\n", "0m", "0h0s",
                "720h1s", "721h", "2592001", "2592000.5", "1e300", "Infinity", "NaN", new string('9', 400) + "h"
            };
            for (int i = 0; i < invalid.Length; i++)
            {
                CliOptions bad = CliOptions.Parse(new string[] { "-t", invalid[i] });
                Assert(bad.ErrorMessage != null && !bad.TimeoutSeconds.HasValue,
                    string.Format("Duration: rejeita caso inválido #{0}", i));
            }
        }

        private static void AssertDuration(string raw, double expected)
        {
            CliOptions o = CliOptions.Parse(new string[] { "-t", raw });
            Assert(o.ErrorMessage == null && o.TimeoutSeconds == expected,
                string.Format("Duration: -t {0}", raw));
        }

        private static void RunUntilTests()
        {
            CliOptions u1 = CliOptions.Parse(new string[] { "--until", "18:30" });
            Assert(u1.ErrorMessage == null && u1.Until == new TimeSpan(18, 30, 0), "Until: --until 18:30");

            CliOptions u2 = CliOptions.Parse(new string[] { "--until=8:05", "--strong" });
            Assert(u2.ErrorMessage == null && u2.Strong && u2.Until == new TimeSpan(8, 5, 0), "Until: --until=8:05");

            string[] invalid = new string[] { "", "24:00", "12:60", "12", "12:5", "1230", "-1:00", "12:00:00", "12:00\n", "6pm" };
            for (int i = 0; i < invalid.Length; i++)
            {
                CliOptions bad = CliOptions.Parse(new string[] { "--until", invalid[i] });
                Assert(bad.ErrorMessage != null && !bad.Until.HasValue,
                    string.Format("Until: rejeita caso inválido #{0}", i));
            }

            Assert(CliOptions.Parse(new string[] { "--until" }).ErrorMessage != null, "Until: --until sem valor");

            CliOptions both = CliOptions.Parse(new string[] { "-t", "10", "--until", "18:00" });
            Assert(both.ErrorMessage != null && both.ErrorMessage.Contains("cannot be combined"),
                "Until: -t com --until falha");
            CliOptions bothPt = CliOptions.Parse(new string[] { "--until=18:00", "--tempo=10" }, AppLanguage.PtBr);
            Assert(bothPt.ErrorMessage != null && bothPt.ErrorMessage.Contains("não podem ser combinadas"),
                "Until: --until com --tempo falha em pt-BR");
            Assert(CliOptions.Parse(new string[] { "--set-lang", "en-US", "--until", "18:00" }).ErrorMessage != null,
                "Until: --set-lang combinado com --until falha");

            TimeZoneInfo utc = TimeZoneInfo.Utc;
            DateTime noon = Utc(2026, 6, 10, 12, 0);

            Assert(UntilResolver.ResolveTargetUtc(noon, 18, 0, utc) == Utc(2026, 6, 10, 18, 0),
                "Until: horário futuro é hoje");
            Assert(UntilResolver.ResolveTargetUtc(noon, 8, 0, utc) == Utc(2026, 6, 11, 8, 0),
                "Until: horário passado é amanhã");
            Assert(UntilResolver.ResolveTargetUtc(noon, 12, 0, utc) == Utc(2026, 6, 11, 12, 0),
                "Until: horário igual ao atual é amanhã");

            // Test zone: UTC-3, +1h DST from March 8 02:00 to November 1 02:00.
            TimeZoneInfo.AdjustmentRule rule = TimeZoneInfo.AdjustmentRule.CreateAdjustmentRule(
                new DateTime(2000, 1, 1),
                new DateTime(2099, 12, 31),
                TimeSpan.FromHours(1),
                TimeZoneInfo.TransitionTime.CreateFixedDateRule(new DateTime(1, 1, 1, 2, 0, 0), 3, 8),
                TimeZoneInfo.TransitionTime.CreateFixedDateRule(new DateTime(1, 1, 1, 2, 0, 0), 11, 1));
            TimeZoneInfo dst = TimeZoneInfo.CreateCustomTimeZone(
                "Test", TimeSpan.FromHours(-3), "Test", "Test", "Test DST",
                new TimeZoneInfo.AdjustmentRule[] { rule });

            // 01:00 local, before the 02:00 -> 03:00 jump.
            Assert(UntilResolver.ResolveTargetUtc(Utc(2026, 3, 8, 4, 0), 2, 30, dst) == Utc(2026, 3, 8, 5, 0),
                "Until: horário inexistente (DST) avança para o primeiro válido");

            // 01:45 local, first pass (UTC-2): 01:30 happens again at UTC-3.
            Assert(UntilResolver.ResolveTargetUtc(Utc(2026, 11, 1, 3, 45), 1, 30, dst) == Utc(2026, 11, 1, 4, 30),
                "Until: horário repetido (DST) usa a próxima ocorrência");

            // 00:00 local: the first 01:30 wins.
            Assert(UntilResolver.ResolveTargetUtc(Utc(2026, 11, 1, 2, 0), 1, 30, dst) == Utc(2026, 11, 1, 3, 30),
                "Until: horário repetido (DST) usa a primeira ocorrência futura");

            // Next day across the jump is 23 real hours later.
            Assert(UntilResolver.ResolveTargetUtc(Utc(2026, 3, 7, 15, 0), 12, 0, dst) == Utc(2026, 3, 8, 14, 0),
                "Until: amanhã atravessando DST");
        }

        private static DateTime Utc(int year, int month, int day, int hour, int minute)
        {
            return new DateTime(year, month, day, hour, minute, 0, DateTimeKind.Utc);
        }

        private static void RunNativePowerTests()
        {
            int expectedSize = IntPtr.Size == 8 ? 40 : 28;
            int actualSize = NativePower.GetNativeInputStructSize();
            Assert(actualSize == expectedSize,
                string.Format("NativePower: sizeof(INPUT) esperado {0}, obtido {1}", expectedSize, actualSize));

            using (NativePower.AwakeSession normalSession = new NativePower.AwakeSession(AwakeMode.Default))
            {
                Assert(normalSession.ExecutionStateActive, "AwakeSession(Default): ExecutionStateActive");
                Assert(normalSession.SystemRequestActive, "AwakeSession(Default): SystemRequestActive");
                Assert(!normalSession.DisplayRequestActive, "AwakeSession(Default): DisplayRequestActive == false");
            }

            using (NativePower.AwakeSession displaySession = new NativePower.AwakeSession(AwakeMode.Display))
            {
                Assert(displaySession.ExecutionStateActive, "AwakeSession(Display): ExecutionStateActive");
                Assert(displaySession.SystemRequestActive, "AwakeSession(Display): SystemRequestActive");
                Assert(displaySession.DisplayRequestActive, "AwakeSession(Display): DisplayRequestActive");
            }

            using (NativePower.AwakeSession strongSession = new NativePower.AwakeSession(AwakeMode.Strong))
            {
                Assert(strongSession.ExecutionStateActive, "AwakeSession(Strong): ExecutionStateActive");
                Assert(strongSession.SystemRequestActive, "AwakeSession(Strong): SystemRequestActive");
                Assert(strongSession.DisplayRequestActive, "AwakeSession(Strong): DisplayRequestActive");
                strongSession.RefreshExecutionState(true);
            }

            int win32Error;
            bool pulseOk = NativePower.SendUserActivityPulse(out win32Error);
            if (!pulseOk && (win32Error == 5 || (win32Error == 0 && IsCiEnvironment())))
            {
                Console.WriteLine(string.Format(
                    "  [INFO] SendUserActivityPulse indisponível em sessão restrita/CI (Win32 {0}); layout da struct OK.",
                    win32Error));
                _passed++;
            }
            else
            {
                Assert(pulseOk, string.Format("NativePower: SendUserActivityPulse (Win32 error: {0})", win32Error));
            }
        }

        private static bool IsCiEnvironment()
        {
            return !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("CI"))
                || !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("GITHUB_ACTIONS"));
        }

        private static void RunEndToEndTests(string exePath)
        {
            Assert(File.Exists(exePath), string.Format("E2E: executável existe em {0}", exePath));
            if (!File.Exists(exePath))
            {
                return;
            }

            string tempAppData = Path.Combine(Path.GetTempPath(), "quero-cafe-e2e-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempAppData);

            try
            {
                ProcessResult helpEn = RunExe(exePath, "--lang en-US --help", tempAppData, null);
                Assert(helpEn.ExitCode == 0
                    && helpEn.StdOut.Contains("Usage:")
                    && helpEn.StdOut.Contains("--strong")
                    && helpEn.StdOut.Contains("--forte")
                    && helpEn.StdOut.Contains("--display")
                    && helpEn.StdOut.Contains("--ac-only") && helpEn.StdOut.Contains("--min-battery")
                    && helpEn.StdOut.Contains("idle lock and Away status may still apply")
                    && helpEn.StdOut.Contains("--set-lang")
                    && helpEn.StdOut.Contains("see Supported")
                    && helpEn.StdOut.Contains("Supported Languages:")
                    && helpEn.StdOut.Contains("English (United States)")
                    && helpEn.StdOut.Contains("Portuguese (Brazil)")
                    && !helpEn.StdOut.Contains("#=+=+*#@@@@@@@##*+"),
                    "E2E: --lang en-US --help");

                ProcessResult helpPt = RunExe(exePath, "--lang pt-BR --help", tempAppData, null);
                Assert(helpPt.ExitCode == 0
                    && helpPt.StdOut.Contains("Uso:")
                    && helpPt.StdOut.Contains("--forte")
                    && helpPt.StdOut.Contains("--strong")
                    && helpPt.StdOut.Contains("--display")
                    && helpPt.StdOut.Contains("--ac-only") && helpPt.StdOut.Contains("--min-battery")
                    && helpPt.StdOut.Contains("ainda podem ocorrer")
                    && helpPt.StdOut.Contains("--set-lang")
                    && helpPt.StdOut.Contains("veja Idiomas")
                    && helpPt.StdOut.Contains("Idiomas suportados:")
                    && helpPt.StdOut.Contains("(Brasil)")
                    && helpPt.StdOut.Contains("(Estados Unidos)")
                    && !helpPt.StdOut.Contains("#=+=+*#@@@@@@@##*+"),
                    "E2E: --lang pt-BR --help");

                ProcessResult envEn = RunExe(exePath, "--help", tempAppData, "en-US");
                Assert(envEn.ExitCode == 0 && envEn.StdOut.Contains("Usage:"),
                    "E2E: QUERO_CAFE_LANG=en-US --help");

                ProcessResult envPt = RunExe(exePath, "--help", tempAppData, "pt-BR");
                Assert(envPt.ExitCode == 0 && envPt.StdOut.Contains("Uso:"),
                    "E2E: QUERO_CAFE_LANG=pt-BR --help");

                ProcessResult envInvalid = RunExe(exePath, "--help", tempAppData, "fr-FR");
                Assert(envInvalid.ExitCode == 0 && (envInvalid.StdOut.Contains("Usage:") || envInvalid.StdOut.Contains("Uso:")),
                    "E2E: QUERO_CAFE_LANG inválido faz fallback seguro");

                ProcessResult verRes = RunExe(exePath, "--version", tempAppData, null);
                Assert(verRes.ExitCode == 0
                    && verRes.StdOut.Contains("quero-cafe 1.0.1")
                    && !verRes.StdOut.Contains("#=+=+*#@@@@@@@##*+"),
                    "E2E: --version");

                FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(exePath);
                Assert(versionInfo.ProductName == "quero-cafe",
                    string.Format("E2E: PE ProductName esperado 'quero-cafe', obtido '{0}'", versionInfo.ProductName));
                Assert(versionInfo.CompanyName == "Ricardo Serradas",
                    string.Format("E2E: PE CompanyName esperado 'Ricardo Serradas', obtido '{0}'", versionInfo.CompanyName));
                Assert(versionInfo.ProductVersion == "1.0.1",
                    string.Format("E2E: PE ProductVersion esperado '1.0.1', obtido '{0}'", versionInfo.ProductVersion));
                Assert(versionInfo.FileVersion == "1.0.1.0",
                    string.Format("E2E: PE FileVersion esperado '1.0.1.0', obtido '{0}'", versionInfo.FileVersion));
                Assert(verRes.StdOut.Trim() == string.Format("quero-cafe {0}", versionInfo.ProductVersion),
                    "E2E: --version corresponde ao PE ProductVersion");

                ProcessResult invalidRes = RunExe(exePath, "--invalido", tempAppData, null);
                Assert(invalidRes.ExitCode == 2 && !string.IsNullOrWhiteSpace(invalidRes.StdErr),
                    "E2E: --invalido");

                ProcessResult setInvalidLang = RunExe(exePath, "--set-lang fr-FR", tempAppData, null);
                Assert(setInvalidLang.ExitCode == 2 && !string.IsNullOrWhiteSpace(setInvalidLang.StdErr),
                    "E2E: --set-lang fr-FR retorna exit 2");

                ProcessResult setCombined = RunExe(exePath, "--set-lang en-US --strong", tempAppData, null);
                Assert(setCombined.ExitCode == 2 && !string.IsNullOrWhiteSpace(setCombined.StdErr),
                    "E2E: --set-lang combinado com --strong retorna exit 2");

                ProcessResult setDisplay = RunExe(exePath, "--set-lang en-US --display", tempAppData, null);
                Assert(setDisplay.ExitCode == 2 && !string.IsNullOrWhiteSpace(setDisplay.StdErr),
                    "E2E: --set-lang combinado com --display retorna exit 2");

                ProcessResult invalidBattery = RunExe(exePath, "--min-battery 100 --lang pt-BR", tempAppData, null);
                Assert(invalidBattery.ExitCode == 2 && invalidBattery.StdErr.Contains("inteiro de 1 a 99"),
                    "E2E: --min-battery inválido com --lang posterior");

                ProcessResult guarded = RunExe(exePath, "--lang en-US --ac-only -t 0.2", tempAppData, null);
                Assert(guarded.ExitCode == 0 && (guarded.StdOut.Contains("Running on battery.")
                    || guarded.StdOut.Contains("Time completed.")), "E2E: --ac-only respeita a alimentação do host");

                ProcessResult displayEn = RunExe(exePath, "--lang en-US --display -t 0.3", tempAppData, null);
                Assert(displayEn.ExitCode == 0
                    && displayEn.StdOut.Contains("Display mode active (--display)")
                    && !displayEn.StdOut.Contains("activity")
                    && displayEn.StdOut.Contains("Time completed. quero-cafe stopped."),
                    string.Format("E2E: --display -t 0.3 em en-US (exit={0})", displayEn.ExitCode));

                ProcessResult displayPtRes = RunExe(exePath, "--lang pt-BR --display -t 0.3", tempAppData, null);
                Assert(displayPtRes.ExitCode == 0
                    && displayPtRes.StdOut.Contains("Modo tela ativo (--display)")
                    && !displayPtRes.StdOut.Contains("atividade")
                    && displayPtRes.StdOut.Contains("quero-cafe encerrado."),
                    string.Format("E2E: --display -t 0.3 em pt-BR (exit={0})", displayPtRes.ExitCode));

                string isolatedConfigPath = Path.Combine(Path.Combine(tempAppData, "quero-cafe"), "config.ini");

                ProcessResult setPt = RunExe(exePath, "--set-lang pt-BR", tempAppData, null);
                Assert(setPt.ExitCode == 0
                    && setPt.StdOut.Contains("Idioma configurado para: pt-BR.")
                    && !setPt.StdOut.Contains("#=+=+*#@@@@@@@##*+")
                    && File.Exists(isolatedConfigPath),
                    "E2E: --set-lang pt-BR grava config.ini isolado");

                ProcessResult timedPt = RunExe(exePath, "-t 0.2", tempAppData, null);
                Assert(timedPt.ExitCode == 0
                    && timedPt.ElapsedMs >= 150
                    && timedPt.ElapsedMs < 5000
                    && timedPt.StdOut.Contains("#=+=+*#@@@@@@@##*+")
                    && timedPt.StdOut.Contains("Q U E R O   C A F")
                    && timedPt.StdOut.Contains("quero-cafe encerrado."),
                    string.Format("E2E: -t 0.2 em pt-BR persistido (exit={0}, elapsed={1}ms)", timedPt.ExitCode, timedPt.ElapsedMs));

                ProcessResult overrideCli = RunExe(exePath, "--lang en-US --help", tempAppData, null);
                Assert(overrideCli.ExitCode == 0 && overrideCli.StdOut.Contains("Usage:"),
                    "E2E: --lang en-US sobrescreve config.ini pt-BR");

                ProcessResult overrideEnv = RunExe(exePath, "--help", tempAppData, "en-US");
                Assert(overrideEnv.ExitCode == 0 && overrideEnv.StdOut.Contains("Usage:"),
                    "E2E: QUERO_CAFE_LANG=en-US sobrescreve config.ini pt-BR");

                ProcessResult setEn = RunExe(exePath, "--set-lang en-US", tempAppData, null);
                Assert(setEn.ExitCode == 0 && setEn.StdOut.Contains("Language set to: en-US."),
                    "E2E: --set-lang en-US atualiza config.ini");

                ProcessResult timedStrongEn = RunExe(exePath, "--strong --time 0.2", tempAppData, null);
                Assert(timedStrongEn.ExitCode == 0
                    && timedStrongEn.ElapsedMs >= 150
                    && timedStrongEn.ElapsedMs < 5000
                    && timedStrongEn.StdOut.Contains("#=+=+*#@@@@@@@##*+")
                    && timedStrongEn.StdOut.Contains("Q U E R O   C A F")
                    && timedStrongEn.StdOut.Contains("Strong mode active (--strong)")
                    && timedStrongEn.StdOut.Contains("Time completed. quero-cafe stopped."),
                    string.Format("E2E: --strong --time 0.2 em en-US persistido (exit={0}, elapsed={1}ms)", timedStrongEn.ExitCode, timedStrongEn.ElapsedMs));

                ProcessResult resetAuto = RunExe(exePath, "--set-lang auto", tempAppData, null);
                string expectedAutoToken = Localization.DetectOsLanguage() == AppLanguage.PtBr ? "(atual: pt-BR)." : "(current: en-US).";
                Assert(resetAuto.ExitCode == 0
                    && !File.Exists(isolatedConfigPath)
                    && resetAuto.StdOut.Contains(expectedAutoToken),
                    "E2E: --set-lang auto remove config.ini e usa idioma do SO");

                ProcessResult timedDefault = RunExe(exePath, "-t 0.3", tempAppData, null);
                Assert(timedDefault.ExitCode == 0 && timedDefault.ElapsedMs >= 200 && timedDefault.ElapsedMs < 5000,
                    string.Format("E2E: -t 0.3 (exit={0}, elapsed={1}ms)", timedDefault.ExitCode, timedDefault.ElapsedMs));

                ProcessResult unitRes = RunExe(exePath, "--lang en-US -t 1s", tempAppData, null);
                Assert(unitRes.ExitCode == 0
                    && unitRes.ElapsedMs >= 900
                    && unitRes.ElapsedMs < 6000
                    && unitRes.StdOut.Contains("Configured duration: 1s.")
                    && unitRes.StdOut.Contains("Ends at: "),
                    string.Format("E2E: -t 1s mostra término (exit={0}, elapsed={1}ms)", unitRes.ExitCode, unitRes.ElapsedMs));

                ProcessResult bothRes = RunExe(exePath, "-t 10 --until 18:00", tempAppData, null);
                Assert(bothRes.ExitCode == 2 && !string.IsNullOrWhiteSpace(bothRes.StdErr),
                    "E2E: -t com --until retorna exit 2");

                ProcessResult badUntil = RunExe(exePath, "--until 25:00", tempAppData, null);
                Assert(badUntil.ExitCode == 2 && !string.IsNullOrWhiteSpace(badUntil.StdErr),
                    "E2E: --until 25:00 retorna exit 2");

                // A minute that has just passed resolves to tomorrow; read the banner, then kill.
                string passed = DateTime.Now.AddMinutes(-1).ToString("HH:mm", CultureInfo.InvariantCulture);
                string untilOutput = ReadStartup(exePath, "--lang en-US --until " + passed, tempAppData, "Press Ctrl+C to stop.");
                Assert(untilOutput.Contains(passed + " has already passed today; using tomorrow.")
                    && Regex.IsMatch(untilOutput, @"Ends at: \d{4}-\d{2}-\d{2} \d{2}:\d{2} [+-]\d{2}:\d{2}\."),
                    "E2E: --until no passado avisa que é amanhã");

                ProcessResult timedStrong = RunExe(exePath, "--forte -t 0.3", tempAppData, null);
                Assert(timedStrong.ExitCode == 0 && timedStrong.ElapsedMs >= 200 && timedStrong.ElapsedMs < 5000,
                    string.Format("E2E: --forte -t 0.3 (exit={0}, elapsed={1}ms)", timedStrong.ExitCode, timedStrong.ElapsedMs));
            }
            finally
            {
                if (Directory.Exists(tempAppData))
                {
                    Directory.Delete(tempAppData, true);
                }
            }
        }

        private static ProcessResult RunExe(string exePath, string arguments, string appDataOverride, string envLangOverride)
        {
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = exePath;
            psi.Arguments = arguments;
            psi.UseShellExecute = false;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            psi.CreateNoWindow = true;

            if (!string.IsNullOrEmpty(appDataOverride))
            {
                psi.EnvironmentVariables["APPDATA"] = appDataOverride;
            }

            if (envLangOverride != null)
            {
                psi.EnvironmentVariables[Localization.EnvVarName] = envLangOverride;
            }
            else
            {
                psi.EnvironmentVariables.Remove(Localization.EnvVarName);
            }

            Stopwatch sw = Stopwatch.StartNew();
            using (Process proc = Process.Start(psi))
            {
                string stdout = proc.StandardOutput.ReadToEnd();
                string stderr = proc.StandardError.ReadToEnd();
                proc.WaitForExit();
                sw.Stop();

                return new ProcessResult(proc.ExitCode, stdout, stderr, sw.ElapsedMilliseconds);
            }
        }

        private static string ReadStartup(string exePath, string arguments, string appDataOverride, string lastLine)
        {
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = exePath;
            psi.Arguments = arguments;
            psi.UseShellExecute = false;
            psi.RedirectStandardOutput = true;
            psi.CreateNoWindow = true;
            psi.EnvironmentVariables["APPDATA"] = appDataOverride;
            psi.EnvironmentVariables.Remove(Localization.EnvVarName);

            StringBuilder output = new StringBuilder();
            using (Process proc = Process.Start(psi))
            {
                string line;
                while ((line = proc.StandardOutput.ReadLine()) != null)
                {
                    output.AppendLine(line);
                    if (line == lastLine)
                    {
                        break;
                    }
                }

                if (!proc.HasExited)
                {
                    proc.Kill();
                    proc.WaitForExit();
                }
            }

            return output.ToString();
        }

        private static void Assert(bool condition, string name)
        {
            if (condition)
            {
                _passed++;
                Console.WriteLine(string.Format("  [OK] {0}", name));
            }
            else
            {
                _failed++;
                Console.Error.WriteLine(string.Format("  [FALHOU] {0}", name));
            }
        }

        private sealed class ProcessResult
        {
            public int ExitCode { get; private set; }
            public string StdOut { get; private set; }
            public string StdErr { get; private set; }
            public long ElapsedMs { get; private set; }

            public ProcessResult(int exitCode, string stdOut, string stdErr, long elapsedMs)
            {
                ExitCode = exitCode;
                StdOut = stdOut ?? string.Empty;
                StdErr = stdErr ?? string.Empty;
                ElapsedMs = elapsedMs;
            }
        }
    }
}
