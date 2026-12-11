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
        public string ErrorMessage { get; private set; }

        public static CliOptions Parse(string[] args)
        {
            CliOptions options = new CliOptions();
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

                if (arg == "--forte")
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
                else if (arg == "-t" || arg == "--tempo")
                {
                    if (i + 1 >= args.Length)
                    {
                        options.ErrorMessage = string.Format("A opção '{0}' exige um valor em segundos (ex: {0} 3600).", arg);
                        return options;
                    }

                    string rawValue = args[++i];
                    double parsed;
                    if (!TryParsePositiveSeconds(rawValue, out parsed))
                    {
                        options.ErrorMessage = string.Format("Valor inválido para '{0}': '{1}'. Informe um número positivo de segundos.", arg, rawValue);
                        return options;
                    }

                    options.TimeoutSeconds = parsed;
                }
                else if (arg.StartsWith("-t=", StringComparison.Ordinal) || arg.StartsWith("--tempo=", StringComparison.Ordinal))
                {
                    int eqIndex = arg.IndexOf('=');
                    string flagName = arg.Substring(0, eqIndex);
                    string rawValue = arg.Substring(eqIndex + 1);
                    double parsed;
                    if (!TryParsePositiveSeconds(rawValue, out parsed))
                    {
                        options.ErrorMessage = string.Format("Valor inválido para '{0}': '{1}'. Informe um número positivo de segundos.", flagName, rawValue);
                        return options;
                    }

                    options.TimeoutSeconds = parsed;
                }
                else
                {
                    options.ErrorMessage = string.Format("Opção desconhecida: '{0}'. Use --help para ver as opções.", arg);
                    return options;
                }
            }

            return options;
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
