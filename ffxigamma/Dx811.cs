/*
 * Copyright (c) 2026 ffxiun0
 * https://opensource.org/licenses/MIT
 */
using System;
using System.Diagnostics;
using System.IO;

namespace ffxigamma {
    internal class Dx811 {
        private const string dllFileName = "d3d8.dll";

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
