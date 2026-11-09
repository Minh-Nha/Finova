using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;

namespace GUI
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private const string AppMutexName = "Finova_App_Mutex_12345";
        private Mutex? _mutex;
        private bool _hasHandle;

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        private const int SW_RESTORE = 9;

        protected override void OnStartup(StartupEventArgs e)
        {
            _mutex = new Mutex(true, AppMutexName, out bool isNewInstance);
            _hasHandle = isNewInstance;

            if (!isNewInstance)
            {
                // Đã có một instance đang chạy -> focus cửa sổ cũ và thoát instance mới
                BringExistingInstanceToFront();
                Shutdown();
                return;
            }

            base.OnStartup(e);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            if (_hasHandle && _mutex != null)
            {
                try
                {
                    _mutex.ReleaseMutex();
                }
                catch
                {
                    // Tránh crash nếu mutex đã bị giải phóng ngoài ý muốn
                }
                _mutex.Dispose();
                _mutex = null;
            }

            base.OnExit(e);
        }

        private static void BringExistingInstanceToFront()
        {
            try
            {
                var current = Process.GetCurrentProcess();
                var otherProcesses = Process.GetProcessesByName(current.ProcessName);

                foreach (var proc in otherProcesses)
                {
                    if (proc.Id == current.Id) continue;

                    IntPtr targetHandle = proc.MainWindowHandle;

                    if (targetHandle == IntPtr.Zero)
                    {
                        // Fallback: Tìm cửa sổ hiển thị đầu tiên của process cũ
                        EnumWindows((hWnd, lParam) =>
                        {
                            GetWindowThreadProcessId(hWnd, out uint procId);
                            if (procId == proc.Id && IsWindowVisible(hWnd))
                            {
                                targetHandle = hWnd;
                                return false; // Dừng duyệt
                            }
                            return true;
                        }, IntPtr.Zero);
                    }

                    if (targetHandle != IntPtr.Zero)
                    {
                        if (IsIconic(targetHandle))
                        {
                            ShowWindow(targetHandle, SW_RESTORE);
                        }
                        SetForegroundWindow(targetHandle);
                        break;
                    }
                }
            }
            catch
            {
                // Bỏ qua ngoại lệ nếu process đã thoát hoặc không có quyền truy cập
            }
        }
    }
}
