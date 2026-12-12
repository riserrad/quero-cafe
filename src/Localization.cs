using System;
using System.Globalization;

namespace QueroCafe
{
    public enum AppLanguage
    {
        EnUs,
        PtBr
    }

    public static class Localization
    {
        public const string EnvVarName = "QUERO_CAFE_LANG";

        public static string ToCode(AppLanguage language)
        {
            return language == AppLanguage.PtBr ? "pt-BR" : "en-US";
        }

        public static bool TryParseLanguage(string raw, out AppLanguage language)
        {
            language = AppLanguage.EnUs;
            if (string.IsNullOrWhiteSpace(raw))
            {
                return false;
            }

            string trimmed = raw.Trim();
            if (string.Equals(trimmed, "pt-BR", StringComparison.OrdinalIgnoreCase))
            {
                language = AppLanguage.PtBr;
                return true;
            }

            if (string.Equals(trimmed, "en-US", StringComparison.OrdinalIgnoreCase))
            {
                language = AppLanguage.EnUs;
                return true;
            }

            return false;
        }

        public static bool IsAutoKeyword(string raw)
        {
            return !string.IsNullOrWhiteSpace(raw)
                && string.Equals(raw.Trim(), "auto", StringComparison.OrdinalIgnoreCase);
        }

        public static AppLanguage DetectOsLanguage()
        {
            return DetectOsLanguage(CultureInfo.CurrentUICulture);
        }

        public static AppLanguage DetectOsLanguage(CultureInfo uiCulture)
        {
            return DetectOsLanguage(uiCulture != null ? uiCulture.Name : null);
        }

        public static AppLanguage DetectOsLanguage(string uiCultureName)
        {
            if (!string.IsNullOrWhiteSpace(uiCultureName)
                && string.Equals(uiCultureName.Trim(), "pt-BR", StringComparison.OrdinalIgnoreCase))
            {
                return AppLanguage.PtBr;
            }

            return AppLanguage.EnUs;
        }

        public static AppLanguage ResolveLanguage(
            AppLanguage? cliOverride,
            string envValue,
            AppLanguage? savedConfig,
            CultureInfo osUiCulture)
        {
            if (cliOverride.HasValue)
            {
                return cliOverride.Value;
            }

            AppLanguage envLang;
            if (TryParseLanguage(envValue, out envLang))
            {
                return envLang;
            }

            if (savedConfig.HasValue)
            {
                return savedConfig.Value;
            }

            return DetectOsLanguage(osUiCulture);
        }

        public static AppLanguage ResolveBaseLanguage()
        {
            string envValue = Environment.GetEnvironmentVariable(EnvVarName);
            AppLanguage? savedConfig = UserConfig.TryLoadLanguage();
            return ResolveLanguage(null, envValue, savedConfig, CultureInfo.CurrentUICulture);
        }
    }
}
