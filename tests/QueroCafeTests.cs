using System;
using System.Diagnostics;
using System.IO;

namespace QueroCafe.Tests
{
    internal static class QueroCafeTests
    {
        private static int _passed;
        private static int _failed;

        private static int Main(string[] args)
        {
            string exePath = args.Length > 0 ? args[0] : Path.GetFullPath(@"bin\quero-cafe.exe");

            RunCliOptionTests();
            RunNativePowerTests();
            RunEndToEndTests(exePath);

            Console.WriteLine();
            Console.WriteLine(string.Format("Resumo: {0} passaram, {1} falharam.", _passed, _failed));
            return _failed == 0 ? 0 : 1;
        }

        private static void RunCliOptionTests()
        {
            CliOptions o1 = CliOptions.Parse(new string[0]);
            Assert(o1.ErrorMessage == null && !o1.Strong && !o1.TimeoutSeconds.HasValue && !o1.ShowHelp && !o1.ShowVersion,
                "CliOptions: argumentos vazios");

            CliOptions o2 = CliOptions.Parse(new string[] { "--forte" });
            Assert(o2.ErrorMessage == null && o2.Strong && !o2.TimeoutSeconds.HasValue,
                "CliOptions: --forte");

            CliOptions o3 = CliOptions.Parse(new string[] { "-t", "60" });
            Assert(o3.ErrorMessage == null && !o3.Strong && o3.TimeoutSeconds.HasValue && Math.Abs(o3.TimeoutSeconds.Value - 60.0) < 0.0001,
                "CliOptions: -t 60");

            CliOptions o4 = CliOptions.Parse(new string[] { "-t", "0.5" });
            Assert(o4.ErrorMessage == null && o4.TimeoutSeconds.HasValue && Math.Abs(o4.TimeoutSeconds.Value - 0.5) < 0.0001,
                "CliOptions: -t 0.5");

            CliOptions o5 = CliOptions.Parse(new string[] { "--tempo", "120" });
            Assert(o5.ErrorMessage == null && o5.TimeoutSeconds.HasValue && Math.Abs(o5.TimeoutSeconds.Value - 120.0) < 0.0001,
                "CliOptions: --tempo 120");

            CliOptions o6 = CliOptions.Parse(new string[] { "-t=30" });
            Assert(o6.ErrorMessage == null && o6.TimeoutSeconds.HasValue && Math.Abs(o6.TimeoutSeconds.Value - 30.0) < 0.0001,
                "CliOptions: -t=30");

            CliOptions o7 = CliOptions.Parse(new string[] { "--tempo=15" });
            Assert(o7.ErrorMessage == null && o7.TimeoutSeconds.HasValue && Math.Abs(o7.TimeoutSeconds.Value - 15.0) < 0.0001,
                "CliOptions: --tempo=15");

            CliOptions o8 = CliOptions.Parse(new string[] { "--forte", "-t", "10" });
            Assert(o8.ErrorMessage == null && o8.Strong && o8.TimeoutSeconds.HasValue && Math.Abs(o8.TimeoutSeconds.Value - 10.0) < 0.0001,
                "CliOptions: --forte -t 10");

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
        }

        private static void RunNativePowerTests()
        {
            int expectedSize = IntPtr.Size == 8 ? 40 : 28;
            int actualSize = NativePower.GetNativeInputStructSize();
            Assert(actualSize == expectedSize,
                string.Format("NativePower: sizeof(INPUT) esperado {0}, obtido {1}", expectedSize, actualSize));

            using (NativePower.AwakeSession normalSession = new NativePower.AwakeSession(false))
            {
                Assert(normalSession.ExecutionStateActive, "AwakeSession(false): ExecutionStateActive");
                Assert(normalSession.SystemRequestActive, "AwakeSession(false): SystemRequestActive");
                Assert(!normalSession.DisplayRequestActive, "AwakeSession(false): DisplayRequestActive == false");
            }

            using (NativePower.AwakeSession strongSession = new NativePower.AwakeSession(true))
            {
                Assert(strongSession.ExecutionStateActive, "AwakeSession(true): ExecutionStateActive");
                Assert(strongSession.SystemRequestActive, "AwakeSession(true): SystemRequestActive");
                Assert(strongSession.DisplayRequestActive, "AwakeSession(true): DisplayRequestActive");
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

            ProcessResult helpRes = RunExe(exePath, "--help");
            Assert(helpRes.ExitCode == 0 && helpRes.StdOut.Contains("--forte") && helpRes.StdOut.Contains("-t"),
                "E2E: --help");

            ProcessResult verRes = RunExe(exePath, "--version");
            Assert(verRes.ExitCode == 0 && verRes.StdOut.Contains("quero-cafe 1.0.0"),
                "E2E: --version");

            FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(exePath);
            Assert(versionInfo.ProductName == "quero-cafe",
                string.Format("E2E: PE ProductName esperado 'quero-cafe', obtido '{0}'", versionInfo.ProductName));
            Assert(versionInfo.CompanyName == "Ricardo Serradas",
                string.Format("E2E: PE CompanyName esperado 'Ricardo Serradas', obtido '{0}'", versionInfo.CompanyName));
            Assert(versionInfo.ProductVersion == "1.0.0",
                string.Format("E2E: PE ProductVersion esperado '1.0.0', obtido '{0}'", versionInfo.ProductVersion));
            Assert(versionInfo.FileVersion == "1.0.0.0",
                string.Format("E2E: PE FileVersion esperado '1.0.0.0', obtido '{0}'", versionInfo.FileVersion));
            Assert(verRes.StdOut.Trim() == string.Format("quero-cafe {0}", versionInfo.ProductVersion),
                "E2E: --version corresponde ao PE ProductVersion");

            ProcessResult invalidRes = RunExe(exePath, "--invalido");
            Assert(invalidRes.ExitCode == 2 && !string.IsNullOrWhiteSpace(invalidRes.StdErr),
                "E2E: --invalido");

            ProcessResult timedDefault = RunExe(exePath, "-t 0.3");
            Assert(timedDefault.ExitCode == 0 && timedDefault.ElapsedMs >= 200 && timedDefault.ElapsedMs < 5000,
                string.Format("E2E: -t 0.3 (exit={0}, elapsed={1}ms)", timedDefault.ExitCode, timedDefault.ElapsedMs));

            ProcessResult timedStrong = RunExe(exePath, "--forte -t 0.3");
            Assert(timedStrong.ExitCode == 0 && timedStrong.ElapsedMs >= 200 && timedStrong.ElapsedMs < 5000,
                string.Format("E2E: --forte -t 0.3 (exit={0}, elapsed={1}ms)", timedStrong.ExitCode, timedStrong.ElapsedMs));
        }

        private static ProcessResult RunExe(string exePath, string arguments)
        {
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = exePath;
            psi.Arguments = arguments;
            psi.UseShellExecute = false;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            psi.CreateNoWindow = true;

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
