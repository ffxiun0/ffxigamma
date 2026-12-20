/*
 * Copyright (c) 2015 ffxiun0
 * https://opensource.org/licenses/MIT
 */
using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace ffxigamma {
    static class Program {
        private const string AppMutexName = "ffxigamma-app-mutex";

        [STAThread]
        static int Main(string[] args) {
            InitializeApplication();

            if (HasOption(args, "/dx811-install"))
                return RunWithErrorPopup(Dx811.Install);
            if (HasOption(args, "/dx811-uninstall"))
                return RunWithErrorPopup(Dx811.Uninstall);

            if (HasOption(args, "/restart") && !WaitForClose(5))
                return Fail(Properties.Resources.RestartFail);

            var config = App.LoadConfig(showError: false);
            bool startFFXI = config.StartFFXI || HasOption(args, "/ffxi");

            if (IsRunning())
                return HandleAlreadyRunning(startFFXI);

            if (config.AdminMode && !IsAdminMode())
                return SwitchToAdminMode(args);

            return RunApp(startFFXI, HasOption(args, "/settings"));
        }

        private static void InitializeApplication() {
#if NET6_0_OR_GREATER
            ApplicationConfiguration.Initialize();
#else
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
#endif
        }

        private static int RunApp(bool startFFXI, bool openSettings) {
            using (new Mutex(false, AppMutexName)) {
                var app = new App() {
                    EnableAutoStartProgram = startFFXI,
                    OpenSettings = openSettings,
                };

                Application.Run(app);
            }

            return 0;
        }

        private static int HandleAlreadyRunning(bool startFFXI) {
            if (!startFFXI)
                return Warn(Properties.Resources.AlreadyRunning);

            if (!RemoteStartProgram())
                return Fail(Properties.Resources.RemoteControlFail);

            return 0;
        }

        private static int SwitchToAdminMode(string[] args) {
            if (FFXI.IsRunning()) {
                if (!Popup.YesNoWarning(Properties.Resources.AdminModeWarning))
                    return 1;
            }

            if (RestartAdminMode(args) == StartResult.Failure)
                return Fail(Properties.Resources.RestartFail);

            return 0;
        }

        private static int Fail(string message) {
            Popup.Error(message);
            return 1;
        }

        private static int Warn(string message) {
            Popup.Warning(message);
            return 1;
        }

        private static bool HasOption(string[] args, string option) {
            return args.Any(arg => string.Equals(arg, option, StringComparison.OrdinalIgnoreCase));
        }

        private static bool IsRunning() {
            string name = Process.GetCurrentProcess().ProcessName;
            var procs = Process.GetProcessesByName(name);
            return procs.Length > 1;
        }

        public static bool IsAdminMode() {
            return ProcessEx.IsUserAnAdmin();
        }

        public static StartResult RestartAdminMode(params string[] args) {
            var path = NativeMethods.GetModuleFileName();
            var newArgs = new[] { "/restart" }.Concat(args).ToArray();
            return ProcessEx.StartAdmin(path, newArgs);
        }

        public static StartResult RestartUserMode(params string[] args) {
            var path = NativeMethods.GetModuleFileName();
            var newArgs = new[] { "/restart" }.Concat(args).ToArray();
            return ProcessEx.StartUser(path, newArgs);
        }

        private static bool WaitForClose(int seconds) {
            var begin = DateTime.Now;
            while (IsRunning()) {
                var span = DateTime.Now - begin;
                if (span.TotalSeconds > seconds)
                    return false;
                Thread.Sleep(100);
            }
            return true;
        }

        private static bool RemoteStartProgram() {
            var rc = App.GetRemoteControl();
            return rc.SendCommand("StartProgram");
        }

        public static StartResult Dx811RunInstallProcess()
            => RunSelfAsAdminAndCheckExitCode("/dx811-install");

        public static StartResult Dx811RunUninstallProcess()
            => RunSelfAsAdminAndCheckExitCode("/dx811-uninstall");

        private static StartResult RunSelfAsAdminAndCheckExitCode(params string[] args) {
            var path = NativeMethods.GetModuleFileName();

            var (startResult, exitCode) = ProcessEx.StartAdminWithExitCode(path, args);
            if (startResult == StartResult.Success && exitCode != 0)
                return StartResult.Failure;

            return startResult;
        }

        private static int RunWithErrorPopup(Action action) {
            try {
                action();
            }
            catch (Exception ex) {
                return Fail(ex.Message);
            }
            return 0;
        }
    }
}
