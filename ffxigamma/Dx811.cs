/*
 * Copyright (c) 2026 ffxiun0
 * https://opensource.org/licenses/MIT
 */
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;

namespace ffxigamma {
    internal static class Dx811 {
        private const string dllFileName = "d3d8.dll";
        private const string appDirName = "dx811";
        private const string configFileName = "dx811.ini";

        public static bool IsInstalled() {
            var dir = FFXI.GetRootDir();
            if (dir == null) return false;

            return IsDx811(Path.Combine(dir, dllFileName));
        }

        private static bool IsDx811(string path) {
            if (path == null) return false;
            if (!File.Exists(path)) return false;

            var fvi = FileVersionInfo.GetVersionInfo(path);
            return fvi.ProductName == "dx811";
        }

        public static void Install() {
            var thisExe = NativeMethods.GetModuleFileName();
            var srcDir = Path.GetDirectoryName(thisExe);
            var src = Path.Combine(srcDir, dllFileName);
            if (!IsDx811(src))
                throw new Dx811Exception($"DX811 のファイルがありません。");

            var destDir = FFXI.GetRootDir();
            if (destDir == null)
                throw new Dx811Exception($"FFXI がインストールされていません。");
            var dest = Path.Combine(destDir, dllFileName);

            File.Copy(src, dest, true);
        }

        public static void Uninstall() {
            var dir = FFXI.GetRootDir();
            if (dir == null)
                throw new Dx811Exception($"FFXI がインストールされていません。");

            var path = Path.Combine(dir, dllFileName);
            if (!File.Exists(path))
                throw new Dx811Exception($"DX811 のファイルがありません。");

            File.Delete(path);
        }

        public static Dx811Config LoadConfig() {
            var path = GetCurrentConfigPath();
            return new Dx811Config(path);
        }

        public static void SaveConfig(Dx811Config config) {
            DirEx.InitAppDir(appDirName);
            var path = GetUserConfigPath();
            config.Save(path);
        }

        private static string GetCurrentConfigPath() {
            if (IsExistsFFXIRootConfig())
                return GetFFXIRootConfigPath();
            else
                return GetUserConfigPath();
        }

        private static string GetUserConfigPath() {
            var dir = DirEx.GetAppDir(appDirName);
            return Path.Combine(dir, configFileName);
        }

        private static string GetFFXIRootConfigPath() {
            var dir = FFXI.GetRootDir();
            if (dir == null)
                return null;

            return Path.Combine(dir, configFileName);
        }

        public static bool IsExistsFFXIRootConfig() {
            var path = GetFFXIRootConfigPath();
            if (path == null)
                return false;

            return File.Exists(path);
        }
    }

    internal class Dx811Config {
        private static readonly Encoding utf8NoBom = new UTF8Encoding(false, true);
        private const double defaultGammaExponent = 2.2 / 1.8;

        private readonly IniFile iniFile;

        public Dx811Config() {
            iniFile = new IniFile();
        }

        public Dx811Config(string path) {
            iniFile = new IniFile(path, utf8NoBom);
        }

        public void Save(string path) {
            iniFile.Save(path, utf8NoBom, setOwnerToCurrentUser: true);
        }

        public bool GammaEnabled {
            get => GetBool("Gamma", "Enabled", true);
            set => SetBool("Gamma", "Enabled", value);
        }

        public double GammaExponent {
            get => GetDouble("Gamma", "Exponent", defaultGammaExponent);
            set => SetDouble("Gamma", "Exponent", value);
        }

        public bool LoggingEnabled {
            get => GetBool("Logging", "Enabled", false);
            set => SetBool("Logging", "Enabled", value);
        }

        public bool DelayedReadback {
            get => GetBool("Performance", "DelayedReadback", true);
            set => SetBool("Performance", "DelayedReadback", value);
        }

        public bool GpuTiming {
            get => GetBool("Performance", "GpuTiming", false);
            set => SetBool("Performance", "GpuTiming", value);
        }

        public bool ShaderCache {
            get => GetBool("Performance", "ShaderCache", true);
            set => SetBool("Performance", "ShaderCache", value);
        }

        public void Reset() {
            GammaEnabled = true;
            GammaExponent = defaultGammaExponent;
            LoggingEnabled = false;
            DelayedReadback = true;
            GpuTiming = false;
            ShaderCache = true;
        }

        private bool GetBool(string section, string key, bool defalutValue) {
            var s = iniFile.Get(section, key, null);
            if (s == null)
                return defalutValue;

            return s != "0";
        }

        private void SetBool(string section, string key, bool newValue) {
            iniFile.Set(section, key, newValue ? "1" : "0");
        }

        private double GetDouble(string section, string key, double defalutValue) {
            var s = iniFile.Get(section, key, null);
            if (s == null)
                return defalutValue;

            try {
                return double.Parse(s, CultureInfo.InvariantCulture);
            }
            catch (FormatException) {
                return defalutValue;
            }
        }

        private void SetDouble(string section, string key, double newValue) {
            var fvalue = newValue.ToString("G17", CultureInfo.InvariantCulture);
            iniFile.Set(section, key, fvalue);
        }
    }

    [Serializable]
    public class Dx811Exception : Exception {
        public Dx811Exception() { }
        public Dx811Exception(string message)
            : base(message) { }
        public Dx811Exception(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
