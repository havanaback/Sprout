using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
[assembly:System.Reflection.AssemblyVersion("1.3.2.0")]
partial class Pet
{
    readonly DispatcherTimer alarm = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
    DateTime due;
    int minutes;
    string message;
    Window notice, editor;
    string AlarmFile
    {
        get {
            return Path.Combine(dir, "Config", "reminder.txt");
        }
    }
    static readonly Brush Charcoal = new SolidColorBrush(Color.FromRgb(46, 47, 51));
    static readonly Brush Ink = new SolidColorBrush(Color.FromRgb(32, 33, 36));

    void SetupAlarm(ContextMenu menu)
    {
        try
        {
            var lines = File.ReadAllLines(AlarmFile);
            int n = int.Parse(lines[0]);
            if (n > 0 && n <= 525600 && !string.IsNullOrWhiteSpace(lines[2]))
            {
                due = new DateTime(long.Parse(lines[1]), DateTimeKind.Utc);
                minutes = n;
                message = lines[2];
            }
        }
        catch (IOException)
        {
        }
        catch (FormatException)
        {
        }
        catch (OverflowException)
        {
        }
        catch (IndexOutOfRangeException)
        {
        }
        catch (ArgumentOutOfRangeException)
        {
        }
        var settings = Item("设置提醒…", EditAlarm);
        var stop = Item("停止循环提醒", StopAlarm);
        menu.Items.Add(settings);
        menu.Items.Add(stop);
        menu.Items.Add(new Separator());
        menu.Opened += delegate
        {
            settings.Header = minutes == 0     ? "设置提醒…"
                              : notice != null ? "提醒待确认"
                                               : "修改提醒 · " + due.ToLocalTime().ToString("MM/dd HH:mm");
            settings.ToolTip = minutes == 0 ? null : message;
            stop.Visibility = minutes == 0 ? Visibility.Collapsed : Visibility.Visible;
        };
        alarm.Tick += delegate
        {
            CheckAlarm(DateTime.UtcNow);
        };
        Loaded += delegate
        {
            alarm.Start();
        };
        Closed += delegate
        {
            alarm.Stop();
        };
    }
    bool SetAlarm(string text, int n, DateTime start)
    {
        var next = start.AddMinutes(n);
        try
        {
            if (n == 0)
                File.Delete(AlarmFile);
            else
                File.WriteAllLines(AlarmFile, new[] { n.ToString(), next.Ticks.ToString(), text });
        }
        catch (Exception ex)
        {
            MessageBox.Show("无法保存提醒，请检查 Config 目录。" + ex.Message);
            return false;
        }
        message = text;
        minutes = n;
        due = next;
        if (notice != null)
        {
            var w = notice;
            notice = null;
            w.Close();
        }
        return true;
    }
    void StopAlarm()
    {
        SetAlarm("", 0, DateTime.UtcNow);
    }
    static TextBlock Caption(string s, int font = 13)
    {
        return new TextBlock { Text = s,
                               FontSize = font,
                               Foreground = Ink,
                               TextWrapping = TextWrapping.Wrap,
                               Margin = new Thickness(0, 4, 0, 8),
                               FontWeight = font > 15 ? FontWeights.SemiBold : FontWeights.Normal };
    }
    static Button Choice(string label, Action click, bool primary = false)
    {
        var btn = new Button { Content = label,
                               Background = primary ? Charcoal : Brushes.White,
                               Foreground = primary ? Brushes.White : Ink,
                               BorderBrush = primary ? Charcoal : Brushes.LightGray,
                               Padding = new Thickness(12, 6, 12, 6),
                               FontSize = 13,
                               Margin = new Thickness(0, 3, 6, 3),
                               Cursor = System.Windows.Input.Cursors.Hand };
        Round(btn);
        if (!primary)
            btn.Background = Mist;
        btn.Foreground = primary ? Brushes.White : Ink;
        btn.Click += delegate
        {
            click();
        };
        return btn;
    }
    Window PanelFor(StackPanel stack, bool popup)
    {
        var w =
            new Window { Owner = this,
                         Topmost = true,
                         ShowInTaskbar = false,
                         Title = "Sprout · 循环提醒",
                         Width = popup ? 316 : 372,
                         SizeToContent = SizeToContent.Height,
                         ResizeMode = ResizeMode.NoResize,
                         WindowStyle = WindowStyle.None,
                         AllowsTransparency = true,
                         Background = Brushes.Transparent,
                         FontFamily = new FontFamily("Microsoft YaHei UI"),
                         ShowActivated = !popup,
                         Content = new Border { Child = stack, Background = Brushes.White, BorderBrush = Charcoal,
                                                BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(16),
                                                Padding = new Thickness(20) } };
        var skin = (Border)w.Content;
        skin.Margin = new Thickness(20);
        skin.BorderThickness = new Thickness(0);
        skin.CornerRadius = new CornerRadius(24);
        skin.Effect =
            new System.Windows.Media.Effects.DropShadowEffect { Color = Colors.Black, Opacity = .19, BlurRadius = 16,
                                                                ShadowDepth = 3, Direction = 270 };
        if (!popup)
            w.Width = 418;
        Action position = delegate
        {
            Rect a = SystemParameters.WorkArea;
            w.Left = Math.Max(a.Left, Math.Min(a.Right - w.ActualWidth, Left + (Width - w.ActualWidth) / 2));
            if (popup)
            {
                double y = Top + Height - 18;
                if (y + w.ActualHeight > a.Bottom)
                    y = Top - w.ActualHeight + 18;
                w.Top = Math.Max(a.Top, Math.Min(a.Bottom - w.ActualHeight, y));
                return;
            }
            w.Top = Math.Max(a.Top,
                             Math.Min(a.Bottom - w.ActualHeight,
                                      Top - w.ActualHeight - 6 >= a.Top ? Top - w.ActualHeight - 6 : Top + Height + 6));
        };
        w.SizeChanged += delegate
        {
            position();
        };
        EventHandler follow = delegate
        {
            position();
        };
        LocationChanged += follow;
        SizeChangedEventHandler resize = delegate
        {
            position();
        };
        SizeChanged += resize;
        w.Closed += delegate
        {
            LocationChanged -= follow;
            SizeChanged -= resize;
        };
        return w;
    }
    static Brush Mist = new SolidColorBrush(Color.FromRgb(242, 242, 244));
    static void Round(Button btn)
    {
        var frame = new FrameworkElementFactory(typeof(Border));
        frame.SetValue(Border.CornerRadiusProperty, new CornerRadius(18));
        frame.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
        frame.SetValue(Border.PaddingProperty, new TemplateBindingExtension(Control.PaddingProperty));
        var label = new FrameworkElementFactory(typeof(ContentPresenter));
        label.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
        frame.AppendChild(label);
        btn.Template = new ControlTemplate(typeof(Button)) { VisualTree = frame };
        btn.MouseEnter += delegate
        {
            btn.Opacity = .72;
        };
        btn.MouseLeave += delegate
        {
            btn.Opacity = 1;
        };
    }
    static void Field(TextBox box)
    {
        var frame = new FrameworkElementFactory(typeof(Border));
        frame.SetValue(Border.CornerRadiusProperty, new CornerRadius(12));
        frame.SetValue(Border.BackgroundProperty, Mist);
        var scroll = new FrameworkElementFactory(typeof(ScrollViewer), "PART_ContentHost");
        frame.AppendChild(scroll);
        box.Template = new ControlTemplate(typeof(TextBox)) { VisualTree = frame };
        box.Foreground = Ink;
        box.CaretBrush = Charcoal;
    }
    static void LinkChoice(Button btn, TextBox field, string label)
    {
        Action update = delegate
        {
            bool selected = field.Text == label;
            btn.Foreground = selected ? Brushes.White : Ink;
            btn.Background = selected ? Charcoal : Mist;
        };
        field.TextChanged += delegate
        {
            update();
        };
        update();
    }
    void EditAlarm()
    {
        if (notice != null)
        {
            notice.Activate();
            return;
        }
        if (editor != null)
        {
            editor.Activate();
            return;
        }
        var stack = new StackPanel();
        var w = PanelFor(stack, false);
        editor = w;
        stack.Children.Add(Caption("循环提醒", 21));
        var input = new TextBox { Text = minutes == 0 ? "喝水" : message, MaxLength = 100, FontSize = 16,
                                  Padding = new Thickness(7) };
        Field(input);
        stack.Children.Add(input);
        var chips = new WrapPanel { Margin = new Thickness(0, 6, 0, 8) };
        foreach (string label in new[] { "喝水", "起来走走", "休息眼睛", "伸个懒腰", "吃药", "开会" })
        {
            string value = label;
            var opt = Choice(value, delegate { input.Text = value; });
            LinkChoice(opt, input, value);
            chips.Children.Add(opt);
        }
        chips.Children.Add(Choice("自定义", delegate {
            input.Clear();
            input.Focus();
        }));
        stack.Children.Add(chips);
        stack.Children.Add(Caption("间隔（分钟）"));
        var time = new TextBox { Text = (minutes == 0 ? 30 : minutes).ToString(), Width = 76, FontSize = 15,
                                 Padding = new Thickness(6), Margin = new Thickness(0, 3, 10, 3) };
        var line = new WrapPanel();
        Field(time);
        line.Children.Add(time);
        foreach (string v in new[] { "15", "30", "45", "60" })
        {
            string val = v;
            var opt = Choice(val, delegate { time.Text = val; });
            LinkChoice(opt, time, val);
            line.Children.Add(opt);
        }
        stack.Children.Add(line);
        var hint = Caption("确认后重新计时，选择「不再提醒」可停止循环。");
        hint.FontSize = 12;
        hint.Foreground = Brushes.DimGray;
        hint.Margin = new Thickness(0, 10, 0, 12);
        stack.Children.Add(hint);
        var buttons = new WrapPanel();
        var save = Choice(minutes == 0 ? "开始提醒" : "保存并重新计时", delegate {
            int n;
            string text = input.Text.Trim().Replace("\r", " ").Replace("\n", " ");
            if (text.Length == 0 || !int.TryParse(time.Text, out n) || n < 1 || n > 525600)
            {
                hint.Text = "请填写内容和 1 至 525600 的整数分钟。";
                hint.Foreground = Brushes.Firebrick;
                return;
            }
            if (SetAlarm(text, n, DateTime.UtcNow))
                w.Close();
        }, true);
        save.IsDefault = true;
        save.Width = 215;
        buttons.Children.Add(save);
        var cancel = Choice("取消", w.Close);
        cancel.Width = 105;
        cancel.IsCancel = true;
        buttons.Children.Add(cancel);
        stack.Children.Add(buttons);
        w.Closed += delegate
        {
            editor = null;
        };
        w.Show();
        input.Focus();
        input.SelectAll();
    }
    void CheckAlarm(DateTime now)
    {
        if (minutes == 0 || now < due || notice != null)
            return;
        var stack = new StackPanel();
        if (editor != null)
            editor.Hide();
        var w = PanelFor(stack, true);
        w.Closed += delegate
        {
            if (editor != null && IsVisible)
                editor.Show();
        };
        notice = w;
        var shell = (Border)w.Content;
        w.SizeToContent = SizeToContent.WidthAndHeight;
        w.Width = double.NaN;
        w.MaxWidth = Math.Min(510, SystemParameters.WorkArea.Width);
        shell.Background = new SolidColorBrush(Color.FromRgb(226, 227, 230));
        shell.Padding = new Thickness(22, 14, 22, 12);
        shell.CornerRadius = new CornerRadius(36);
        var row = new DockPanel();
        row.Children.Add(new Border { Background = new SolidColorBrush(Color.FromRgb(0, 185, 83)), Width = 20,
                                      Height = 20, CornerRadius = new CornerRadius(10),
                                      Margin = new Thickness(0, 2, 9, 0), VerticalAlignment = VerticalAlignment.Top,
                                      Child = new System.Windows.Shapes.Path {
                                          Data = Geometry.Parse("M 5,10 L 8.5,13.5 L 15,6.5"), Stroke = Brushes.White,
                                          StrokeThickness = 2.2, StrokeLineJoin = PenLineJoin.Round,
                                          StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round
                                      } });
        row.Children.Add(new TextBlock { Text = message, Foreground = Ink, FontWeight = FontWeights.Bold, FontSize = 17,
                                         TextWrapping = TextWrapping.Wrap, MaxWidth = 390,
                                         VerticalAlignment = VerticalAlignment.Center });
        row.HorizontalAlignment = HorizontalAlignment.Center;
        stack.Children.Add(row);
        var actions =
            new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center,
                             Margin = new Thickness(0, 8, 0, 0) };
        var yes = Choice("点击确认", delegate { SetAlarm(message, minutes, DateTime.UtcNow); }, true);
        yes.ToolTip = minutes + " 分钟后再提醒";
        var no = Choice("不再提醒", StopAlarm);
        no.ToolTip = "停止本次循环提醒";
        no.Background = Brushes.White;
        no.Margin = new Thickness(3);
        actions.Children.Add(yes);
        actions.Children.Add(no);
        stack.Children.Add(actions);
        w.Closing += delegate(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (notice == w && IsVisible)
                e.Cancel = true;
        };
        w.Show();
        Play(3);
    }
}
