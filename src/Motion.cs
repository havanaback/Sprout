using System;
using System.IO;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Runtime.InteropServices;
partial class Pet
{
    readonly Grid stage = new Grid();
    readonly ScaleTransform breath = new ScaleTransform();
    readonly RotateTransform tilt = new RotateTransform();
    readonly TranslateTransform bob = new TranslateTransform();
    readonly DispatcherTimer motion = new DispatcherTimer();
    bool hot;
    double jump;
    IntPtr hwnd;
    [DllImport("user32.dll")]
    static extern bool RegisterHotKey(IntPtr h, int id, uint mods, uint vk);
    [DllImport("user32.dll")]
    static extern bool UnregisterHotKey(IntPtr h, int id);
    readonly List<Window> concealed = new List<Window>();
    DateTime hiddenSince;
    void Conceal()
    {
        hiddenSince=DateTime.UtcNow;
        HideTools();
        concealed.Clear();
        foreach (Window w in OwnedWindows)
            if (w.IsVisible)
                concealed.Add(w);
        foreach (var w in concealed)
            w.Hide();
        Hide();
        timer.Stop();
        motion.Stop();
    }
    void Reveal()
    {
        if(asking>=0)hideAt+=DateTime.UtcNow-hiddenSince;
        Show();
        foreach (var w in concealed)
            if (System.Linq.Enumerable.Contains(System.Linq.Enumerable.Cast<Window>(OwnedWindows), w))
                w.Show();
        concealed.Clear();
        timer.Start();
        motion.Start();
    }
    IntPtr HotMessage(IntPtr h, int msg, IntPtr wp, IntPtr lp, ref bool handled)
    {
        if (msg == 0x312 && wp.ToInt32() == 817)
        {
            handled = true;
            if (IsVisible)
            {
                ContextMenu.IsOpen = false;
                Conceal();
            }
            else
                Reveal();
        }
        return IntPtr.Zero;
    }
    void SetupPlus(ContextMenu menu)
    {
        LifeMenus(menu);
        menu.Items.Add(new Separator());
        SourceInitialized += delegate
        {
            hwnd = new WindowInteropHelper(this).Handle;
            HwndSource.FromHwnd(hwnd).AddHook(HotMessage);
            hot = RegisterHotKey(hwnd, 817, 0x4003, 0x48);
        };
        Closed += delegate
        {
            if (hot)
                UnregisterHotKey(hwnd, 817);
            motion.Stop();
            timer.Stop();
            Commit();
        };
    }
    void StartMotion()
    {
        var group = new TransformGroup();
        group.Children.Add(breath);
        group.Children.Add(tilt);
        group.Children.Add(bob);
        stage.RenderTransformOrigin = new Point(.5, .84);
        stage.RenderTransform = group;
        motion.Interval = TimeSpan.FromMilliseconds(60);
        motion.Tick += delegate
        {
            MovePet();
        };
        motion.Start();
    }
    void MovePet()
    {
        if(recorded){tilt.Angle=bob.Y=0;breath.ScaleX=breath.ScaleY=1;return;}
        if(Roaming){
            tilt.Angle=bob.Y=0;breath.ScaleX=breath.ScaleY=1;
            WalkStep();
            return;
        }
        double t = Math.Sin(Environment.TickCount * .003);
        breath.ScaleX = delays.Count == 1 ? 1 - .018 * t : 1;
        breath.ScaleY = delays.Count == 1 ? 1 + .03 * t : 1;
        tilt.Angle = delays.Count == 1 ? (IsMouseOver ? 6 : 1.8 * t) : 0;
        bob.Y = size * (.023 * t - .33 * Math.Sin(Math.PI * jump));
        jump = Math.Max(0, jump - .065);
    }
    void SplitSheet(BitmapSource b, List<BitmapSource>[] r, int count)
    {
        BitmapSource p =
            b.Format == PixelFormats.Pbgra32 ? b : new FormatConvertedBitmap(b, PixelFormats.Pbgra32, null, 0);
        // Average 2x2 premultiplied samples for the normal 96px display. Keep original pixels when enlarged.
        bool small = size <= 136 && count!=12;
        int w = small ? 96 : 192, h = small ? 104 : 208;
        byte[] src = new byte[192 * 208 * 4], dst = small ? new byte[w * h * 4] : src;
        for (int y = 0; y < count; y++)
            for (int x = 0; x < 8; x++)
            {
                p.CopyPixels(new Int32Rect(x * 192, y * 208, 192, 208), src, 768, 0);
                int seen = 0;
                for (int i = 3; i < src.Length && seen <= 100; i += 4)
                    if (src[i] > 32)
                        seen++;
                if (seen <= 100)
                    continue;
                if (small)
                    for (int j = 0; j < h; j++)
                        for (int i = 0; i < w; i++)
                            for (int c = 0; c < 4; c++)
                            {
                                int at = j * 1536 + i * 8 + c;
                                dst[(j * w + i) * 4 + c] =
                                    (byte)((src[at] + src[at + 4] + src[at + 768] + src[at + 772] + 2) >> 2);
                            }
                var bm = BitmapSource.Create(w, h, 96, 96, PixelFormats.Pbgra32, null, dst, w * 4);
                bm.Freeze();
                r[y].Add(bm);
            }
    }
    bool cleanup;
    void ReleaseSheet()
    {
        if (cleanup)
            return;
        cleanup = true;
        Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(() =>
                                                                              {
                                                                                  cleanup = false;
                                                                                  GC.Collect();
                                                                              }));
    }
}
