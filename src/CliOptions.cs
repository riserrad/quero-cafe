using System;
using System.Globalization;

namespace QueroCafe
{
    public sealed class CliOptions
    {
        public bool Strong { get; private set; }
        public double? TimeoutSeconds { get; private set; }
        public bool ShowHelp { get; private set; }
        public bool ShowVersion { get; private set; }
        public AppLanguage? LanguageOverride { get; private set; }
        public bool HasSetLanguage { get; private set; }
        public AppLanguage? SetLanguageValue { get; private set; }
        public AppLanguage EffectiveLanguage { get; private set; }
        public string ErrorMessage { get; private set; }

        public static CliOptions Parse(string[] args)
        {
            return Parse(args, AppLanguage.EnUs);
        }

        public static CliOptions Parse(string[] args, AppLanguage baseLanguage)
        {
            CliOptions options = new CliOptions();
            AppLanguage? preScannedLang = FindValidLanguageOverride(args);
            AppLanguage effectiveLanguage = preScannedLang.HasValue ? preScannedLang.Value : baseLanguage;
            options.EffectiveLanguage = effectiveLanguage;

            if (args == null)
            {
                return options;
            }

            for (int i = 0; i < args.Length; i++)
            {
                string arg = args[i];
                if (string.IsNullOrEmpty(arg))
                {
                    continue;
                }

                if (arg == "--forte" || arg == "--strong")
                {
                    options.Strong = true;
                }
                else if (arg == "-h" || arg == "--help")
                {
                    options.ShowHelp = true;
                }
                else if (arg == "-v" || arg == "--version")
                {
                    options.ShowVersion = true;
                }
                else if (arg == "-t" || arg == "--tempo" || arg == "--time")
                {
                    if (i + 1 >= args.Length)
                    {
                        options.ErrorMessage = Messages.MissingTimeValue(arg, effectiveLanguage);
                        return options;
                    }

                    string rawValue = args[++i];
                    double parsed;
                    if (!TryParsePositiveSeconds(rawValue, out parsed))
                    {
                        options.ErrorMessage = Messages.InvalidTimeValue(arg, rawValue, effectiveLanguage);
                        return options;
                    }

                    options.TimeoutSeconds = parsed;
                }
                else if (arg.StartsWith("-t=", StringComparison.Ordinal)
                    || arg.StartsWith("--tempo=", StringComparison.Ordinal)
                    || arg.StartsWith("--time=", StringComparison.Ordinal))
                {
                    int eqIndex = arg.IndexOf('=');
                    string flagName = arg.Substring(0, eqIndex);
                    string rawValue = arg.Substring(eqIndex + 1);
                    double parsed;
                    if (!TryParsePositiveSeconds(rawValue, out parsed))
                    {
                        options.ErrorMessage = Messages.InvalidTimeValue(flagName, rawValue, effectiveLanguage);
                        return options;
                    }

                    options.TimeoutSeconds = parsed;
                }
                else if (arg == "--lang")
                {
                    if (i + 1 >= args.Length)
                    {
                        options.ErrorMessage = Messages.MissingLangValue(arg, effectiveLanguage);
                        return options;
                    }

                    string rawValue = args[++i];
                    AppLanguage parsedLang;
                    if (!Localization.TryParseLanguage(rawValue, out parsedLang))
                    {
                        options.ErrorMessage = Messages.InvalidLangValue(arg, rawValue, effectiveLanguage);
                        return options;
                    }

                    options.LanguageOverride = parsedLang;
                }
                else if (arg.StartsWith("--lang=", StringComparison.Ordinal))
                {
                    int eqIndex = arg.IndexOf('=');
                    string flagName = arg.Substring(0, eqIndex);
                    string rawValue = arg.Substring(eqIndex + 1);
                    AppLanguage parsedLang;
                    if (!Localization.TryParseLanguage(rawValue, out parsedLang))
                    {
                        options.ErrorMessage = Messages.InvalidLangValue(flagName, rawValue, effectiveLanguage);
                        return options;
                    }

                    options.LanguageOverride = parsedLang;
                }
                else if (arg == "--set-lang")
                {
                    if (i + 1 >= args.Length)
                    {
                        options.ErrorMessage = Messages.MissingSetLangValue(arg, effectiveLanguage);
                        return options;
                    }

                    string rawValue = args[++i];
                    if (!TryParseSetLanguageValue(arg, rawValue, effectiveLanguage, options))
                    {
                        return options;
                    }
                }
                else if (arg.StartsWith("--set-lang=", StringComparison.Ordinal))
                {
                    int eqIndex = arg.IndexOf('=');
                    string flagName = arg.Substring(0, eqIndex);
                    string rawValue = arg.Substring(eqIndex + 1);
                    if (!TryParseSetLanguageValue(flagName, rawValue, effectiveLanguage, options))
                    {
                        return options;
                    }
                }
                else
                {
                    options.ErrorMessage = Messages.UnknownOption(arg, effectiveLanguage);
                    return options;
                }
            }

            if (options.HasSetLanguage
                && !options.ShowHelp
                && !options.ShowVersion
                && (options.Strong || options.TimeoutSeconds.HasValue || options.LanguageOverride.HasValue))
            {
                options.ErrorMessage = Messages.SetLangCombinedError(effectiveLanguage);
                return options;
            }

            return options;
        }

        private static bool TryParseSetLanguageValue(
            string flagName,
            string rawValue,
            AppLanguage effectiveLanguage,
            CliOptions options)
        {
            if (Localization.IsAutoKeyword(rawValue))
            {
                options.HasSetLanguage = true;
                options.SetLanguageValue = null;
                return true;
            }

            AppLanguage parsedLang;
            if (Localization.TryParseLanguage(rawValue, out parsedLang))
            {
                options.HasSetLanguage = true;
                options.SetLanguageValue = parsedLang;
                return true;
            }

            options.ErrorMessage = Messages.InvalidSetLangValue(flagName, rawValue, effectiveLanguage);
            return false;
        }

        private static AppLanguage? FindValidLanguageOverride(string[] args)
        {
            if (args == null)
            {
                return null;
            }

            AppLanguage? found = null;
            for (int i = 0; i < args.Length; i++)
            {
                string arg = args[i];
                if (string.IsNullOrEmpty(arg))
                {
                    continue;
                }

                if (arg == "-t" || arg == "--tempo" || arg == "--time" || arg == "--set-lang")
                {
                    i++;
                    continue;
                }

                if (arg == "--lang")
                {
                    if (i + 1 < args.Length)
                    {
                        AppLanguage parsed;
                        if (Localization.TryParseLanguage(args[++i], out parsed))
                        {
                            found = parsed;
                        }
                    }
                }
                else if (arg.StartsWith("--lang=", StringComparison.Ordinal))
                {
                    string rawValue = arg.Substring("--lang=".Length);
                    AppLanguage parsed;
                    if (Localization.TryParseLanguage(rawValue, out parsed))
                    {
                        found = parsed;
                    }
                }
            }

            return found;
        }

        private static bool TryParsePositiveSeconds(string rawValue, out double seconds)
        {
            seconds = 0;
            if (string.IsNullOrWhiteSpace(rawValue))
            {
                return false;
            }

            double parsed;
            if (!double.TryParse(rawValue, NumberStyles.Float, CultureInfo.InvariantCulture, out parsed))
            {
                return false;
            }

            if (double.IsNaN(parsed) || double.IsInfinity(parsed) || parsed <= 0)
            {
                return false;
            }

            seconds = parsed;
            return true;
        }
    }
}
