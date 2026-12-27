using System.Windows.Media.Animation;
using System.Collections.Generic;
using System.Linq;
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
[assembly:System.Reflection.AssemblyVersion("2.2.4.0")]
partial class Pet
{
    readonly DispatcherTimer alarm = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
    class Plan
    {
        public string Text;
        public int Minutes;
        public DateTime Due;
    }
    readonly List<Plan> plans = new List<Plan>();
    Plan current, editing;
    Window notice, editor, care;
    string Config(string name)
    {
        return Path.Combine(dir, "Config", name);
    }
    static readonly Brush Charcoal = new SolidColorBrush(Color.FromRgb(46, 47, 51));
    static readonly Brush Ink = new SolidColorBrush(Color.FromRgb(32, 33, 36));
    void SetupAlarm(ContextMenu menu)
    {
        var path = Config("reminder.txt");
        if (File.Exists(path))
        {
            var lines = File.ReadAllLines(path);
            for (int i = 0; i + 2 < lines.Length; i += 3)
            {
                int n;
                long t;
                if (int.TryParse(lines[i], out n) && n > 0 && n <= 525600 && long.TryParse(lines[i + 1], out t) &&
                    t >= 0 && t <= DateTime.MaxValue.Ticks && lines[i + 2].Length > 0)
                    plans.Add(new Plan { Text = lines[i + 2], Minutes = n, Due = new DateTime(t, DateTimeKind.Utc) });
            }
        }
        SetupTools(menu);
        var list = new MenuItem { Header = "管理提醒" };
        menu.Items.Add(list);
        menu.Opened += delegate
        {
            list.Items.Clear();
            list.Header = "管理提醒  ·  " + plans.Count;
            list.IsEnabled = plans.Count > 0;
            foreach (var p in plans.OrderBy(x => x.Due))
            {
                var plan = p;
                string time = plan.Due <= DateTime.UtcNow ? "待确认" : plan.Due.ToLocalTime().ToString("MM/dd HH:mm");
                var entry = new MenuItem { Header = new TextBlock { Text = time + "    " + plan.Text, MaxWidth = 320,
                                                                    TextTrimming = TextTrimming.CharacterEllipsis },
                                           ToolTip = plan.Text };
                entry.Items.Add(Item("修改 · 每 " + plan.Minutes + " 分钟", delegate { EditAlarm(plan); }));
                entry.Items.Add(Item("停止这条提醒", delegate { Change(plan, null); }));
                list.Items.Add(entry);
            }
        };
        menu.Items.Add(new Separator());
        SetupCare(menu);
        menu.Items.Add(new Separator());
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
    bool Change(Plan old, Plan replacement)
    {
        var next = new List<Plan>(plans);
        if (old != null && !next.Remove(old))
            return false;
        if (replacement != null)
            next.Add(replacement);
        var data = new List<string>();
        foreach (var p in next)
            data.AddRange(new[] { p.Minutes.ToString(), p.Due.Ticks.ToString(), p.Text });
        try
        {
            string file = Config("reminder.txt");
            File.WriteAllLines(file + ".tmp", data);
            if (File.Exists(file))
                File.Replace(file + ".tmp", file, null);
            else
                File.Move(file + ".tmp", file);
        }
        catch (Exception e)
        {
            MessageBox.Show("保存提醒失败。" + e.Message);
            return false;
        }
        plans.Clear();
        plans.AddRange(next);
        if (current == old && notice != null)
        {
            var w = notice;
            notice = null;
            current = null;
            w.Close();
        }
        return true;
    }
    void CheckAlarm(DateTime now)
    {
        if (!IsVisible)
            return;
        CheckClothing();
        UpdateStatus();
        RestBar();
        if (notice != null)
            return;
        var p = plans.Where(x => x != editing).OrderBy(x => x.Due).FirstOrDefault();
        if (p != null && p.Due <= now)
        {
            if (asking >= 0)
            {
                times[asking] = now.AddMinutes(5);
                SaveCare();
            }
            DismissCare();
            ShowAlarm(p);
            return;
        }
        if (editor == null && (!Focusing || care != null))
            CheckCare(now);
    }
    readonly string[] needs = { "给我喝点水吧", "肚子咕咕叫了", "有点无聊，摸摸我吧" };
    readonly string[] verbs = { "喂水", "喂饭", "摸摸" };
    readonly string[] thanks = { "咕噜咕噜，好清爽！", "吃饱啦！", "好舒服呀～" };
    readonly DateTime[] times = new DateTime[3];
    int interval = 30, affection, asking = -1;
    DateTime hideAt, lastStroke;
    double lastX;
    int direction, strokes;
    void ResetCare(DateTime now)
    {
        for (int i = 0; i < 3; i++)
            times[i] = now.AddMinutes((i + 1) * interval);
    }
    void SaveCare()
    {
        try
        {
            File.WriteAllLines(Config("care.txt"),
                               new[] { interval.ToString(), affection.ToString(), times[0].Ticks.ToString(),
                                       times[1].Ticks.ToString(), times[2].Ticks.ToString(), chatter ? "1" : "0",
                                       chatMode.ToString() });
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }
    void SetupCare(ContextMenu menu)
    {
        ResetCare(DateTime.UtcNow);
        try
        {
            var lines = File.ReadAllLines(Config("care.txt"));
            chatter = lines.Length < 6 || lines[5] != "0";
            int mode;
            if (lines.Length > 6 && int.TryParse(lines[6], out mode) && mode >= 0 && mode < speeds.Length)
                chatMode = mode;
            int n = int.Parse(lines[0]);
            if (new[] { 0, 15, 30, 60, 120 }.Contains(n))
                interval = n;
            affection = Math.Min(MaxBond,Math.Max(0, int.Parse(lines[1])));
            for (int i = 0; i < 3; i++)
                times[i] = new DateTime(long.Parse(lines[i + 2]), DateTimeKind.Utc);
        }
        catch
        {
            ResetCare(DateTime.UtcNow);
        }
        Resize(baseSize);
        SaveCare();
        LoadChat();
        var group = new MenuItem();
        menu.Items.Add(group);
        menu.Opened += delegate
        {
            group.Header = "陪伴桌宠  ·  亲密度 " + affection + " / 1000";
            group.Items.Clear();
            group.Items.Add(
                new MenuItem { Header = "Lv." + Level + "  " + Rank + "   ·   " + Stats(), IsEnabled = false });
            group.Items.Add(new Separator());
            var freq = new MenuItem { Header = "主动撒娇间隔" };
            foreach (int val in new[] { 15, 30, 60, 120, 0 })
            {
                int v = val;
                var it = Item(v == 0 ? "关闭主动撒娇" : v + " 分钟", delegate {
                    interval = v;
                    DismissCare();
                    ResetCare(DateTime.UtcNow);
                    SaveCare();
                });
                it.IsChecked = interval == v;
                freq.Items.Add(it);
            }
            group.Items.Add(freq);
            var talk = Item("日常气泡通知", delegate { SetChat(!chatter); });
            talk.IsChecked = chatter;
            talk.ToolTip = "点击气泡收起，右键气泡可关闭自动说话";
            group.Items.Add(talk);
            var frequency = new MenuItem { Header = "说话频率  ·  " + speeds[chatMode] };
            foreach (int j in new[]{0,1,2,3,5,4,6})
            {
                int selected = j;
                var option = Item(speeds[j], delegate {
                    chatMode = selected;
                    SetChat(true);
                });
                option.IsChecked = selected == chatMode;
                frequency.Items.Add(option);
            }
            group.Items.Add(frequency);
            WeatherMenu(group);
            var say = Item("说句话", SayHello);
            say.IsEnabled = notice == null && editor == null && asking < 0;
            group.Items.Add(say);
        };
        MouseMove += delegate(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (e.LeftButton != System.Windows.Input.MouseButtonState.Released || notice != null || editor != null)
                return;
            double x = e.GetPosition(this).X;
            if (Math.Abs(x - lastX) < Math.Max(5, Width * .08))
                return;
            var now = DateTime.UtcNow;
            if ((now - lastStroke).TotalMilliseconds > 750)
            {
                direction = 0;
                strokes = 0;
            }
            int d = Math.Sign(x - lastX);
            if (direction != 0 && d != direction)
                strokes++;
            direction = d;
            lastStroke = now;
            lastX = x;
            if (strokes >= 3)
            {
                strokes = 0;
                if (care == null || asking == 2 || asking == -2)
                    Interact(2);
            }
        };
    }
    void DismissCare()
    {
        if (care != null)
        {
            care.Close();
            care = null;
        }
        asking = -1;
    }
    void CheckCare(DateTime now)
    {
        if(clothing!=null)return;
        if (care != null)
        {
            if (care.ContextMenu != null && care.ContextMenu.IsOpen)
                return;
            if (now >= hideAt)
            {
                bool missed=asking>=0;
                DismissCare();
                if(missed){
                    ChangeBond(-50);
                    SaveCare();
                }
            }
            return;
        }
        if (toolsPill != null || ContextMenu.IsOpen)
            return;
        if (chatter && now >= nextChat && (interval == 0 || times.Min() > now))
        {
            SayHello();
            return;
        }
        if (interval == 0)
            return;
        int i = Array.IndexOf(times, times.Min());
        if (times[i] > now)
            return;
        times[i] = now.AddMinutes(interval * 3);
        int slot = 1;
        foreach (int j in Enumerable.Range(0, 3).Where(x => x != i).OrderBy(x => times[x]).ToArray())
        {
            var earliest = now.AddMinutes(interval * slot++);
            if (times[j] < earliest)
                times[j] = earliest;
        }
        SaveCare();
        Bubble(i, needs[i], 60);
        Play(6);
    }
    void Interact(int i)
    {
        if(clothing!=null)return;
        if (notice != null || editor != null)
            return;
        bool wanted = asking == i;
        DismissCare();
        int score = ChangeBond(wanted ? 3 : 1);
        Reward(i, score);
        if (interval > 0)
            times[i] = DateTime.UtcNow.AddMinutes(3 * interval);
        SaveCare();
        Bubble(-1, thanks[i] + (score==0?"  ♥ 已满":"  ♥ +" + score), 3);
        Play(8);
    }
    bool chatter = true;
    int chatMode = 5;
    DateTime nextChat;
    readonly Random rng = new Random();
    readonly List<string> recent = new List<string>();
    readonly List<string> sayings = new List<string>();
    readonly string[] speeds = { "30–60 秒", "1–3 分钟", "3–5 分钟", "5–10 分钟", "12 分钟", "10 分钟", "15 分钟" };
    void ScheduleChat()
    {
        int[] low = { 30, 60, 180, 300, 720, 600, 900 }, high = { 60, 180, 300, 600, 720, 600, 900 };
        nextChat = DateTime.UtcNow.AddSeconds(rng.Next(low[chatMode], high[chatMode] + 1));
    }
    void LoadChat()
    {
        using (var stream = typeof(Pet).Assembly.GetManifestResourceStream("chat.txt")) using (
            var reader = new StreamReader(stream))
        {
            string s;
            while ((s = reader.ReadLine()) != null)
                if (s.Trim().Length > 0)
                    sayings.Add(s.Trim());
        }
        try
        {
            if (File.Exists(Config("recent.txt")))
                recent.AddRange(File.ReadAllLines(Config("recent.txt")).Where(sayings.Contains).Distinct().Take(sayings.Count));
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
        ScheduleChat();
    }
    void SetChat(bool value)
    {
        chatter = value;
        if (!value && asking == -2)
            DismissCare();
        ScheduleChat();
        SaveCare();
    }
    string PickLine()
    {
        string last = recent.LastOrDefault();
        if (recent.Count >= sayings.Count)
            recent.Clear();
        var pool = sayings.Where(line => !recent.Contains(line) && line != last).ToList();
        string text = pool[rng.Next(pool.Count)];
        recent.Add(text);
        return text;
    }
    void SayHello()
    {
        RefreshWeather(false);
        if(clothing!=null)return;
        if (editor != null || notice != null || asking >= 0)
            return;
        DismissCare();
        string text = PickLine();
        try
        {
            File.WriteAllLines(Config("recent.txt"), recent);
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
        Bubble(-2, text, 7);
        ScheduleChat();
        Play(3);
    }
    // The transparent 20-DIP window margin leaves room for the shadow and pointer.
    static readonly Geometry PointLeft = Geometry.Parse("M12,0 Q10,5 0,9 Q10,13 12,18 Z");
    static readonly Geometry PointRight = Geometry.Parse("M0,0 Q2,5 12,9 Q2,13 0,18 Z");
    static readonly Geometry PointUp = Geometry.Parse("M0,12 Q5,10 9,0 Q13,10 18,12 Z");
    static readonly Geometry PointDown = Geometry.Parse("M0,0 Q5,2 9,12 Q13,2 18,0 Z");
    static double Limit(double value,double low,double high)
    {
        return Math.Max(low,Math.Min(high,value));
    }
    static int SpeechSide(Rect area, Rect pet, double width)
    {
        double right=area.Right-pet.Right, left=pet.Left-area.Left;
        if(Math.Max(left,right)<width-8) return 0;
        return right>=left?1:-1;
    }
    bool salaryVisible;
    Action repositionStatus;
    void Bubble(int i, string text, int seconds)
    {
        var stack = new StackPanel();
        var w = PanelFor(stack, true, true);
        PauseIdle();
        care = w;
        asking = i;
        hideAt = DateTime.UtcNow.AddSeconds(seconds);
        w.Width = double.NaN;
        w.SizeToContent = SizeToContent.WidthAndHeight;
        var shell = (Border)w.Content;
        shell.Padding = new Thickness(20, 10, 20, 10);
        shell.CornerRadius = new CornerRadius(19);
        if (i == -2)
        {
            w.ContextMenu = new ContextMenu();
            w.ContextMenu.Items.Add(Item("收起这条气泡", DismissCare));
            if (chatter)
                w.ContextMenu.Items.Add(Item("关闭自动说话", delegate { SetChat(false); }));
        }
        if (i < 0)
        {
            shell.Cursor = System.Windows.Input.Cursors.Hand;
            shell.MouseLeftButtonUp += delegate
            {
                DismissCare();
            };
        }
        var label = Caption(text, 15);
        label.MaxWidth = 245;
        label.TextAlignment = TextAlignment.Center;
        label.HorizontalAlignment = HorizontalAlignment.Center;
        label.Margin = new Thickness(0, 3, 0, 3);
        stack.Children.Add(label);
        if (i >= 0)
        {
            var actions = new StackPanel { Orientation = Orientation.Horizontal,
                                           HorizontalAlignment = HorizontalAlignment.Center };
            actions.Children.Add(Choice(verbs[i], delegate { Interact(i); }, true));
            actions.Children.Add(Choice("稍后", delegate {
                times[i] = DateTime.UtcNow.AddMinutes(5);
                SaveCare();
                DismissCare();
            }));
            stack.Children.Add(actions);
        }
        w.Closed += delegate
        {
            if (care == w)
            {
                care = null;
                asking = -1;
            }
        };
        w.Show();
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
        Elastic(btn);
        if (!primary)
            btn.Background = Mist;
        btn.Foreground = primary ? Brushes.White : Ink;
        btn.Click += delegate
        {
            click();
        };
        return btn;
    }
    static bool ClearGlass()
    {
        if (SystemParameters.HighContrast)
            return false;
        try
        {
            return Convert.ToInt32(Microsoft.Win32.Registry.GetValue(
                       @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize",
                       "EnableTransparency", 1)) != 0;
        }
        catch
        {
            return false;
        }
    }
    static void Glass(Border surface, bool gray = false)
    {
        surface.BorderThickness = new Thickness(1);
        if (!ClearGlass())
        {
            surface.Background = gray ? Mist : Brushes.White;
            surface.BorderBrush = Brushes.LightGray;
            return;
        }
        var fill = new LinearGradientBrush { StartPoint = new Point(.5, 0), EndPoint = new Point(.5, 1) };
        fill.GradientStops.Add(new GradientStop(Color.FromArgb(236, 255, 255, 255), 0));
        fill.GradientStops.Add(new GradientStop(Color.FromArgb(200, 248, 251, 255), .18));
        fill.GradientStops.Add(
            new GradientStop(Color.FromArgb(172, gray ? (byte)214 : (byte)236, gray ? (byte)220 : (byte)242,
                                            gray ? (byte)230 : (byte)250),
                             .68));
        fill.GradientStops.Add(new GradientStop(Color.FromArgb(213, 245, 248, 254), 1));
        surface.Background = fill;
        var rim = new LinearGradientBrush { StartPoint = new Point(.18, 0), EndPoint = new Point(.82, 1) };
        rim.GradientStops.Add(new GradientStop(Colors.White, 0));
        rim.GradientStops.Add(new GradientStop(Color.FromArgb(100, 255, 255, 255), .45));
        rim.GradientStops.Add(new GradientStop(Color.FromArgb(211, 255, 255, 255), 1));
        surface.BorderBrush = rim;
        surface.Effect =
            new System.Windows.Media.Effects.DropShadowEffect { BlurRadius = 17, Direction = 270, ShadowDepth = 4,
                                                                Opacity = .24, Color = Color.FromRgb(20, 32, 51) };
    }
    Window PanelFor(StackPanel stack, bool popup, bool speech = false)
    {
        var w = new Window { Owner = this,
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
                             Content = new Lens { Child = stack, Background = Brushes.White, BorderBrush = Charcoal,
                                                  BorderThickness = new Thickness(1),
                                                  CornerRadius = new CornerRadius(16), Padding = new Thickness(20) } };
        var skin = (Border)w.Content;
        skin.Margin = new Thickness(20);
        skin.BorderThickness = new Thickness(0);
        skin.CornerRadius = new CornerRadius(24);
        skin.Effect =
            new System.Windows.Media.Effects.DropShadowEffect { Color = Colors.Black, Opacity = .19, BlurRadius = 16,
                                                                ShadowDepth = 3, Direction = 270 };
        Glass(skin);
        if (!popup)
            w.Width = 418;
        bool status = stack == statusStack;
        var tip = new System.Windows.Shapes.Path { Fill = Brushes.White, IsHitTestVisible = false };
        if (speech || status)
        {
            var anchor = new Canvas { Height = 0, IsHitTestVisible = false };
            anchor.Children.Add(tip);
            stack.Children.Insert(0, anchor);
        }
        Action position = delegate
        {
            Rect a = SystemParameters.WorkArea;
            bool beside = speech || (status && salaryVisible);
            if (status) tip.Visibility = beside ? Visibility.Visible : Visibility.Collapsed;
            double width=w.ActualWidth, height=w.ActualHeight;
            Rect body=VisiblePet();
            int side = beside ? SpeechSide(a,body,width) : 0;
            double padX=skin.Padding.Left+skin.BorderThickness.Left;
            double padY=skin.Padding.Top+skin.BorderThickness.Top;
            if (side != 0)
            {
                double mouth=body.Top+body.Height*.55;
                w.Left=side>0 ? body.Right-3 : body.Left-width+3;
                w.Top=Limit(mouth-height/2,a.Top-12,a.Bottom-height+12);
                tip.Data=side>0 ? PointLeft : PointRight;
                Canvas.SetLeft(tip,(side>0 ? -11 : width-41)-padX);
                Canvas.SetTop(tip,Limit(mouth-w.Top,36,height-36)-29-padY);
                return;
            }
            w.Left = Math.Max(a.Left, Math.Min(a.Right - w.ActualWidth, Left + (Width - w.ActualWidth) / 2));
            if (popup)
            {
                double y = Top + Height - 18;
                if (w == toolsPill && care != null && care.Top >= Top + Height - 20 && Top - w.ActualHeight + 18 >= a.Top)
                    y = Top - w.ActualHeight + 18;
                if (y + w.ActualHeight > a.Bottom + 18)
                    y = Top - w.ActualHeight + 18;
                w.Top = Math.Max(a.Top, Math.Min(a.Bottom + 16 - w.ActualHeight, y));
                if (beside)
                {
                    bool below=w.Top>=Top;
                    tip.Data=below ? PointUp : PointDown;
                    Canvas.SetLeft(tip,Limit(Left+Width/2-w.Left,40,width-40)-29-padX);
                    Canvas.SetTop(tip,(below ? -11 : height-41)-padY);
                }
                return;
            }
            w.Top = Math.Max(a.Top,
                             Math.Min(a.Bottom - w.ActualHeight,
                                      Top - w.ActualHeight - 6 >= a.Top ? Top - w.ActualHeight - 6 : Top + Height + 6));
        };
        if(status) repositionStatus=position;
        w.SizeChanged += delegate
        {
            position();
            ((Lens)skin).Sample(w);
        };
        EventHandler follow = delegate
        {
            ((Lens)skin).Forget();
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
    Window toolsPill;
    readonly DispatcherTimer hideTools = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(600) };
    void HideTools()
    {
        hideTools.Stop();
        if (openBell != null)
            openBell.IsOpen = false;
        if (toolsPill != null)
        {
            var old = toolsPill;
            toolsPill = null;
            old.Close();
        }
    }
    void SetupTools(ContextMenu menu)
    {
        Loaded += delegate
        {
            RestBar();
        };
        Closing += delegate
        {
            shuttingDown = true;
        };
        menu.Closed += delegate
        {
            Dispatcher.BeginInvoke(new Action(RestBar));
        };
        MouseEnter += delegate
        {
            hideTools.Stop();
        };
        MouseLeave += delegate
        {
            hideTools.Start();
        };
        PreviewMouseLeftButtonDown += delegate
        {
            HideTools();
        };
        menu.Opened += delegate
        {
            HideTools();
            PauseIdle();
        };
        hideTools.Tick += delegate
        {
            hideTools.Stop();
            if (!IsMouseOver && (toolsPill == null || !toolsPill.IsMouseOver))
                CollapseTools();
        };
        Closed += delegate
        {
            hideTools.Stop();
        };
    }
    Button ToolButton(string title, string path, Action click)
    {
        var button = Choice("", click);
        var icon = new System.Windows.Shapes.Path { Data = Geometry.Parse(path),
                                                    Stroke = Charcoal,
                                                    StrokeThickness = 1.75,
                                                    StrokeStartLineCap = PenLineCap.Round,
                                                    StrokeEndLineCap = PenLineCap.Round,
                                                    StrokeLineJoin = PenLineJoin.Round,
                                                    Width = 22,
                                                    Height = 22,
                                                    IsHitTestVisible = false };
        button.Content = icon;
        button.ToolTip = title;
        System.Windows.Automation.AutomationProperties.SetName(button, title);
        button.Margin = new Thickness(0);
        button.Width = 40;
        button.Height = 36;
        button.Padding = new Thickness(8, 6, 8, 6);
        button.Background = Brushes.Transparent;
        button.MouseEnter += delegate
        {
            button.Background = Mist;
        };
        button.MouseLeave += delegate
        {
            button.Background = Brushes.Transparent;
        };
        return button;
    }
    void ShowTools()
    {
        if (toolsPill != null || editor != null || notice != null || ContextMenu.IsOpen || !IsVisible ||
            System.Windows.Input.Mouse.LeftButton == System.Windows.Input.MouseButtonState.Pressed)
            return;
        var stack = new StackPanel { Orientation = Orientation.Horizontal };
        var w = PanelFor(stack, true);
        toolsPill = w;
        PauseIdle();
        w.Width = plans.Count == 0 ? 132 : 174;
        w.Title = "Sprout · 快捷操作";
        var skin = (Border)w.Content;
        skin.Padding = new Thickness(4.5, 2, 4.5, 2);
        skin.CornerRadius = new CornerRadius(22);
        stack.Children.Add(ToolButton("编辑新提醒",
                                      "M10 4 H6 Q3 4 3 7 V16 Q3 19 6 19 H15 Q18 19 18 16 V12 M8 14 L9 10.7 L16.5 3.2 " +
                                          "Q18 1.7 19.5 3.2 Q21 4.7 19.5 6.2 L12 13.7 L8 14 Z",
                                      delegate { EditAlarm(null); }));
        stack.Children.Add(
            new Border { Width = 1, Height = 19, Background = new SolidColorBrush(Color.FromArgb(55, 60, 65, 80)) });
        stack.Children.Add(ToolButton("说句话", "M3 10 V12 M7 6 V16 M11 3 V19 M15 7 V15 M19 9 V13", delegate {
            HideTools();
            if (asking >= 0)
            {
                times[asking] = DateTime.UtcNow.AddMinutes(5);
                SaveCare();
                DismissCare();
            }
            SayHello();
        }));
        AddBell(stack);
        w.MouseEnter += delegate
        {
            hideTools.Stop();
        };
        w.MouseLeave += delegate
        {
            hideTools.Start();
        };
        w.Show();
        Morph(w, .24, .14, 1, 420);
    }
    ContextMenu openBell;
    Window idleBar;
    bool shuttingDown;
    void RestBar()
    {
        if (clothing!=null || shuttingDown || !IsVisible || toolsPill != null || editor != null || notice != null || care != null ||
            ContextMenu.IsOpen)
            return;
        if (idleBar == null)
        {
            idleBar = PanelFor(statusStack, true);
            statusStack.Children.Add(statusText);
            UpdateStatus();
            idleBar.Title = "Sprout · 悬浮条";
            var b = (Border)idleBar.Content;
            b.Padding = new Thickness(0);
            b.CornerRadius = new CornerRadius(13);
            b.Effect =
                new System.Windows.Media.Effects.DropShadowEffect { BlurRadius = 6, ShadowDepth = 1, Opacity = .22 };
        }
        if (!idleBar.IsVisible && !string.IsNullOrEmpty(lastStatus))
            idleBar.Show();
    }
    void PauseIdle()
    {
        if (idleBar != null && idleBar.IsVisible)
            idleBar.Hide();
    }
    static void Morph(Window w, double x, double y, double end, int ms, Action done = null)
    {
        var b = (Border)w.Content;
        b.RenderTransformOrigin = new Point(.5, 0);
        var scale = new ScaleTransform();
        b.RenderTransform = scale;
        var ease = new SineEase { EasingMode = EasingMode.EaseInOut };
        var duration = TimeSpan.FromMilliseconds(ms);
        var a = new DoubleAnimation(x, end, duration) { EasingFunction = ease };
        if (done != null)
            a.Completed += delegate
            {
                done();
            };
        scale.BeginAnimation(ScaleTransform.ScaleXProperty, a);
        scale.BeginAnimation(ScaleTransform.ScaleYProperty,
                             new DoubleAnimation(y, end == 1 ? 1 : .14, duration) { EasingFunction = ease });
        b.Child.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(end == 1 ? 0 : 1, end == 1 ? 1 : 0,
                                                                              TimeSpan.FromMilliseconds(ms * .68)));
    }
    void CollapseTools()
    {
        var w = toolsPill;
        if (w == null || openBell != null)
            return;
        Morph(w, 1, 1, .2, 360, delegate {
            if (toolsPill == w)
            {
                if (w.IsMouseOver || IsMouseOver)
                {
                    Morph(w, .2, .14, 1, 360);
                    return;
                }
                HideTools();
                RestBar();
            }
        });
    }
    void AddBell(StackPanel stack)
    {
        if (plans.Count == 0)
            return;
        stack.Children.Add(
            new Border { Width = 1, Height = 20, Background = new SolidColorBrush(Color.FromArgb(55, 60, 65, 80)) });
        var grid = new Grid { Width = 41, Height = 36 };
        var bell = ToolButton(
            "管理提醒", "M4 15 Q6 13 6 9 A5 5 0 0 1 16 9 Q16 13 18 15 L18 16 H4 Z M9 18 Q11 21 13 18 M11 3 V2",
            delegate {
                hideTools.Stop();
                var list = new ContextMenu();
                foreach (var a in plans.OrderBy(v => v.Due))
                {
                    var item = a;
                    string time =
                        item.Due <= DateTime.UtcNow ? "待确认" : item.Due.ToLocalTime().ToString("MM/dd HH:mm");
                    var line = Item(time + "   " + item.Text.Replace("_", "__"), delegate { EditAlarm(item); });
                    line.ToolTip = "修改提醒 · 每 " + item.Minutes + " 分钟";
                    line.MaxWidth = 410;
                    list.Items.Add(line);
                }
                openBell = list;
                list.PlacementTarget = grid;
                list.Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom;
                list.Closed += delegate
                {
                    openBell = null;
                    hideTools.Start();
                };
                grid.ContextMenu = list;
                list.IsOpen = true;
            });
        grid.Children.Add(bell);
        grid.Children.Add(new Border { IsHitTestVisible = false, HorizontalAlignment = HorizontalAlignment.Right,
                                       VerticalAlignment = VerticalAlignment.Top,
                                       Background = new SolidColorBrush(Color.FromRgb(53, 193, 94)),
                                       CornerRadius = new CornerRadius(9), MinWidth = 15, Height = 15,
                                       Child = new TextBlock { Text = plans.Count > 99 ? "99+" : plans.Count.ToString(),
                                                               Foreground = Brushes.White, FontSize = 10,
                                                               FontWeight = FontWeights.Bold,
                                                               HorizontalAlignment = HorizontalAlignment.Center,
                                                               VerticalAlignment = VerticalAlignment.Center } });
        stack.Children.Add(grid);
        toolsPill.MouseLeave += delegate
        {
            if (grid.ContextMenu != null && grid.ContextMenu.IsOpen)
                hideTools.Stop();
        };
    }
    Grid Entry(TextBox box, string prompt, double width)
    {
        var host = new Grid { Width = width, VerticalAlignment = VerticalAlignment.Center };
        box.FontSize = 15;
        box.Foreground = Ink;
        box.Background = Brushes.Transparent;
        box.BorderThickness = new Thickness(0);
        box.Padding = new Thickness(2);
        box.VerticalContentAlignment = VerticalAlignment.Center;
        box.Height = 34;
        box.ToolTip = prompt;
        System.Windows.Automation.AutomationProperties.SetName(box, prompt);
        var hint = new TextBlock { Text = prompt,
                                   Margin = new Thickness(4, 0, 0, 0),
                                   VerticalAlignment = VerticalAlignment.Center,
                                   Foreground = new SolidColorBrush(Color.FromRgb(102, 109, 122)),
                                   FontSize = 14,
                                   IsHitTestVisible = false };
        host.Children.Add(box);
        host.Children.Add(hint);
        Action refresh = delegate
        {
            hint.Visibility = box.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        };
        box.TextChanged += delegate
        {
            refresh();
        };
        refresh();
        return host;
    }
    void EditAlarm(Plan plan)
    {
        if (editor != null)
        {
            editor.Activate();
            return;
        }
        HideTools();
        DismissCare();
        PauseIdle();
        if (notice != null)
        {
            var old = notice;
            notice = null;
            current = null;
            old.Close();
        }
        var bar = new StackPanel { Orientation = Orientation.Horizontal };
        var w = PanelFor(bar, true);
        editor = w;
        editing = plan;
        w.ShowActivated = true;
        w.Title = "Sprout · 编辑提醒";
        w.Width = Math.Min(458, SystemParameters.WorkArea.Width);
        var shell = (Border)w.Content;
        shell.Padding = new Thickness(8, 6, 8, 6);
        shell.CornerRadius = new CornerRadius(27);
        var close = ToolButton("取消 · Esc", "M6 6 L16 16 M16 6 L6 16", w.Close);
        bar.Children.Add(close);
        var input = new TextBox { MaxLength = 100, Text = plan == null ? "" : plan.Text };
        var time = new TextBox { MaxLength = 6, Text = plan == null ? "" : plan.Minutes.ToString(),
                                 HorizontalContentAlignment = HorizontalAlignment.Center };
        bar.Children.Add(Entry(input, "提醒我做什么…", w.Width - 240));
        bar.Children.Add(new Border { Width = 1, Height = 20, Background = Brushes.Gainsboro });
        bar.Children.Add(Entry(time, "时间", 64));
        bar.Children.Add(new TextBlock { Text = "分钟", VerticalAlignment = VerticalAlignment.Center,
                                         Foreground = Brushes.DimGray, FontSize = 14,
                                         Margin = new Thickness(0, 0, 9, 0) });
        int number = 0;
        Action commit = delegate
        {
            if (string.IsNullOrWhiteSpace(input.Text) || number <= 0 || number > 525600)
                return;
            if (Change(plan, new Plan { Text = input.Text.Trim().Replace("\r", " ").Replace("\n", " "),
                                        Minutes = number, Due = DateTime.UtcNow.AddMinutes(number) }))
                w.Close();
        };
        var save = ToolButton("保存循环提醒 · Enter", "M11 18 V4 M5 10 L11 4 L17 10", commit);
        save.Width = 34;
        save.Height = 34;
        save.Padding = new Thickness(6);
        ((System.Windows.Shapes.Path)save.Content).Stroke = Brushes.White;
        Action refresh = delegate
        {
            bool valid = int.TryParse(time.Text, out number) && number >= 1 && number <= 525600;
            time.Foreground = valid || time.Text.Length == 0 ? Ink : Brushes.Firebrick;
            save.IsEnabled = valid && !string.IsNullOrWhiteSpace(input.Text);
            save.Background =
                new SolidColorBrush(save.IsEnabled ? Color.FromRgb(42, 113, 230) : Color.FromRgb(176, 199, 234));
        };
        save.MouseEnter += delegate
        {
            refresh();
        };
        save.MouseLeave += delegate
        {
            refresh();
        };
        input.TextChanged += delegate
        {
            refresh();
        };
        time.TextChanged += delegate
        {
            refresh();
        };
        time.ToolTip = "输入 1 至 525600 的整数分钟";
        refresh();
        bar.Children.Add(save);
        w.PreviewKeyDown += delegate(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Escape)
            {
                e.Handled = true;
                w.Close();
            }
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                e.Handled = true;
                if (save.IsEnabled)
                    commit();
                else if (input.Text.Trim().Length == 0)
                    input.Focus();
                else
                    time.Focus();
            }
        };
        w.Closed += delegate
        {
            editing = null;
            editor = null;
            if (!shuttingDown)
                Dispatcher.BeginInvoke(new Action(RestBar));
        };
        w.Show();
        Morph(w, .29, .88, 1, 460);
        w.Activate();
        input.Focus();
        input.SelectAll();
    }
    void ShowAlarm(Plan plan)
    {
        PauseIdle();
        HideTools();
        current = plan;
        string message = plan.Text;
        int minutes = plan.Minutes;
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
        Glass(shell, true);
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
        int pending = plans.Count(x => x.Due <= DateTime.UtcNow) - 1;
        if (pending > 0)
        {
            var more = Caption("还有 " + pending + " 条待确认", 12);
            more.HorizontalAlignment = HorizontalAlignment.Center;
            stack.Children.Add(more);
        }
        var actions =
            new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center,
                             Margin = new Thickness(0, 8, 0, 0) };
        var yes = Choice("点击确认", delegate {
            Change(plan, new Plan { Text = message, Minutes = minutes, Due = DateTime.UtcNow.AddMinutes(minutes) });
        }, true);
        yes.ToolTip = minutes + " 分钟后再提醒";
        var no = Choice("不再提醒", delegate { Change(plan, null); });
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