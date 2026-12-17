/*
 * Copyright (c) 2026 ffxiun0
 * https://opensource.org/licenses/MIT
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using wgcdotnet;

namespace ffxigamma {
    interface ICaptureSession : IDisposable {
        Bitmap Capture(Window wnd);
        void Purge();
    }

    sealed class BitBltCapture : ICaptureSession {
        public void Dispose() { }
        public void Purge() { }

        public Bitmap Capture(Window wnd) {
            if (wnd == null)
                throw new CaptureException("ウィンドウが取得できません");
            if (wnd.Handle == IntPtr.Zero)
                throw new CaptureException("ウィンドウハンドルが不正です");
            if (wnd.IsIconic())
                throw new CaptureException("ウィンドウが最小化されています");

            var rect = GetRealResolutionClientRect(wnd);
            var bmp = CreateRealResolutionBitmap(wnd, rect);

            using (var gBmp = Graphics.FromImage(bmp))
            using (var gWnd = Graphics.FromHwnd(wnd.Handle)) {
                NativeMethods.BitBlt(gBmp, rect, gWnd, Point.Empty, NativeMethods.SRCCOPY);
            }

            return bmp;
        }

        private static Bitmap CreateRealResolutionBitmap(Window wnd, Rectangle rect) {
            var bmp = new Bitmap(rect.Width, rect.Height, PixelFormat.Format24bppRgb);

            var scale = GetCompatibilityScreenScaling(wnd);
            var dpiX = bmp.HorizontalResolution / scale.X;
            var dpiY = bmp.VerticalResolution / scale.Y;
            bmp.SetResolution(dpiX, dpiY);

            return bmp;
        }

        private static Rectangle GetRealResolutionClientRect(Window wnd) {
            var rect = wnd.GetClientRect();
            var scale = GetCompatibilityScreenScaling(wnd);

            var width = (int)Math.Floor(rect.Width / scale.X + 0.5);
            var height = (int)Math.Floor(rect.Height / scale.Y + 0.5);

            return new Rectangle(0, 0, width, height);
        }

        private static PointF GetCompatibilityScreenScaling(Window wnd) {
            var win = wnd.GetWindowRect();
            var dev = GetDeviceRect(wnd);

            if (dev.IsEmpty)
                return new PointF(1, 1);

            var scaleX = (float)win.Width / dev.Width;
            var scaleY = (float)win.Height / dev.Height;

            return new PointF(scaleX, scaleY);
        }

        private static Rectangle GetDeviceRect(Window wnd) {
            using (var g = Graphics.FromHwnd(wnd.Handle))
            using (var hdc = g.GetHdcSafe()) {
                var hbmp = NativeMethods.GetCurrentObject(hdc, NativeMethods.OBJ_BITMAP);
                if (hbmp == IntPtr.Zero)
                    return Rectangle.Empty;

                var sbmp = new NativeMethods.BITMAP();
                if (NativeMethods.GetObject(hbmp, Marshal.SizeOf(sbmp), ref sbmp) == 0)
                    return Rectangle.Empty;

                return new Rectangle(0, 0, sbmp.bmWidth, sbmp.bmHeight);
            }
        }
    }

    sealed class WgcCapture : ICaptureSession {
        private readonly WgcSessionPool sessionPool;

        public WgcCapture(TimeSpan idleTimeout) {
            sessionPool = new WgcSessionPool(idleTimeout);
        }

        public void Dispose() {
            sessionPool.Dispose();
        }

        public static Task<WgcStatus> WarmUpAsync() {
            return Wgc.WarmUpAsync();
        }

        public Bitmap Capture(Window wnd) {
            if (wnd == null)
                throw new CaptureException("ウィンドウが取得できません");
            if (wnd.Handle == IntPtr.Zero)
                throw new CaptureException("ウィンドウハンドルが不正です");

            try {
                using (var img = sessionPool.Capture(wnd.Handle, WgcRegion.Client, WgcFormat.Bgra8)) {
                    return ToBitmap(img);
                }
            }
            catch (WgcException ex) {
                throw new CaptureException(ex.Status.ToMessage(), ex);
            }
        }

        private static Bitmap ToBitmap(WgcImage img) {
            var w = img.Width;
            var h = img.Height;
            var bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb);
            try {
                var data = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, bmp.PixelFormat);
                try {
                    img.CopyTo(data.Scan0, data.Stride, data.Stride * h);
                }
                finally {
                    bmp.UnlockBits(data);
                }
                return bmp;
            }
            catch {
                bmp.Dispose();
                throw;
            }
        }

        public void Purge() {
            sessionPool.Purge();
        }
    }

    [Serializable]
    public class CaptureException : Exception {
        public CaptureException() { }
        public CaptureException(string message)
            : base("キャプチャエラー: " + message) { }
        public CaptureException(string message, Exception innerException)
            : base("キャプチャエラー: " + message, innerException) { }
    }

    public static class WgcStatusExtensions {
        public static string ToMessage(this WgcStatus status) {
            if (messages.TryGetValue(status, out var message))
                return message;
            else
                return $"不明なステータスです ({(uint)status})";
        }

        private static readonly Dictionary<WgcStatus, string> messages = new Dictionary<WgcStatus, string> {
            [WgcStatus.Ok] = "成功",
            [WgcStatus.InvalidArgument] = "引数が不正です",
            [WgcStatus.NotSupported] = "この環境では利用できません",
            [WgcStatus.InvalidWindow] = "キャプチャできないウィンドウです",
            [WgcStatus.WindowClosed] = "ウィンドウが閉じられました",
            [WgcStatus.Minimized] = "ウィンドウが最小化されています",
            [WgcStatus.NoFrame] = "フレームが届きません",
            [WgcStatus.Timeout] = "新しいフレームが届きません (タイムアウト)",
            [WgcStatus.EmptyRegion] = "キャプチャ領域が空です",
            [WgcStatus.BufferTooSmall] = "バッファが小さすぎます",
            [WgcStatus.OutOfMemory] = "メモリが不足しています",
            [WgcStatus.DeviceLost] = "GPU デバイスが失われました",
            [WgcStatus.Error] = "エラーが発生しました",
        };
    }
}
