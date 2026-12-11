using System;
using System.Diagnostics;
using System.Globalization;
using System.Threading;

namespace QueroCafe
{
    internal static class Program
    {
        private const string Version = "1.0.0";
        private const int PulseIntervalMs = 59000;

        private const uint CTRL_CLOSE_EVENT = 2u;
        private const uint CTRL_LOGOFF_EVENT = 5u;
        private const uint CTRL_SHUTDOWN_EVENT = 6u;

        private static NativePower.ConsoleCtrlDelegate _ctrlHandler;

        private static int Main(string[] args)
        {
            CliOptions options = CliOptions.Parse(args);
            if (options.ErrorMessage != null)
            {
                Console.Error.WriteLine(options.ErrorMessage);
                Console.Error.WriteLine("Uso: quero-cafe [--forte] [-t <segundos>]");
                return 2;
            }

            if (options.ShowHelp)
            {
                PrintHelp();
                return 0;
            }

            if (options.ShowVersion)
            {
                Console.WriteLine(string.Format("quero-cafe {0}", Version));
                return 0;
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
                    using (AwakeSessionWrapper sessionWrapper = new AwakeSessionWrapper(options.Strong))
                    {
                        PrintStartupMessage(options);

                        bool pulseWarningLogged = false;
                        if (options.Strong)
                        {
                            int win32Error;
                            if (!NativePower.SendUserActivityPulse(out win32Error) && !pulseWarningLogged)
                            {
                                pulseWarningLogged = true;
                                Console.Error.WriteLine(string.Format(
                                    "Aviso: pulso de atividade (SendInput) indisponível (Win32 {0}); mantendo apenas APIs de energia.",
                                    win32Error));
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
                                    Console.Error.WriteLine(string.Format(
                                        "Aviso: pulso de atividade (SendInput) indisponível (Win32 {0}); mantendo apenas APIs de energia.",
                                        win32Error));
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
                        Console.WriteLine("quero-cafe encerrado.");
                    }
                    else
                    {
                        Console.WriteLine("Tempo concluído. quero-cafe encerrado.");
                    }

                    return 0;
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine(string.Format("Erro: {0}", ex.Message));
                    return 1;
                }
                finally
                {
                    cleanupDone.Set();
                    NativePower.SetConsoleCtrlHandler(_ctrlHandler, false);
                }
            }
        }

        private static void PrintStartupMessage(CliOptions options)
        {
            string modeLabel = options.Strong
                ? "Modo forte ativo (--forte, equivalente a caffeinate -disu): impedindo suspensão do sistema, da tela e simulando atividade periódica."
                : "Modo padrão ativo (equivalente a caffeinate -i): impedindo suspensão do sistema por ociosidade.";

            Console.WriteLine(modeLabel);

            if (options.TimeoutSeconds.HasValue)
            {
                string formattedSeconds = options.TimeoutSeconds.Value.ToString("0.###", CultureInfo.InvariantCulture);
                Console.WriteLine(string.Format("Duração configurada: {0}s. Pressione Ctrl+C para encerrar antes.", formattedSeconds));
            }
            else
            {
                Console.WriteLine("Pressione Ctrl+C para encerrar.");
            }
        }

        private static void PrintHelp()
        {
            Console.WriteLine("quero-cafe - Mantém o Windows acordado (equivalente ao caffeinate do macOS)");
            Console.WriteLine();
            Console.WriteLine("Uso:");
            Console.WriteLine("  quero-cafe [opções]");
            Console.WriteLine();
            Console.WriteLine("Opções:");
            Console.WriteLine("  (sem opções)          Impede a suspensão do sistema por ociosidade (equivale a -i).");
            Console.WriteLine("  --forte               Equivale a 'caffeinate -disu': impede suspensão do sistema");
            Console.WriteLine("                        e da tela, acorda a tela e envia pulso sutil de atividade");
            Console.WriteLine("                        (tecla F15 a cada 59s) para evitar bloqueio e status Ausente.");
            Console.WriteLine("  -t, --tempo <seg>     Define a duração em segundos antes de encerrar automaticamente.");
            Console.WriteLine("  -h, --help            Exibe esta ajuda.");
            Console.WriteLine("  -v, --version         Exibe a versão.");
            Console.WriteLine();
            Console.WriteLine("Exemplos:");
            Console.WriteLine("  quero-cafe");
            Console.WriteLine("  quero-cafe --forte");
            Console.WriteLine("  quero-cafe --forte -t 3600");
        }

        private sealed class AwakeSessionWrapper : IDisposable
        {
            public NativePower.AwakeSession Session { get; private set; }

            public AwakeSessionWrapper(bool strong)
            {
                Session = new NativePower.AwakeSession(strong);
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
