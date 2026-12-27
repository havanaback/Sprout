using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

partial class Pet
{
    const int MaxBond = 1000;
    const double BarSpace = 20;
    double baseSize = 128;
    double edgeL = .13, edgeR = .87, head = .1;
    readonly Border bondBar = new Border();
    readonly Border meter = new Border();
    readonly Border fill = new Border();
    readonly TextBlock scoreText = new TextBlock();
    void SetupBond()
    {
        var root = new Grid();
        stage.VerticalAlignment = VerticalAlignment.Bottom;
        root.Children.Add(stage);
        var panel =
            new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        var rose = new SolidColorBrush(Color.FromRgb(221, 66, 108));
        panel.Children.Add(new TextBlock { Text = "♥", Foreground = rose, FontSize = 12,
                                           Margin = new Thickness(0, 0, 4, 0),
                                           VerticalAlignment = VerticalAlignment.Center });
        meter.Background = new SolidColorBrush(Color.FromRgb(235, 227, 233));
        meter.Height = 5;
        meter.CornerRadius = fill.CornerRadius = new CornerRadius(3);
        fill.Background = rose;
        fill.HorizontalAlignment = HorizontalAlignment.Left;
        meter.Child = fill;
        panel.Children.Add(meter);
        scoreText.FontSize = 10;
        scoreText.Foreground = Charcoal;
        scoreText.Margin = new Thickness(5, 0, 0, 0);
        scoreText.VerticalAlignment = VerticalAlignment.Center;
        panel.Children.Add(scoreText);
        bondBar.Child = panel;
        bondBar.VerticalAlignment = VerticalAlignment.Top;
        bondBar.HorizontalAlignment = HorizontalAlignment.Center;
        bondBar.Background = new SolidColorBrush(Color.FromArgb(241, 255, 255, 255));
        bondBar.CornerRadius = new CornerRadius(10);
        bondBar.BorderThickness = new Thickness(1);
        bondBar.BorderBrush = new SolidColorBrush(Color.FromArgb(40, 54, 44, 58));
        bondBar.Height = 19;
        bondBar.Padding = new Thickness(6, 0, 6, 0);
        bondBar.IsHitTestVisible = false;
        bondBar.Visibility = Visibility.Collapsed;
        stage.MouseEnter += delegate { bondBar.Visibility = Visibility.Visible; };
        stage.MouseLeave += delegate { bondBar.Visibility = Visibility.Collapsed; };
        root.Children.Add(bondBar);
        Content = root;
    }
    void UpdateBond()
    {
        stage.Width = stage.Height = size;
        meter.Width = Math.Max(19, Math.Min(60, size - 76));
        fill.Width = meter.Width * affection / MaxBond;
        scoreText.Text = affection.ToString();
        scoreText.Visibility = size < 84 ? Visibility.Collapsed : Visibility.Visible;
        bondBar.Margin = new Thickness(0, Math.Max(0, head * size - 6), 0, 0);
    }
    int ChangeBond(int delta)
    {
        int before = affection;
        affection = Math.Min(MaxBond, Math.Max(0, before + delta));
        if (affection != before)
        {
            double center = Left + Width / 2, bottom = Top + Height;
            Resize(baseSize);
            var a = SystemParameters.WorkArea;
            Left = Limit(center - Width / 2, a.Left, a.Right - Width);
            Top = Limit(bottom - Height, a.Top, a.Bottom - Height);
            Save();
        }
        return affection - before;
    }
    // Use a stable idle silhouette so speech does not jitter with every frame.
    void MeasurePet(BitmapSource frame)
    {
        int w = frame.PixelWidth, h = frame.PixelHeight;
        byte[] pixels = new byte[w * h * 4];
        frame.CopyPixels(pixels, w * 4, 0);
        int l = w, r = -1, t = h;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                if (pixels[(y * w + x) * 4 + 3] < 48)
                    continue;
                t = Math.Min(t, y);
                if (y < h * .25 || y > h * .75)
                    continue;
                l = Math.Min(l, x);
                r = Math.Max(r, x);
            }
        double scale = .85 / Math.Max(w, h);
        edgeL = r < l ? .13 : .5 + (l - w * .5) * scale;
        edgeR = r < l ? .87 : .5 + (r + 1 - w * .5) * scale;
        head = t == h ? .1 : Math.Min(.22, .5 + (t - h * .5) * scale);
        UpdateBond();
        if (repositionStatus != null)
            repositionStatus();
    }
    Rect VisiblePet()
    {
        return new Rect(Left + size * edgeL, Top + BarSpace, size * (edgeR - edgeL), size);
    }
}
