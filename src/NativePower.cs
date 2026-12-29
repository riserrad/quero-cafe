using System;
using System.Runtime.InteropServices;

namespace QueroCafe
{
    public enum AwakeMode
    {
        Default,
        Display,
        Strong
    }

    public static class NativePower
    {
        public const uint ES_SYSTEM_REQUIRED = 0x00000001u;
        public const uint ES_DISPLAY_REQUIRED = 0x00000002u;
        public const uint ES_CONTINUOUS = 0x80000000u;

        private const uint POWER_REQUEST_CONTEXT_VERSION = 0u;
        private const uint POWER_REQUEST_CONTEXT_SIMPLE_STRING = 0x00000001u;

        private const uint INPUT_KEYBOARD = 1u;
        private const ushort VK_F15 = 0x7E;
        private const uint KEYEVENTF_KEYUP = 0x0002u;

        private static readonly IntPtr INVALID_HANDLE_VALUE = new IntPtr(-1);

        public enum PowerRequestType
        {
            PowerRequestDisplayRequired = 0,
            PowerRequestSystemRequired = 1,
            PowerRequestAwayModeRequired = 2,
            PowerRequestExecutionRequired = 3
        }

        public delegate bool ConsoleCtrlDelegate(uint ctrlType);

        [StructLayout(LayoutKind.Sequential)]
        internal struct SYSTEM_POWER_STATUS
        {
            public byte ACLineStatus;
            public byte BatteryFlag;
            public byte BatteryLifePercent;
            public byte SystemStatusFlag;
            public uint BatteryLifeTime;
            public uint BatteryFullLifeTime;

            internal bool ShouldStop(bool acOnly, int? minBattery)
            {
                // Require a known, offline power source and a battery with a valid reading.
                const byte NoSystemBattery = 128;
                if (ACLineStatus != 0 || (BatteryFlag & NoSystemBattery) != 0 || BatteryLifePercent > 100)
                {
                    return false;
                }

                return acOnly || (minBattery.HasValue && BatteryLifePercent <= minBattery.Value);
            }
        }

        [DllImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool GetSystemPowerStatus(out SYSTEM_POWER_STATUS status);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct REASON_CONTEXT
        {
            public uint Version;
            public uint Flags;
            [MarshalAs(UnmanagedType.LPWStr)]
            public string SimpleReasonString;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct INPUT
        {
            public uint type;
            public InputUnion U;
        }

        [StructLayout(LayoutKind.Explicit)]
        private struct InputUnion
        {
            [FieldOffset(0)]
            public MOUSEINPUT mi;
            [FieldOffset(0)]
            public KEYBDINPUT ki;
            [FieldOffset(0)]
            public HARDWAREINPUT hi;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public uint mouseData;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct KEYBDINPUT
        {
            public ushort wVk;
            public ushort wScan;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct HARDWAREINPUT
        {
            public uint uMsg;
            public ushort wParamL;
            public ushort wParamH;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern uint SetThreadExecutionState(uint esFlags);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern IntPtr PowerCreateRequest(ref REASON_CONTEXT context);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool PowerSetRequest(IntPtr powerRequest, PowerRequestType requestType);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool PowerClearRequest(IntPtr powerRequest, PowerRequestType requestType);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool CloseHandle(IntPtr hObject);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetConsoleCtrlHandler(ConsoleCtrlDelegate handler, [MarshalAs(UnmanagedType.Bool)] bool add);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        public static int GetNativeInputStructSize()
        {
            return Marshal.SizeOf(typeof(INPUT));
        }

        public static bool SendUserActivityPulse(out int win32Error)
        {
            INPUT[] inputs = new INPUT[2];

            inputs[0].type = INPUT_KEYBOARD;
            inputs[0].U.ki.wVk = VK_F15;
            inputs[0].U.ki.wScan = 0;
            inputs[0].U.ki.dwFlags = 0u;
            inputs[0].U.ki.time = 0u;
            inputs[0].U.ki.dwExtraInfo = IntPtr.Zero;

            inputs[1].type = INPUT_KEYBOARD;
            inputs[1].U.ki.wVk = VK_F15;
            inputs[1].U.ki.wScan = 0;
            inputs[1].U.ki.dwFlags = KEYEVENTF_KEYUP;
            inputs[1].U.ki.time = 0u;
            inputs[1].U.ki.dwExtraInfo = IntPtr.Zero;

            uint sent = SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(INPUT)));
            if (sent == (uint)inputs.Length)
            {
                win32Error = 0;
                return true;
            }

            win32Error = Marshal.GetLastWin32Error();
            return false;
        }

        public sealed class AwakeSession : IDisposable
        {
            private IntPtr _powerRequestHandle = IntPtr.Zero;
            private bool _disposed;

            public bool ExecutionStateActive { get; private set; }
            public bool SystemRequestActive { get; private set; }
            public bool DisplayRequestActive { get; private set; }
            public bool ExecutionRequestActive { get; private set; }

            public AwakeSession(AwakeMode mode)
                : this(mode, Localization.DetectOsLanguage())
            {
            }

            public AwakeSession(AwakeMode mode, AppLanguage language)
            {
                bool keepDisplay = mode != AwakeMode.Default;
                if (keepDisplay)
                {
                    SetThreadExecutionState(ES_SYSTEM_REQUIRED | ES_DISPLAY_REQUIRED);
                }

                uint flags = ES_CONTINUOUS | ES_SYSTEM_REQUIRED;
                if (keepDisplay)
                {
                    flags |= ES_DISPLAY_REQUIRED;
                }

                uint prevState = SetThreadExecutionState(flags);
                ExecutionStateActive = (prevState != 0u);

                REASON_CONTEXT context = new REASON_CONTEXT();
                context.Version = POWER_REQUEST_CONTEXT_VERSION;
                context.Flags = POWER_REQUEST_CONTEXT_SIMPLE_STRING;
                context.SimpleReasonString = Messages.PowerRequestReason(mode, language);

                IntPtr handle = PowerCreateRequest(ref context);
                if (handle != IntPtr.Zero && handle != INVALID_HANDLE_VALUE)
                {
                    _powerRequestHandle = handle;
                    SystemRequestActive = PowerSetRequest(_powerRequestHandle, PowerRequestType.PowerRequestSystemRequired);
                    if (keepDisplay)
                    {
                        DisplayRequestActive = PowerSetRequest(_powerRequestHandle, PowerRequestType.PowerRequestDisplayRequired);
                    }
                    ExecutionRequestActive = PowerSetRequest(_powerRequestHandle, PowerRequestType.PowerRequestExecutionRequired);
                }

                if (!ExecutionStateActive && !SystemRequestActive)
                {
                    Dispose();
                    throw new InvalidOperationException(Messages.PowerApiFailure(language));
                }
            }

            public void RefreshExecutionState(bool strong)
            {
                if (_disposed)
                {
                    return;
                }

                if (strong)
                {
                    SetThreadExecutionState(ES_SYSTEM_REQUIRED | ES_DISPLAY_REQUIRED);
                }

                uint flags = ES_CONTINUOUS | ES_SYSTEM_REQUIRED;
                if (strong)
                {
                    flags |= ES_DISPLAY_REQUIRED;
                }

                uint result = SetThreadExecutionState(flags);
                if (result != 0u)
                {
                    ExecutionStateActive = true;
                }
            }

            public void Dispose()
            {
                if (_disposed)
                {
                    return;
                }

                _disposed = true;

                if (_powerRequestHandle != IntPtr.Zero && _powerRequestHandle != INVALID_HANDLE_VALUE)
                {
                    if (ExecutionRequestActive)
                    {
                        PowerClearRequest(_powerRequestHandle, PowerRequestType.PowerRequestExecutionRequired);
                        ExecutionRequestActive = false;
                    }
                    if (DisplayRequestActive)
                    {
                        PowerClearRequest(_powerRequestHandle, PowerRequestType.PowerRequestDisplayRequired);
                        DisplayRequestActive = false;
                    }
                    if (SystemRequestActive)
                    {
                        PowerClearRequest(_powerRequestHandle, PowerRequestType.PowerRequestSystemRequired);
                        SystemRequestActive = false;
                    }

                    CloseHandle(_powerRequestHandle);
                    _powerRequestHandle = IntPtr.Zero;
                }

                if (ExecutionStateActive)
                {
                    SetThreadExecutionState(ES_CONTINUOUS);
                    ExecutionStateActive = false;
                }
            }
        }
    }
}
