using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Collections.Generic;
using D = System.Drawing;
partial class Pet : Window
{
    Dictionary<string, string> installed = new Dictionary<string, string>();
    MenuItem pets = new MenuItem { Header = "切换桌宠" };
    void AddPet(string path)
    {
        pets.Items.Add(Item(installed[path], delegate {
            try
            {
                LoadPet(path);
            }
            catch
            {
                MessageBox.Show("无法读取这套桌宠素材。");
            }
        }));
    }
    static byte[] ReadPart(System.IO.Compression.ZipArchiveEntry entry, int limit)
    {
        if (entry.Length < 1 || entry.Length > limit)
            throw new Exception("素材为空或过大");
        using (var stream = entry.Open()) using (var reader = new BinaryReader(stream))
        {
            var data = reader.ReadBytes((int)entry.Length);
            if (data.Length != entry.Length || stream.ReadByte() != -1)
                throw new Exception("压缩包损坏");
            return data;
        }
    }
    [System.Runtime.Serialization.DataContract]
    public class Manifest
    {
        [System.Runtime.Serialization.DataMember]
        public string displayName { get; set; }
        [System.Runtime.Serialization.DataMember]
        public string id {
            get; set;
        }
    }
    void ImportZip(string file)
    {
        if (new FileInfo(file).Length > 128 * 1024 * 1024)
            throw new Exception("ZIP 超过 128 MB");
        using (var zip = System.IO.Compression.ZipFile.OpenRead(file))
        {
            var entries =
                new Dictionary<string, System.IO.Compression.ZipArchiveEntry>(StringComparer.OrdinalIgnoreCase);
            foreach (var e in zip.Entries)
            {
                string n = e.FullName.Replace('\\', '/');
                if (!n.StartsWith("__MACOSX/"))
                    entries[n] = e;
            }
            if (ReadBundle(entries))
                return;
            LoadEntries(entries, file);
        }
    }
    void LoadEntries(Dictionary<string, System.IO.Compression.ZipArchiveEntry> entries, string file = "Sprout.zip")
    {
        foreach (var pair in entries)
        {
            if (!string.Equals(Path.GetFileName(pair.Key), "pet.json", StringComparison.OrdinalIgnoreCase))
                continue;
            System.IO.Compression.ZipArchiveEntry sheet;
            if (!entries.TryGetValue(pair.Key.Substring(0, pair.Key.Length - 8) + "spritesheet.webp", out sheet))
                continue;
            var meta = ReadPart(pair.Value, 262144);
            Manifest info;
            using (var ms = new MemoryStream(meta)) info =
                (Manifest) new System.Runtime.Serialization.Json.DataContractJsonSerializer(typeof(Manifest))
                    .ReadObject(ms);
            string title = info.displayName ?? info.id ?? Path.GetFileNameWithoutExtension(file);
            title = title.Replace("\r", " ").Replace("\n", " ").Trim();
            if (title.Length == 0 || title.Length > 120)
                throw new Exception("桌宠名称无效");
            var bytes = ReadPart(sheet, 33554432);
            if (bytes.Length < 12 || System.Text.Encoding.ASCII.GetString(bytes, 8, 4) != "WEBP")
                throw new Exception("需要 WebP 动作图");
            var decoded = DecodeSheet(bytes);
            string hash;
            using (var sha = System.Security.Cryptography.SHA256.Create()) hash =
                BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "");
            string folder = Path.Combine(dir, "Pets", hash), path = Path.Combine(folder, "spritesheet.webp");
            if (installed.ContainsKey(path))
            {
                LoadPet(path, decoded);
                return;
            }
            Directory.CreateDirectory(folder);
            try
            {
                File.WriteAllBytes(path, bytes);
                installed[path] = title;
                LoadPet(path, decoded);
                File.WriteAllText(Path.Combine(folder, "title.txt"), title);
            }
            catch
            {
                installed.Remove(path);
                throw;
            }
            AddPet(path);
            return;
        }
        throw new Exception("ZIP 中未找到同一目录下的 pet.json 和 spritesheet.webp");
    }
    void InstallPersonalPets()
    {
        foreach (string slug in new[] { "naifrog", "cozy-nailoong", "cozy-goku-super-saiyan-pixel" })
        {
            var folder = Path.Combine(dir, "Pets", slug);
            Directory.CreateDirectory(folder);
            foreach (string file in new[] { "spritesheet.webp", "pet.json" })
            {
                string target = Path.Combine(folder, file);
                if (File.Exists(target))
                    continue;
                using (var source = typeof(Pet).Assembly.GetManifestResourceStream(slug + "." + file)) using (
                    var output = new FileStream(target, FileMode.CreateNew, FileAccess.Write)) source.CopyTo(output);
            }
        }
    }
    void Discover()
    {
        string lib = Path.Combine(dir, "Pets");
        if (Directory.Exists(lib))
            foreach (string folder in Directory.GetDirectories(lib))
            {
                string p = Path.Combine(folder, "spritesheet.webp"), t = Path.Combine(folder, "title.txt");
                if (File.Exists(p) && File.Exists(t))
                    installed[p] = File.ReadAllText(t);
            }
        string root = Path.Combine(dir, "Pets");
        if (!Directory.Exists(root))
            return;
        foreach (string folder in Directory.GetDirectories(root))
        {
            try
            {
                string path = Path.Combine(folder, "spritesheet.webp");
                if (!File.Exists(path))
                    continue;
                string json = File.ReadAllText(Path.Combine(folder, "pet.json"));
                var m =
                    System.Text.RegularExpressions.Regex.Match(json, "\x22displayName\x22\\s*:\\s*\x22([^\x22]+)\x22");
                installed[path] = Path.GetFileName(folder) == "cozy-nailoong" ? "奶龙"
                                  : Path.GetFileName(folder) == "cozy-goku-super-saiyan-pixel"
                                      ? "超级赛亚人悟空 · 像素版"
                                  : Path.GetFileName(folder) == "naifrog" ? "奶蛙 · 捧腹大笑"
                                  : m.Success                             ? m.Groups[1].Value
                                                                          : Path.GetFileName(folder);
            }
            catch
            {
            }
        }
    }
    string[] names = { "inkcat", "seedy", "fireball", "null", "lion", "panda", "persian", "frog", "jackrussell" };

    string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SproutData");
    static byte[] ReadLicense()
    {
        using (var s =
                   typeof(Pet).Assembly.GetManifestResourceStream("LiquidGlass-LICENSE.txt")) return new BinaryReader(s)
            .ReadBytes((int)s.Length);
    }
    Image pic = new Image();
    DispatcherTimer timer = new DispatcherTimer();
    List<BitmapSource>[] rows;
    List<int> delays;
    int idle, frame, row, action, left;
    double size = 128;
    string key;
    void Save()
    {
        try
        {
            File.WriteAllLines(Path.Combine(dir, "Config", "state"),
                               new[] { key.StartsWith(dir, StringComparison.OrdinalIgnoreCase)
                                           ? key.Substring(dir.Length).TrimStart(Path.DirectorySeparatorChar)
                                           : key,
                                       baseSize.ToString(), Left.ToString(), Top.ToString() });
        }
        catch
        {
        }
    }
    void Resize(double s)
    {
        baseSize = Math.Min(420, Math.Max(60, s));
        size = baseSize * (1 + .4 * affection / MaxBond);
        Width = size;
        Height = size + BarSpace;
        UpdateBond();
        pic.Width = pic.Height = size * .85;
        var a = SystemParameters.WorkArea;
        Left = Math.Max(a.Left, Math.Min(a.Right - size, Left));
        Top = Math.Max(a.Top, Math.Min(a.Bottom - Height, Top));
    }
    void LoadPet(string k, BitmapSource decoded = null)
    {
        var r = new List<BitmapSource>[18];
        for (int i = 0; i < 18; i++)
            r[i] = new List<BitmapSource>();
        var times = new List<int>();
        if (clips.ContainsKey(k)) LoadRecording(k,r[0]);
        else if (installed.ContainsKey(k) || Array.IndexOf(names, k) >= 0)
        {
            using (var st = installed.ContainsKey(k) ? File.OpenRead(k)
                                                     : typeof(Pet).Assembly.GetManifestResourceStream(k + ".png"))
            {
                var b = decoded ?? ReadSheet(st);
                if (b.PixelWidth != 1536 || b.PixelHeight % 208 != 0)
                    throw new Exception();
                SplitSheet(b, r, Math.Min(18, b.PixelHeight / 208));
            }
        }
        else if (k.EndsWith(".clip"))
            ReadClip(k, r[0], times);
        else
        {
            using (var src = D.Image.FromFile(k))
            {
                int n = D.ImageAnimator.CanAnimate(src) ? src.GetFrameCount(D.Imaging.FrameDimension.Time) : 1;
                if (src.Width * (long)src.Height > 40000000 || n > 1200)
                    throw new Exception("图片过大，请缩小后再试。");
                byte[] ds = null;
                try
                {
                    ds = src.GetPropertyItem(0x5100).Value;
                }
                catch
                {
                }
                double scale = Math.Min(1, Math.Min(384.0 / Math.Max(src.Width, src.Height),
                                                    Math.Sqrt(4000000.0 / n / src.Width / src.Height)));
                int w = Math.Max(1, (int)(src.Width * scale)), h = Math.Max(1, (int)(src.Height * scale));
                using (var canvas = new D.Bitmap(w, h, D.Imaging.PixelFormat.Format32bppPArgb)) for (int i = 0; i < n;
                                                                                                     i++)
                {
                    if (n > 1)
                        src.SelectActiveFrame(D.Imaging.FrameDimension.Time, i);
                    using (var g = D.Graphics.FromImage(canvas))
                    {
                        g.Clear(D.Color.Transparent);
                        g.InterpolationMode = D.Drawing2D.InterpolationMode.HighQualityBicubic;
                        g.DrawImage(src, 0, 0, w, h);
                    }
                    var bits = canvas.LockBits(new D.Rectangle(0, 0, w, h), D.Imaging.ImageLockMode.ReadOnly,
                                               canvas.PixelFormat);
                    var bm = BitmapSource.Create(w, h, 96, 96, PixelFormats.Pbgra32, null, bits.Scan0, bits.Stride * h,
                                                 bits.Stride);
                    bm.Freeze();
                    canvas.UnlockBits(bits);
                    r[0].Add(Cut(bm, k));
                    int ms = ds != null && ds.Length >= 4 * i + 4 ? BitConverter.ToInt32(ds, i * 4) * 10 : 100;
                    times.Add(ms <= 0 ? 100 : ms);
                }
            }
        }
        if (r[0].Count == 0)
            throw new Exception();
        idle = installed.ContainsKey(k) && installed[k] == "奶蛙 · 捧腹大笑" ? 4 : 0;
        rows = r;
        delays = times;
        key = k;
        recorded=clips.ContainsKey(k);
        walking=false; strides=null;
        clipStart=System.Diagnostics.Stopwatch.GetTimestamp();
        StartCat();
        MeasurePet(rows[idle].Count>0?rows[idle][0]:rows[0][0]);
        ReleaseSheet();
        frame = row = left = 0;
        Tick();
        Save();
    }
    void Tick()
    {
        if(recorded){PlayRecording();return;}
        if(Roaming){CatTick();return;}
        int next = left > 0 ? action : idle;
        if (rows[next].Count == 0)
            next = 0;
        if (next != row)
        {
            row = next;
            frame = 0;
        }
        pic.Source = rows[row][frame];
        timer.Interval = TimeSpan.FromMilliseconds(delays.Count > 0 ? delays[frame] : row == 0 ? 155 : 115);
        frame = (frame + 1) % rows[row].Count;
        if (left > 0)
            left--;
    }
    void Play(int a)
    {
        if(Roaming){
            if(a==4)return;
            Pose(a==3||a==8?4:7);CatTick();return;
        }
        if (rows[a].Count > 0)
        {
            action = a;
            left = rows[a].Count * (a >= 11 ? 2 : 1);
            frame = 0;
            Tick();
        }
    }
    void Import(string file)
    {
        try
        {
            string ext = Path.GetExtension(file).ToLowerInvariant();
            if (ext == ".zip")
            {
                ImportZip(file);
                return;
            }
            if (ext != ".gif" && ext != ".png")
                throw new Exception("请选择 GIF 或 PNG");
            InstallImage(file);
        }
        catch (Exception e)
        {
            MessageBox.Show("导入失败，" + e.Message);
        }
    }
    MenuItem Item(string name, Action act)
    {
        var it = new MenuItem { Header = name };
        it.Click += delegate
        {
            act();
        };
        return it;
    }
    public Pet()
    {
        foreach (string sub in new[] { "Config", "Images", "Pets" })
            Directory.CreateDirectory(Path.Combine(dir, sub));
        if (!File.Exists(Path.Combine(dir, "LiquidGlass-LICENSE.txt")))
            File.WriteAllBytes(Path.Combine(dir, "LiquidGlass-LICENSE.txt"), ReadLicense());
        UnpackTool("Sprout-MIT.txt");
        UnpackTool("WebP-LICENSE.txt");
        InstallPersonalPets();

        Discover();
        WindowStyle = WindowStyle.None;
        AllowsTransparency = true;
        Background = Brushes.Transparent;
        Topmost = true;
        ShowInTaskbar = false;
        ResizeMode = ResizeMode.NoResize;
        stage.Children.Add(pic);
        stage.Children.Add(toy);
        SetupBond();
        ReadPrefs();
        AllowDrop = true;
        var area = SystemParameters.WorkArea;
        Left = area.Right - 200;
        Top = area.Bottom - 190;
        string id = Path.Combine(dir, "Pets", "cozy-nailoong", "spritesheet.webp");

        try
        {
            var s = File.ReadAllLines(Path.Combine(dir, "Config", "state"));
            id = s[0];
            if (id == "spitz") id="nailoong";
            if (id == "nailoong")
                id = @"Pets\cozy-nailoong\spritesheet.webp";
            if (id.StartsWith(@"Pets\") || id.StartsWith(@"Images\"))
                id = Path.Combine(dir, id);
            baseSize = double.Parse(s[1]);
            Left = double.Parse(s[2]);
            Top = double.Parse(s[3]);
        }
        catch
        {
        }
        Resize(baseSize);
        try
        {
            LoadPet(id);
        }
        catch
        {
            try
            {
                LoadPet(Path.Combine(dir, "Pets", "cozy-nailoong", "spritesheet.webp"));
            }
            catch
            {
                LoadPet("seedy");
            }
        }
        timer.Tick += delegate
        {
            Tick();
        };
        timer.Start();
        pic.RenderTransformOrigin = new Point(.5, .85);
        StartMotion();
        MouseEnter += delegate
        {
            Play(4);
        };
        Point press = new Point();
        bool clickPending = false, twice = false;
        singleClick.Tick += delegate { singleClick.Stop(); ShowTools(); };
        PreviewMouseRightButtonDown += delegate { singleClick.Stop(); };
        IsVisibleChanged += delegate { singleClick.Stop(); };
        MouseLeftButtonDown += (sender, e) =>
        {
            press = e.GetPosition(this);
            twice = e.ClickCount % 2 == 0 && singleClick.IsEnabled;
            singleClick.Stop();
            clickPending = CaptureMouse();
            Play(3);
        };
        LostMouseCapture += delegate { clickPending = false; };
        MouseMove += (sender, e) =>
        {
            if (!clickPending || e.LeftButton != System.Windows.Input.MouseButtonState.Pressed)
                return;
            var delta = e.GetPosition(this) - press;
            if (Math.Abs(delta.X) < SystemParameters.MinimumHorizontalDragDistance &&
                Math.Abs(delta.Y) < SystemParameters.MinimumVerticalDragDistance)
                return;
            clickPending = false;
            ReleaseMouseCapture();
            catPaused=true;
            try { DragMove(); }
            catch (InvalidOperationException) { }
            finally { catPaused=false; }
            Resize(baseSize);
            Save();
        };
        MouseLeftButtonUp += (sender, e) =>
        {
            if (!clickPending) return;
            clickPending = false;
            ReleaseMouseCapture();
            var delta = e.GetPosition(this) - press;
            if (IsMouseOver && Math.Abs(delta.X) < SystemParameters.MinimumHorizontalDragDistance &&
                Math.Abs(delta.Y) < SystemParameters.MinimumVerticalDragDistance)
                FinishClick(twice);
        };
        MouseWheel += (o, e) =>
        {
            double prev = size;
            Resize(baseSize + (e.Delta > 0 ? 12 : -12));
            if (prev <= 136 && size > 136 && delays.Count == 0 && rows[0][0].PixelWidth == 96)
            {
                try
                {
                    LoadPet(key);
                }
                catch (IOException)
                {
                }
            }
            Save();
        };
        Drop += (o, e) =>
        {
            var files = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (files != null && files.Length > 0)
                Import(files[0]);
        };
        var menu = new ContextMenu();
        ContextMenu = menu;
        SetupPlus(menu);
        SetupAlarm(menu);
        GlassMenu(menu);
        var walkItem = new MenuItem { Header = "桌面行走", IsCheckable = true, IsChecked = WalkEnabled,
                                      ToolTip = "允许支持行走的桌宠在桌面上自动移动" };
        walkItem.Click += delegate { SetWalking(walkItem.IsChecked); };
        menu.Items.Add(walkItem);
        StartupMenu(menu);
        menu.Items.Add(Item("导入 GIF / PNG…", delegate {
            var dlg = new Microsoft.Win32.OpenFileDialog { Filter = "图片|*.gif;*.png" };
            if (dlg.ShowDialog(this) == true)
                Import(dlg.FileName);
        }));
        menu.Items.Add(Item("导入桌宠 ZIP…", delegate {
            var dlg = new Microsoft.Win32.OpenFileDialog { Filter = "桌宠包|*.zip" };
            if (dlg.ShowDialog(this) == true)
                Import(dlg.FileName);
        }));
        menu.Items.Add(pets);
        string[] titles = { "小黑猫", "小芽", "火球", "零号", "狮子 · Lion", "熊猫 · Panda", "波斯猫 · Persian", "青蛙 · Frog", "杰克罗素梗 · Jack Russell" };

        foreach (string name in names)
        {
            string k = name;
            pets.Items.Add(Item(titles[Array.IndexOf(names, k)], () => LoadPet(k)));
        }
        foreach (var pair in installed)
            AddPet(pair.Key);
        foreach (string ext in new[] { "gif", "png" })
        {
            string file = Path.Combine(dir, "Images", "mine." + ext);
            var it = Item("我的 " + ext.ToUpper(), () => Import(file));
            pets.Items.Add(it);
            pets.SubmenuOpened += delegate
            {
                it.IsEnabled = File.Exists(file);
            };
        }
        var clip = Item("我的视频", () =>
                                    {
                                        try
                                        {
                                            LoadPet(Path.Combine(dir, "Images", "mine.clip"));
                                        }
                                        catch
                                        {
                                            MessageBox.Show("无法读取视频桌宠");
                                        }
                                    });
        if (File.Exists(Path.Combine(dir, "Images", "mine.clip"))) pets.Items.Add(clip);
        pets.SubmenuOpened += delegate
        {
            clip.IsEnabled = File.Exists(Path.Combine(dir, "Images", "mine.clip"));
        };
        SetupUpdates(menu);
        menu.Items.Add(Item("使用说明", ShowHelp));
        menu.Items.Add(Item("退出", Close));
    }
    [STAThread]
    static void Main()
    {
        bool first;
        using (var instance = new System.Threading.Mutex(false, @"Local\SproutBuddy_31BEF6A5", out first))
        {
            if (!first)
                return;
            System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
            RenderOptions.ProcessRenderMode = System.Windows.Interop.RenderMode.SoftwareOnly;
            var app = new Application();
            try
            {
                app.Run(new Pet());
            }
            catch (Exception e)
            {
                MessageBox.Show("请将 Sprout.exe 放到可写的文件夹。" + e.Message);
            }
        }
    }
}
