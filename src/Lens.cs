using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Animation;
using D = System.Drawing;
partial class Pet
{
    static bool liquid = true;
    void GlassMenu(ContextMenu menu)
    {
        string file = Config("glass-off");
        liquid = !File.Exists(file);
        var item = new MenuItem { Header = "液态玻璃", IsCheckable = true, IsChecked = liquid,
                                  ToolTip = "打开胶囊时在本机读取其下方背景，用于折射显示" };
        item.Click += delegate
        {
            try
            {
                if (item.IsChecked)
                    File.Delete(file);
                else
                    File.WriteAllText(file, "0");
                liquid = item.IsChecked;
                if (!liquid)
                    foreach (Window w in OwnedWindows)
                        if (w.Content is Lens)
                            ((Lens)w.Content).Forget();
            }
            catch (IOException)
            {
                item.IsChecked = liquid;
            }
            catch (UnauthorizedAccessException)
            {
                item.IsChecked = liquid;
            }
        };
        menu.Items.Add(item);
    }
    sealed class Lens : Border
    {
        public bool Ready
        {
            get {
                return image != null;
            }
        }
        BitmapSource image;
        Point pointer, origin;
        DateTime start;
        readonly System.Windows.Threading.DispatcherTimer wave =
            new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(17) };
        bool used;
        public Lens()
        {
            MouseMove += delegate(object s, System.Windows.Input.MouseEventArgs e)
            {
                pointer = e.GetPosition(this);
                InvalidateVisual();
            };
            MouseLeave += delegate
            {
                InvalidateVisual();
            };
            PreviewMouseLeftButtonDown += delegate(object s, System.Windows.Input.MouseButtonEventArgs e)
            {
                origin = e.GetPosition(this);
                start = DateTime.UtcNow;
                wave.Start();
                InvalidateVisual();
            };
            wave.Tick += delegate
            {
                if ((DateTime.UtcNow - start).TotalSeconds > .46)
                    wave.Stop();
                InvalidateVisual();
            };
            Unloaded += delegate
            {
                wave.Stop();
                image = null;
            };
        }
        public void Sample(Window w)
        {
            if (!liquid || used || w.ActualHeight < 65 || !ClearGlass())
                return;
            var source = PresentationSource.FromVisual(w);
            if (source == null)
                return;
            var dpi = source.CompositionTarget.TransformToDevice;
            int x = (int)Math.Round((w.Left + 20) * dpi.M11), y = (int)Math.Round((w.Top + 20) * dpi.M22);
            int width = (int)Math.Round((w.ActualWidth - 40) * dpi.M11),
                height = (int)Math.Round((w.ActualHeight - 40) * dpi.M22);
            if (width < 20 || height < 10 || width * height > 1400000)
                return;
            used = true;
            try
            {
                using (var bmp = new D.Bitmap(width, height, D.Imaging.PixelFormat.Format32bppRgb))
                {
                    using (var g = D.Graphics.FromImage(bmp)) g.CopyFromScreen(x, y, 0, 0, bmp.Size);
                    var data = bmp.LockBits(new D.Rectangle(0, 0, width, height), D.Imaging.ImageLockMode.ReadOnly,
                                            bmp.PixelFormat);
                    var raw = new byte[width * height * 4];
                    try
                    {
                        System.Runtime.InteropServices.Marshal.Copy(data.Scan0, raw, 0, raw.Length);
                    }
                    finally
                    {
                        bmp.UnlockBits(data);
                    }
                    image = Refract(raw, width, height, dpi.M11, CornerRadius.TopLeft);
                }
                InvalidateVisual();
            }
            catch (System.ComponentModel.Win32Exception)
            {
            }
            catch (ArgumentException)
            {
            }
            catch (System.Runtime.InteropServices.ExternalException)
            {
            }
        }
        public void Forget()
        {
            image = null;
            InvalidateVisual();
        }
        internal static BitmapSource Refract(byte[] raw, int w, int h, double dpi, double radius)
        {
            var buf = new byte[raw.Length];
            var pixels = new byte[raw.Length];
            int blur = Math.Max(2, (int)(dpi * 3));
            for (int pass = 0; pass < 2; pass++)
            {
                int lines = pass == 0 ? h : w, n = pass == 0 ? w : h, step = pass == 0 ? 4 : 4 * w;
                var a = pass == 0 ? raw : buf;
                var b = pass == 0 ? buf : raw;
                for (int j = 0; j < lines; j++)
                    for (int c = 0; c < 3; c++)
                    {
                        int k = (pass == 0 ? j * w * 4 : j * 4) + c, sum = 0;
                        for (int i = -blur; i <= blur; i++)
                            sum += a[k + Math.Max(0, Math.Min(i, n - 1)) * step];
                        for (int i = 0; i < n; i++)
                        {
                            b[k + i * step] = (byte)(sum / (2 * blur + 1));
                            sum += a[k + Math.Min(n - 1, i + blur + 1) * step] - a[k + Math.Max(0, i - blur) * step];
                        }
                    }
            }
            double r = Math.Min(radius * dpi, Math.Min(w, h) * .5);
            for (int j = 0; j < h; j++)
                for (int i = 0; i < w; i++)
                {
                    double x = i + .5 - w * .5, y = j + .5 - h * .5;
                    double dx = Math.Sign(x) * Math.Max(0, Math.Abs(x) - w * .5 + r),
                           dy = Math.Sign(y) * Math.Max(0, Math.Abs(y) - h * .5 + r);
                    double len = Math.Sqrt(dx * dx + dy * dy), edge = Math.Max(0, 1 - (r - len) / (10 * dpi));
                    double offset = 11 * dpi * edge * edge / Math.Max(1, len);
                    int u = Math.Max(0, Math.Min(w - 1, (int)(i - dx * offset + .5))),
                        v = Math.Max(0, Math.Min(h - 1, (int)(j - dy * offset + .5)));
                    int from = 4 * (v * w + u), to = 4 * (j * w + i);
                    double light = (dx * .62 + dy * .78) / Math.Max(1, len);
                    double shine = edge * edge * (105 * Math.Pow(Math.Abs(light), 5) - 26);
                    for (int c = 0; c < 3; c++)
                        pixels[to + c] = (byte)Math.Max(0, Math.Min(255, raw[from + c] * .59 + 99 - c * 2 + shine));
                    pixels[to + 3] = 255;
                }
            var result = BitmapSource.Create(w, h, 96, 96, PixelFormats.Bgra32, null, pixels, w * 4);
            result.Freeze();
            return result;
        }
        protected override void OnRender(DrawingContext dc)
        {
            if (image == null)
            {
                base.OnRender(dc);
                return;
            }
            var rect = new Rect(0, 0, ActualWidth, ActualHeight);
            double r = CornerRadius.TopLeft;
            var geom = new RectangleGeometry(rect, r, r);
            dc.PushClip(geom);
            dc.PushOpacity(.81);
            dc.DrawImage(image, rect);
            dc.Pop();
            var wash =
                new LinearGradientBrush(Color.FromArgb(110, 255, 255, 255), Color.FromArgb(42, 222, 235, 255), 90);
            wash.GradientStops.Add(new GradientStop(Color.FromArgb(50, 255, 255, 255), .52));
            dc.DrawRectangle(wash, null, rect);
            if (IsMouseOver)
            {
                var glint = new RadialGradientBrush(Color.FromArgb(140, 255, 255, 255), Colors.Transparent);
                dc.DrawEllipse(glint, null, pointer, 68, 44);
            }
            if (wave.IsEnabled)
            {
                double t = Math.Min(1, (DateTime.UtcNow - start).TotalSeconds / .46), s = 90 * (1 - Math.Pow(1 - t, 2));
                dc.DrawEllipse(
                    null, new Pen(new SolidColorBrush(Color.FromArgb((byte)(165 * (1 - t)), 255, 255, 255)), 4 + 6 * t),
                    origin, s, s);
            }
            dc.Pop();
            var edge = new LinearGradientBrush(Colors.White, Color.FromArgb(220, 255, 255, 255), 64);
            edge.GradientStops.Add(new GradientStop(Color.FromArgb(60, 255, 255, 255), .52));
            dc.DrawRoundedRectangle(null, new Pen(edge, 1.35), new Rect(.7, .7, ActualWidth - 1.4, ActualHeight - 1.4),
                                    r, r);
        }
    }
    static void Elastic(Button btn)
    {
        var zoom = new ScaleTransform();
        var pull = new TranslateTransform();
        var transforms = new TransformGroup();
        transforms.Children.Add(zoom);
        transforms.Children.Add(pull);
        btn.RenderTransformOrigin = new Point(.5, .5);
        btn.RenderTransform = transforms;
        Action<double> move = delegate(double target)
        {
            var a = new DoubleAnimation(target, TimeSpan.FromMilliseconds(210)) {
                EasingFunction = new BackEase { Amplitude = .36, EasingMode = EasingMode.EaseOut }
            };
            zoom.BeginAnimation(ScaleTransform.ScaleXProperty, a);
            zoom.BeginAnimation(ScaleTransform.ScaleYProperty, a);
        };
        btn.MouseEnter += delegate
        {
            move(1.07);
        };
        btn.MouseLeave += delegate
        {
            move(1);
        };
        btn.PreviewMouseLeftButtonDown += delegate
        {
            move(1.14);
        };
        btn.MouseMove += delegate(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (!btn.IsPressed)
                return;
            var point = e.GetPosition(btn);
            pull.X = 6 * Math.Tanh((point.X - btn.ActualWidth / 2) / 24);
            pull.Y = 4 * Math.Tanh((point.Y - btn.ActualHeight / 2) / 18);
        };
        btn.LostMouseCapture += delegate
        {
            pull.X = pull.Y = 0;
            move(btn.IsMouseOver ? 1.07 : 1);
        };
    }
}
