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
        private const string EndTimeFormat = "yyyy-MM-dd HH:mm zzz";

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
                    string batteryStopReason = BatteryStopReason(options);
                    if (batteryStopReason != null)
                    {
                        Console.WriteLine(batteryStopReason);
                        return 0;
                    }

                    using (AwakeSessionWrapper sessionWrapper = new AwakeSessionWrapper(options.Mode, activeLanguage))
                    {
                        DateTime startUtc = DateTime.UtcNow;
                        DateTime? untilUtc = null;
                        if (options.Until.HasValue)
                        {
                            untilUtc = UntilResolver.ResolveTargetUtc(
                                startUtc, options.Until.Value.Hours, options.Until.Value.Minutes, TimeZoneInfo.Local);
                        }

                        PrintStartupMessage(options, untilUtc, startUtc, activeLanguage);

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
                        Stopwatch pulseClock = Stopwatch.StartNew();

                        while (true)
                        {
                            double remainingMs = double.PositiveInfinity;
                            if (stopwatch != null)
                            {
                                remainingMs = timeoutMs - stopwatch.Elapsed.TotalMilliseconds;
                            }
                            else if (untilUtc.HasValue)
                            {
                                remainingMs = (untilUtc.Value - DateTime.UtcNow).TotalMilliseconds;
                            }

                            if (remainingMs <= 0.0)
                            {
                                break;
                            }

                            if (options.Strong && pulseClock.Elapsed.TotalMilliseconds >= PulseIntervalMs)
                            {
                                pulseClock.Reset();
                                pulseClock.Start();
                                sessionWrapper.Session.RefreshExecutionState(true);

                                int win32Error;
                                if (!NativePower.SendUserActivityPulse(out win32Error) && !pulseWarningLogged)
                                {
                                    pulseWarningLogged = true;
                                    Console.Error.WriteLine(Messages.SendInputUnavailableWarning(win32Error, activeLanguage));
                                }
                            }

                            double sliceMs = remainingMs;
                            if (untilUtc.HasValue || options.HasBatteryGuard)
                            {
                                // Recheck the wall clock or battery even during an indefinite session.
                                sliceMs = Math.Min(sliceMs, PulseIntervalMs);
                            }

                            if (options.Strong)
                            {
                                sliceMs = Math.Min(sliceMs, PulseIntervalMs - pulseClock.Elapsed.TotalMilliseconds);
                            }

                            int waitMs = double.IsPositiveInfinity(sliceMs)
                                ? Timeout.Infinite
                                : (int)Math.Max(1.0, Math.Min(int.MaxValue, Math.Ceiling(sliceMs)));

                            if (stopEvent.WaitOne(waitMs))
                            {
                                break;
                            }

                            batteryStopReason = BatteryStopReason(options);
                            if (batteryStopReason != null)
                            {
                                break;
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
                    else if (batteryStopReason != null)
                    {
                        Console.WriteLine(batteryStopReason);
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

        private static string BatteryStopReason(CliOptions options)
        {
            NativePower.SYSTEM_POWER_STATUS status;
            if (!options.HasBatteryGuard || !NativePower.GetSystemPowerStatus(out status)
                || !status.ShouldStop(options.AcOnly, options.MinBattery))
            {
                return null;
            }

            return Messages.StoppedOnBattery(options.AcOnly, status.BatteryLifePercent, options.EffectiveLanguage);
        }

        private static void PrintStartupMessage(CliOptions options, DateTime? untilUtc, DateTime startUtc, AppLanguage language)
        {
            string[] bannerLines = Messages.StartupBannerLines();
            for (int i = 0; i < bannerLines.Length; i++)
            {
                Console.WriteLine(bannerLines[i]);
            }

            Console.WriteLine();
            Console.WriteLine(Messages.StartupModeLabel(options.Mode, language));

            if (options.TimeoutSeconds.HasValue)
            {
                string formattedSeconds = options.TimeoutSeconds.Value.ToString("0.###", CultureInfo.InvariantCulture);
                Console.WriteLine(Messages.StartupDurationLine(formattedSeconds, language));

                DateTime endUtc = startUtc.AddSeconds(options.TimeoutSeconds.Value);
                Console.WriteLine(Messages.StartupEndTimeLine(FormatEndTime(endUtc), language));
            }
            else if (untilUtc.HasValue)
            {
                DateTime startDate = TimeZoneInfo.ConvertTimeFromUtc(startUtc, TimeZoneInfo.Local).Date;
                if (TimeZoneInfo.ConvertTimeFromUtc(untilUtc.Value, TimeZoneInfo.Local).Date > startDate)
                {
                    string requested = options.Until.Value.ToString(@"hh\:mm", CultureInfo.InvariantCulture);
                    Console.WriteLine(Messages.StartupUntilNextDayLine(requested, language));
                }

                Console.WriteLine(Messages.StartupEndTimeLine(FormatEndTime(untilUtc.Value), language));
                Console.WriteLine(Messages.StartupStopPrompt(language));
            }
            else
            {
                Console.WriteLine(Messages.StartupStopPrompt(language));
            }
        }

        private static string FormatEndTime(DateTime endUtc)
        {
            DateTimeOffset local = TimeZoneInfo.ConvertTime(new DateTimeOffset(endUtc), TimeZoneInfo.Local);
            return local.ToString(EndTimeFormat, CultureInfo.InvariantCulture);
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

            public AwakeSessionWrapper(AwakeMode mode, AppLanguage language)
            {
                Session = new NativePower.AwakeSession(mode, language);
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
