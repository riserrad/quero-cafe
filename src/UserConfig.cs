using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace QueroCafe
{
    public static class UserConfig
    {
        private const string AppFolderName = "quero-cafe";
        private const string ConfigFileName = "config.ini";

        public static string GetConfigFilePath()
        {
            string appData = Environment.GetEnvironmentVariable("APPDATA");
            if (string.IsNullOrWhiteSpace(appData))
            {
                appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            }

            if (string.IsNullOrWhiteSpace(appData))
            {
                return null;
            }

            return Path.Combine(Path.Combine(appData, AppFolderName), ConfigFileName);
        }

        public static AppLanguage? TryLoadLanguage()
        {
            return TryLoadLanguage(GetConfigFilePath());
        }

        public static AppLanguage? TryLoadLanguage(string configFilePath)
        {
            if (string.IsNullOrWhiteSpace(configFilePath) || !File.Exists(configFilePath))
            {
                return null;
            }

            try
            {
                Encoding utf8NoBom = new UTF8Encoding(false);
                string[] lines = File.ReadAllLines(configFilePath, utf8NoBom);
                for (int i = 0; i < lines.Length; i++)
                {
                    string trimmed = lines[i].Trim();
                    if (trimmed.Length == 0 || trimmed[0] == '#' || trimmed[0] == ';')
                    {
                        continue;
                    }

                    int eq = trimmed.IndexOf('=');
                    if (eq <= 0)
                    {
                        continue;
                    }

                    string key = trimmed.Substring(0, eq).Trim();
                    string val = trimmed.Substring(eq + 1).Trim();
                    if (string.Equals(key, "lang", StringComparison.OrdinalIgnoreCase))
                    {
                        AppLanguage parsed;
                        if (Localization.TryParseLanguage(val, out parsed))
                        {
                            return parsed;
                        }

                        return null;
                    }
                }
            }
            catch (IOException)
            {
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                return null;
            }

            return null;
        }

        public static void SaveLanguage(AppLanguage? language)
        {
            SaveLanguage(GetConfigFilePath(), language);
        }

        public static void SaveLanguage(string configFilePath, AppLanguage? language)
        {
            if (string.IsNullOrWhiteSpace(configFilePath))
            {
                throw new InvalidOperationException("Configuration path is unavailable.");
            }

            Encoding utf8NoBom = new UTF8Encoding(false);
            List<string> preservedLines = new List<string>();
            bool hasNonEmptyPreserved = false;

            if (File.Exists(configFilePath))
            {
                string[] existingLines = File.ReadAllLines(configFilePath, utf8NoBom);
                for (int i = 0; i < existingLines.Length; i++)
                {
                    string line = existingLines[i];
                    string trimmed = line.Trim();

                    if (trimmed.Length > 0 && trimmed[0] != '#' && trimmed[0] != ';')
                    {
                        int eq = trimmed.IndexOf('=');
                        if (eq > 0)
                        {
                            string key = trimmed.Substring(0, eq).Trim();
                            if (string.Equals(key, "lang", StringComparison.OrdinalIgnoreCase))
                            {
                                continue;
                            }
                        }
                    }

                    if (trimmed.Length == 0 && (preservedLines.Count == 0 || preservedLines[preservedLines.Count - 1].Length == 0))
                    {
                        continue;
                    }

                    preservedLines.Add(line);
                    if (trimmed.Length > 0)
                    {
                        hasNonEmptyPreserved = true;
                    }
                }

                while (preservedLines.Count > 0 && preservedLines[preservedLines.Count - 1].Trim().Length == 0)
                {
                    preservedLines.RemoveAt(preservedLines.Count - 1);
                }
            }

            if (!language.HasValue)
            {
                if (!hasNonEmptyPreserved)
                {
                    if (File.Exists(configFilePath))
                    {
                        File.Delete(configFilePath);
                    }

                    string parentDir = Path.GetDirectoryName(configFilePath);
                    if (!string.IsNullOrWhiteSpace(parentDir) && Directory.Exists(parentDir))
                    {
                        try
                        {
                            if (Directory.GetFileSystemEntries(parentDir).Length == 0)
                            {
                                Directory.Delete(parentDir);
                            }
                        }
                        catch (IOException)
                        {
                        }
                        catch (UnauthorizedAccessException)
                        {
                        }
                    }

                    return;
                }

                string preservedContent = string.Join("\n", preservedLines.ToArray()) + "\n";
                File.WriteAllText(configFilePath, preservedContent, utf8NoBom);
                return;
            }

            string dir = Path.GetDirectoryName(configFilePath);
            if (!string.IsNullOrWhiteSpace(dir))
            {
                Directory.CreateDirectory(dir);
            }

            preservedLines.Add(string.Format("lang={0}", Localization.ToCode(language.Value)));
            string content = string.Join("\n", preservedLines.ToArray()) + "\n";
            File.WriteAllText(configFilePath, content, utf8NoBom);
        }
    }
}
