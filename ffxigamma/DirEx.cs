/*
 * Copyright (c) 2026 ffxiun0
 * https://opensource.org/licenses/MIT
 */
using System;
using System.IO;
using System.Security.Principal;

namespace ffxigamma {
    internal static class DirEx {
        public static string GetAppDir(string appDirName) {
            var appdataDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return Path.Combine(appdataDir, appDirName);
        }

        public static void InitAppDir(string appDirName) {
            var path = GetAppDir(appDirName);
            if (Directory.Exists(path)) return;

            Directory.CreateDirectory(path);
            SetOwnerToCurrentUser(path);
        }

        public static void SetOwnerToCurrentUser(string path) {
            var di = new DirectoryInfo(path);
            var sec = di.GetAccessControl();
            sec.SetOwner(WindowsIdentity.GetCurrent().User);
            di.SetAccessControl(sec);
        }
    }

    internal static class FileEx {
        public static void SetOwnerToCurrentUser(string path) {
            var fi = new FileInfo(path);
            var sec = fi.GetAccessControl();
            sec.SetOwner(WindowsIdentity.GetCurrent().User);
            fi.SetAccessControl(sec);
        }
    }
}
