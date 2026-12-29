using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace QueroCafe
{
    public sealed class CliOptions
    {
        // 30 days. Keeps the millisecond arithmetic far away from overflow.
        public const double MaxTimeoutSeconds = 2592000.0;

        private static readonly Regex UnitDurationPattern = new Regex(
            @"^(?:([0-9]+)h)?(?:([0-9]+)m)?(?:([0-9]+)s)?\z",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private static readonly Regex TimeOfDayPattern = new Regex(
            @"^([01]?[0-9]|2[0-3]):([0-5][0-9])\z",
            RegexOptions.CultureInvariant);

        public bool Strong { get; private set; }
        public bool Display { get; private set; }
        public bool AcOnly { get; private set; }
        public int? MinBattery { get; private set; }
        public bool HasBatteryGuard
        {
            get { return AcOnly || MinBattery.HasValue; }
        }

        // --strong is a superset of --display, so it wins in any order.
        public AwakeMode Mode
        {
            get { return Strong ? AwakeMode.Strong : Display ? AwakeMode.Display : AwakeMode.Default; }
        }

        public double? TimeoutSeconds { get; private set; }
        public TimeSpan? Until { get; private set; }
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
                else if (arg == "--display")
                {
                    options.Display = true;
                }
                else if (arg == "--ac-only")
                {
                    options.AcOnly = true;
                }
                else if (arg == "--min-battery" || arg.StartsWith("--min-battery=", StringComparison.Ordinal))
                {
                    string rawValue = arg == "--min-battery"
                        ? (i + 1 < args.Length ? args[++i] : null)
                        : arg.Substring("--min-battery=".Length);
                    int percent;
                    if (!int.TryParse(rawValue, NumberStyles.None, CultureInfo.InvariantCulture, out percent)
                        || percent < 1 || percent > 99)
                    {
                        options.ErrorMessage = Messages.InvalidMinBattery(effectiveLanguage);
                        return options;
                    }

                    options.MinBattery = percent;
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
                    if (!TryParseDuration(rawValue, out parsed))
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
                    if (!TryParseDuration(rawValue, out parsed))
                    {
                        options.ErrorMessage = Messages.InvalidTimeValue(flagName, rawValue, effectiveLanguage);
                        return options;
                    }

                    options.TimeoutSeconds = parsed;
                }
                else if (arg == "--until")
                {
                    if (i + 1 >= args.Length)
                    {
                        options.ErrorMessage = Messages.MissingUntilValue(arg, effectiveLanguage);
                        return options;
                    }

                    if (!TryParseUntilValue(arg, args[++i], effectiveLanguage, options))
                    {
                        return options;
                    }
                }
                else if (arg.StartsWith("--until=", StringComparison.Ordinal))
                {
                    string rawValue = arg.Substring("--until=".Length);
                    if (!TryParseUntilValue("--until", rawValue, effectiveLanguage, options))
                    {
                        return options;
                    }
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

            if (options.TimeoutSeconds.HasValue && options.Until.HasValue)
            {
                options.ErrorMessage = Messages.TimeUntilCombinedError(effectiveLanguage);
                return options;
            }

            if (options.HasSetLanguage
                && !options.ShowHelp
                && !options.ShowVersion
                && (options.Strong || options.Display || options.HasBatteryGuard
                    || options.TimeoutSeconds.HasValue || options.Until.HasValue || options.LanguageOverride.HasValue))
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

                if (arg == "-t" || arg == "--tempo" || arg == "--time" || arg == "--until"
                    || arg == "--min-battery" || arg == "--set-lang")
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

        private static bool TryParseUntilValue(
            string flagName,
            string rawValue,
            AppLanguage effectiveLanguage,
            CliOptions options)
        {
            Match match = TimeOfDayPattern.Match(rawValue);
            if (!match.Success)
            {
                options.ErrorMessage = Messages.InvalidUntilValue(flagName, rawValue, effectiveLanguage);
                return false;
            }

            int hours = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
            int minutes = int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
            options.Until = new TimeSpan(hours, minutes, 0);
            return true;
        }

        // Accepts bare seconds ("90", "0.5") or whole h/m/s units in that order ("1h30m").
        private static bool TryParseDuration(string rawValue, out double seconds)
        {
            seconds = 0;
            if (string.IsNullOrWhiteSpace(rawValue))
            {
                return false;
            }

            double parsed;
            if (!double.TryParse(rawValue, NumberStyles.Float, CultureInfo.InvariantCulture, out parsed)
                && !TryParseUnitDuration(rawValue, out parsed))
            {
                return false;
            }

            if (double.IsNaN(parsed) || parsed <= 0 || parsed > MaxTimeoutSeconds)
            {
                return false;
            }

            seconds = parsed;
            return true;
        }

        private static bool TryParseUnitDuration(string rawValue, out double seconds)
        {
            seconds = 0;
            Match match = UnitDurationPattern.Match(rawValue);
            if (!match.Success)
            {
                return false;
            }

            double[] unitSeconds = new double[] { 3600.0, 60.0, 1.0 };
            bool hasComponent = false;
            for (int i = 0; i < unitSeconds.Length; i++)
            {
                Group group = match.Groups[i + 1];
                if (!group.Success)
                {
                    continue;
                }

                double amount;
                if (!double.TryParse(group.Value, NumberStyles.None, CultureInfo.InvariantCulture, out amount))
                {
                    return false;
                }

                seconds += amount * unitSeconds[i];
                hasComponent = true;
            }

            return hasComponent;
        }
    }

    public static class UntilResolver
    {
        // Turns a wall-clock time into the first matching UTC instant after nowUtc.
        // A time skipped by a DST jump moves to the first valid minute after it;
        // a time repeated by a DST fall-back uses the first occurrence still ahead.
        public static DateTime ResolveTargetUtc(DateTime nowUtc, int hour, int minute, TimeZoneInfo zone)
        {
            DateTime today = TimeZoneInfo.ConvertTimeFromUtc(nowUtc, zone).Date;
            for (int dayOffset = 0; ; dayOffset++)
            {
                DateTime local = DateTime.SpecifyKind(
                    today.AddDays(dayOffset).AddHours(hour).AddMinutes(minute), DateTimeKind.Unspecified);
                while (zone.IsInvalidTime(local))
                {
                    local = local.AddMinutes(1);
                }

                TimeSpan[] offsets = zone.IsAmbiguousTime(local)
                    ? zone.GetAmbiguousTimeOffsets(local)
                    : new TimeSpan[] { zone.GetUtcOffset(local) };

                DateTime? best = null;
                for (int i = 0; i < offsets.Length; i++)
                {
                    DateTime candidate = DateTime.SpecifyKind(local - offsets[i], DateTimeKind.Utc);
                    if (candidate > nowUtc && (!best.HasValue || candidate < best.Value))
                    {
                        best = candidate;
                    }
                }

                if (best.HasValue)
                {
                    return best.Value;
                }
            }
        }
    }
}
