/*
 * Copyright (c) 2015 ffxiun0
 * https://opensource.org/licenses/MIT
 */
using Microsoft.Win32;
using System.Diagnostics;
using System.IO;

namespace ffxigamma {
    class FFXI {
        private const string KeyFFXI = @"SOFTWARE\PlayOnline\Square\FinalFantasyXI";
        private const string KeyInst = @"SOFTWARE\PlayOnline\InstallFolder";

        private static object GetRegistryValue(string key, string name, object defaultValue) {
            using (var baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32))
            using (var subKey = baseKey.OpenSubKey(key, false)) {
                if (subKey == null) return defaultValue;

                return subKey.GetValue(name, defaultValue);
            }
        }

        public static bool IsFullScreenMode() {
            var value = (int)GetRegistryValue(KeyFFXI, "0034", -1);
            return value == 0;
        }

        public static bool IsRunning() {
            var procs = Process.GetProcessesByName("pol");
            return procs.Length > 0;
        }

        public static string GetRootDir() {
            return (string)GetRegistryValue(KeyInst, "0001", null);
        }

        private static string GetProgramPath() {
            var path = GetRootDir();
            if (path == null) return null;

            return Path.Combine(path, "polboot.exe");
        }

        public static StartResult Start() {
            if (FFXI.IsRunning()) return StartResult.Success;

            var path = FFXI.GetProgramPath();
            if (path == null) return StartResult.Failure;

            return ProcessEx.Start(path);
        }
    }
}
