/*
 * Copyright (c) 2015 ffxiun0
 * https://opensource.org/licenses/MIT
 */
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;

namespace ffxigamma {
    static class Program {
        private const string AppMutexName = "ffxigamma-app-mutex";

        [STAThread]
        static int Main() {
#if NET6_0_OR_GREATER
            ApplicationConfiguration.Initialize();
#else
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
#endif
            if (HaveOption("/dx811-install"))
                return Dx811Install();
            if (HaveOption("/dx811-uninstall"))
                return Dx811Uninstall();

            var config = App.LoadConfig(false);

            if (HaveOption("/restart")) {
                if (!WaitForClose(5)) {
                    Popup.Error(Properties.Resources.RestartFail);
                    return 1;
                }
            }

            if (IsRunning()) {
                if (HaveOption("/ffxi") || config.StartFFXI) {
                    if (!RemoteStartProgram()) {
                        Popup.Error(Properties.Resources.RemoteControlFail);
                        return 1;
                    }
                } else {
                    Popup.Warning(Properties.Resources.AlreadyRunning);
                    return 1;
                }
                return 0;
            }

            if (config.AdminMode && !IsAdminMode()) {
                if (FFXI.IsRunning()) {
                    if (!Popup.YesNoWarning(Properties.Resources.AdminModeWarning))
                        return 1;
                }
                if (RestartAdminMode() == StartResult.Failure) {
                    Popup.Error(Properties.Resources.RestartFail);
                    return 1;
                }
                return 0;
            }

            using (new Mutex(false, AppMutexName)) {
                var app = new App();
                app.EnableAutoStartProgram = HaveOption("/ffxi") || config.StartFFXI;
                app.OpenSettings = HaveOption("/settings");

                Application.Run(app);
            }

            return 0;
        }

        private static bool HaveOption(string option) {
            option = option.ToLower();

            var args = Environment.GetCommandLineArgs();
            for (int i = 1; i < args.Length; i++) {
                if (args[i].ToLower() == option)
                    return true;
            }

            return false;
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
            var newArgs = new List<string>();
            newArgs.Add("/restart");
            newArgs.AddRange(args);
            return ProcessEx.StartAdmin(path, newArgs.ToArray());
        }

        public static StartResult RestartUserMode(params string[] args) {
            var path = NativeMethods.GetModuleFileName();
            var newArgs = new List<string>();
            newArgs.Add("/restart");
            newArgs.AddRange(args);
            return ProcessEx.StartUser(path, newArgs.ToArray());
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

        public static StartResult Dx811RunInstallProcess() {
            var path = NativeMethods.GetModuleFileName();
            var (startResult, exitCode) = ProcessEx.StartAdminWithExitCode(path, "/dx811-install");
            if (startResult == StartResult.Success) {
                if (exitCode != 0)
                    return StartResult.Failure;
            }
            return startResult;
        }

        public static StartResult Dx811RunUninstallProcess() {
            var path = NativeMethods.GetModuleFileName();
            var (startResult, exitCode) = ProcessEx.StartAdminWithExitCode(path, "/dx811-uninstall");
            if (startResult == StartResult.Success) {
                if (exitCode != 0)
                    return StartResult.Failure;
            }
            return startResult;
        }

        private static int Dx811Install() {
            try {
                Dx811.Install();
                return 0;
            }
            catch (Exception ex) {
                Popup.Error(ex.Message);
                return 1;
            }
        }

        private static int Dx811Uninstall() {
            try {
                Dx811.Uninstall();
                return 0;
            }
            catch (Exception ex) {
                Popup.Error(ex.Message);
                return 1;
            }
        }
    }
}
