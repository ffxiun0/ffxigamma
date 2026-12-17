/*
 * Copyright (c) 2015 ffxiun0
 * https://opensource.org/licenses/MIT
 */
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ffxigamma {
    public class Window {
        private IntPtr hWnd;

        public Window(IntPtr hWnd) {
            this.hWnd = hWnd;
        }

        public IntPtr Handle {
            get {
                return hWnd;
            }
        }

        public string GetWindowText() {
            return NativeMethods.GetWindowText(hWnd);
        }

        public string GetClassName() {
            return NativeMethods.GetClassName(hWnd);
        }

        public Rectangle GetWindowRect() {
            return NativeMethods.GetWindowRect(hWnd);
        }

        public Rectangle GetClientRect() {
            return NativeMethods.GetClientRect(hWnd);
        }

        public bool SetPosition(int x, int y) {
            return NativeMethods.SetWindowPos(hWnd, IntPtr.Zero, x, y, 0, 0, NativeMethods.SWP_NOSIZE);
        }

        public bool SetPosition(int x, int y, int w, int h) {
            return NativeMethods.SetWindowPos(hWnd, IntPtr.Zero, x, y, w, h, 0);
        }

        public bool IsIconic() {
            return NativeMethods.IsIconic(hWnd);
        }

        public bool IsZoomed() {
            return NativeMethods.IsZoomed(hWnd);
        }

        public bool IsVisible() {
            return NativeMethods.IsWindowVisible(hWnd);
        }

        public bool IsForeground() {
            var fg = GetForegroundWindow();
            if (fg == null) return false;

            return fg.Handle == Handle;
        }

        public bool IsExplorer() {
            var name = GetClassName();
            return name == "CabinetWClass" || name == "ExploreWClass";
        }

        public int GetProcessId() {
            uint pid;
            NativeMethods.GetWindowThreadProcessId(hWnd, out pid);
            return (int)pid;
        }

        public static Window FindWindow(string className, string windowName) {
            var hWnd = NativeMethods.FindWindow(className, windowName);
            if (hWnd == IntPtr.Zero) return null;
            return new Window(hWnd);
        }

        public static IEnumerable<Window> EnumWindows() {
            var result = new List<Window>();

            NativeMethods.EnumWindows((hWnd, lParam) => {
                result.Add(new Window(hWnd));
                return true;
            }, IntPtr.Zero);

            return result;
        }

        public static Window GetForegroundWindow() {
            IntPtr hWnd = NativeMethods.GetForegroundWindow();
            if (hWnd == IntPtr.Zero) return null;
            return new Window(hWnd);
        }
    }
}
