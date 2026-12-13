using System;
using System.Diagnostics;
using System.Globalization;
using System.Threading;

namespace QueroCafe
{
    internal static class Program
    {
        private const string Version = "1.0.1";
        private const int PulseIntervalMs = 59000;

        private const uint CTRL_CLOSE_EVENT = 2u;
        private const uint CTRL_LOGOFF_EVENT = 5u;
        private const uint CTRL_SHUTDOWN_EVENT = 6u;

        private static NativePower.ConsoleCtrlDelegate _ctrlHandler;

        private static int Main(string[] args)
        {
            AppLanguage baseLanguage = Localization.ResolveBaseLanguage();
            CliOptions options = CliOptions.Parse(args, baseLanguage);
            AppLanguage activeLanguage = options.EffectiveLanguage;

            if (options.ErrorMessage != null)
            {
                Console.Error.WriteLine(options.ErrorMessage);
                Console.Error.WriteLine(Messages.UsageLine(activeLanguage));
                return 2;
            }

            if (options.ShowHelp)
            {
                PrintHelp(activeLanguage);
                return 0;
            }

            if (options.ShowVersion)
            {
                Console.WriteLine(string.Format("quero-cafe {0}", Version));
                return 0;
            }

            if (options.HasSetLanguage)
            {
                try
                {
                    UserConfig.SaveLanguage(options.SetLanguageValue);
                    if (options.SetLanguageValue.HasValue)
                    {
                        Console.WriteLine(Messages.LanguageSaved(options.SetLanguageValue.Value));
                    }
                    else
                    {
                        AppLanguage osLanguage = Localization.DetectOsLanguage();
                        Console.WriteLine(Messages.LanguageResetAuto(osLanguage));
                    }

                    return 0;
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine(Messages.RuntimeError(ex.Message, activeLanguage));
                    return 1;
                }
            }

            using (ManualResetEvent stopEvent = new ManualResetEvent(false))
            using (ManualResetEvent cleanupDone = new ManualResetEvent(false))
            {
                bool interrupted = false;
                object stateLock = new object();

                Console.CancelKeyPress += delegate(object sender, ConsoleCancelEventArgs e)
                {
                    e.Cancel = true;
                    lock (stateLock)
                    {
                        interrupted = true;
                    }
                    stopEvent.Set();
                };

                _ctrlHandler = delegate(uint ctrlType)
                {
                    if (ctrlType == CTRL_CLOSE_EVENT || ctrlType == CTRL_LOGOFF_EVENT || ctrlType == CTRL_SHUTDOWN_EVENT)
                    {
                        lock (stateLock)
                        {
                            interrupted = true;
                        }
                        stopEvent.Set();
                        cleanupDone.WaitOne(1500);
                    }
                    return false;
                };

                NativePower.SetConsoleCtrlHandler(_ctrlHandler, true);

                try
                {
                    using (AwakeSessionWrapper sessionWrapper = new AwakeSessionWrapper(options.Strong, activeLanguage))
                    {
                        PrintStartupMessage(options, activeLanguage);

                        bool pulseWarningLogged = false;
                        if (options.Strong)
                        {
                            int win32Error;
                            if (!NativePower.SendUserActivityPulse(out win32Error) && !pulseWarningLogged)
                            {
                                pulseWarningLogged = true;
                                Console.Error.WriteLine(Messages.SendInputUnavailableWarning(win32Error, activeLanguage));
                            }
                        }

                        Stopwatch stopwatch = options.TimeoutSeconds.HasValue ? Stopwatch.StartNew() : null;
                        double timeoutMs = options.TimeoutSeconds.HasValue ? options.TimeoutSeconds.Value * 1000.0 : 0.0;

                        while (true)
                        {
                            int waitMs;
                            if (stopwatch != null)
                            {
                                double remainingDouble = timeoutMs - stopwatch.Elapsed.TotalMilliseconds;
                                if (remainingDouble <= 0.0)
                                {
                                    break;
                                }

                                long remainingMs = (long)Math.Ceiling(remainingDouble);
                                if (options.Strong)
                                {
                                    waitMs = (int)Math.Min(PulseIntervalMs, remainingMs);
                                }
                                else
                                {
                                    waitMs = (int)Math.Min(int.MaxValue, remainingMs);
                                }

                                if (waitMs < 1)
                                {
                                    waitMs = 1;
                                }
                            }
                            else
                            {
                                waitMs = options.Strong ? PulseIntervalMs : Timeout.Infinite;
                            }

                            if (stopEvent.WaitOne(waitMs))
                            {
                                break;
                            }

                            if (stopwatch != null && stopwatch.Elapsed.TotalMilliseconds >= timeoutMs)
                            {
                                break;
                            }

                            if (options.Strong)
                            {
                                sessionWrapper.Session.RefreshExecutionState(true);

                                int win32Error;
                                if (!NativePower.SendUserActivityPulse(out win32Error) && !pulseWarningLogged)
                                {
                                    pulseWarningLogged = true;
                                    Console.Error.WriteLine(Messages.SendInputUnavailableWarning(win32Error, activeLanguage));
                                }
                            }
                        }
                    }

                    bool wasInterrupted;
                    lock (stateLock)
                    {
                        wasInterrupted = interrupted;
                    }

                    if (wasInterrupted)
                    {
                        Console.WriteLine(Messages.StoppedInterrupted(activeLanguage));
                    }
                    else
                    {
                        Console.WriteLine(Messages.StoppedTimeout(activeLanguage));
                    }

                    return 0;
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine(Messages.RuntimeError(ex.Message, activeLanguage));
                    return 1;
                }
                finally
                {
                    cleanupDone.Set();
                    NativePower.SetConsoleCtrlHandler(_ctrlHandler, false);
                }
            }
        }

        private static void PrintStartupMessage(CliOptions options, AppLanguage language)
        {
            string[] bannerLines = Messages.StartupBannerLines();
            for (int i = 0; i < bannerLines.Length; i++)
            {
                Console.WriteLine(bannerLines[i]);
            }

            Console.WriteLine();
            Console.WriteLine(Messages.StartupModeLabel(options.Strong, language));

            if (options.TimeoutSeconds.HasValue)
            {
                string formattedSeconds = options.TimeoutSeconds.Value.ToString("0.###", CultureInfo.InvariantCulture);
                Console.WriteLine(Messages.StartupDurationLine(formattedSeconds, language));
            }
            else
            {
                Console.WriteLine(Messages.StartupStopPrompt(language));
            }
        }

        private static void PrintHelp(AppLanguage language)
        {
            string[] lines = Messages.HelpLines(language);
            for (int i = 0; i < lines.Length; i++)
            {
                Console.WriteLine(lines[i]);
            }
        }

        private sealed class AwakeSessionWrapper : IDisposable
        {
            public NativePower.AwakeSession Session { get; private set; }

            public AwakeSessionWrapper(bool strong, AppLanguage language)
            {
                Session = new NativePower.AwakeSession(strong, language);
            }

            public void Dispose()
            {
                if (Session != null)
                {
                    Session.Dispose();
                }
            }
        }
    }
}
