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
                using (var ms = new MemoryStream(bytes))
                {
                    var b = BitmapFrame.Create(ms, BitmapCreateOptions.DelayCreation, BitmapCacheOption.None);
                    if (b.PixelWidth != 1536 || (b.PixelHeight != 1872 && b.PixelHeight != 2288))
                        throw new Exception("动作图应为 1536×1872 或 1536×2288");
                }
                string hash;
                using (var sha = System.Security.Cryptography.SHA256.Create()) hash =
                    BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "");
                string folder = Path.Combine(dir, "Pets", hash), path = Path.Combine(folder, "spritesheet.webp");
                if (installed.ContainsKey(path))
                {
                    LoadPet(path);
                    return;
                }
                Directory.CreateDirectory(folder);
                try
                {
                    File.WriteAllBytes(path, bytes);
                    installed[path] = title;
                    LoadPet(path);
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
                installed[path] = m.Success ? m.Groups[1].Value : Path.GetFileName(folder);
            }
            catch
            {
            }
        }
    }
    string[] names = { "p0", "p1", "p2", "p3", "p4", "p5", "p6", "p7", "p8" };
    string dir = Path.Combine(Path.GetDirectoryName(typeof(Pet).Assembly.Location), "SproutData");
    string Guide()
    {
        string path = Path.Combine(dir, "Sprout使用说明-v1.3.2.pdf");
        if (!File.Exists(path))
            using (var src = typeof(Pet).Assembly.GetManifestResourceStream("manual.pdf")) using (
                var dst = new FileStream(path, FileMode.CreateNew, FileAccess.Write)) src.CopyTo(dst);
        return path;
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
            File.WriteAllLines(
                Path.Combine(dir, "Config", "state"),
                new[] { key.StartsWith(dir, StringComparison.OrdinalIgnoreCase) ? key.Substring(dir.Length).TrimStart(Path.DirectorySeparatorChar) : key,
                        size.ToString(), Left.ToString(), Top.ToString() });
        }
        catch
        {
        }
    }
    void Resize(double s)
    {
        size = Math.Min(420, Math.Max(60, s));
        Width = Height = size;
        pic.Width = pic.Height = size * .85;
        var a = SystemParameters.WorkArea;
        Left = Math.Max(a.Left, Math.Min(a.Right - size, Left));
        Top = Math.Max(a.Top, Math.Min(a.Bottom - size, Top));
    }
    void LoadPet(string k)
    {
        var r = new List<BitmapSource>[11];
        for (int i = 0; i < 11; i++)
            r[i] = new List<BitmapSource>();
        var times = new List<int>();
        if (installed.ContainsKey(k) || Array.IndexOf(names, k) >= 0)
        {
            using (var st = installed.ContainsKey(k) ? File.OpenRead(k)
                                                     : typeof(Pet).Assembly.GetManifestResourceStream(k + ".png"))
            {
                var b = BitmapFrame.Create(st, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
                if (b.PixelWidth != 1536 || b.PixelHeight % 208 != 0)
                    throw new Exception();
                for (int y = 0; y < Math.Min(11, b.PixelHeight / 208); y++)
                    for (int x = 0; x < 8; x++)
                    {
                        var c = new CroppedBitmap(b, new Int32Rect(x * 192, y * 208, 192, 208));
                        var p = new FormatConvertedBitmap(c, PixelFormats.Bgra32, null, 0);
                        byte[] data = new byte[192 * 208 * 4];
                        p.CopyPixels(data, 768, 0);
                        int count = 0;
                        for (int j = 3; j < data.Length; j += 4)
                            if (data[j] > 32)
                                count++;
                        if (count > 100)
                            r[y].Add(c);
                    }
            }
        }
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
                double scale = Math.Min(1, Math.Min(640.0 / Math.Max(src.Width, src.Height),
                                                    Math.Sqrt(32000000.0 / n / src.Width / src.Height)));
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
                    r[0].Add(bm);
                    int ms = ds != null && ds.Length >= 4 * i + 4 ? BitConverter.ToInt32(ds, i * 4) * 10 : 100;
                    times.Add(ms <= 0 ? 100 : ms);
                }
            }
        }
        if (r[0].Count == 0)
            throw new Exception();
        idle = 0;
        rows = r;
        delays = times;
        key = k;
        frame = row = left = 0;
        Tick();
        Save();
    }
    void Tick()
    {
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
        if (rows[a].Count > 0)
        {
            action = a;
            left = rows[a].Count;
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
            string path = Path.Combine(dir, "Images", "mine" + ext);
            LoadPet(file);
            if (!String.Equals(path, file, StringComparison.OrdinalIgnoreCase))
                File.Copy(file, path, true);
            key = path;
            Save();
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
        Guide();
        Discover();
        WindowStyle = WindowStyle.None;
        AllowsTransparency = true;
        Background = Brushes.Transparent;
        Topmost = true;
        ShowInTaskbar = false;
        ResizeMode = ResizeMode.NoResize;
        Content = pic;
        AllowDrop = true;
        var area = SystemParameters.WorkArea;
        Left = area.Right - 200;
        Top = area.Bottom - 190;
        string id = "p0";
        try
        {
            var s = File.ReadAllLines(Path.Combine(dir, "Config", "state"));
            id = s[0];
            if (id.StartsWith(@"Pets\") || id.StartsWith(@"Images\"))
                id = Path.Combine(dir, id);
            size = double.Parse(s[1]);
            Left = double.Parse(s[2]);
            Top = double.Parse(s[3]);
        }
        catch
        {
        }
        Resize(size);
        try
        {
            LoadPet(id);
        }
        catch
        {
            LoadPet("p0");
        }
        timer.Tick += delegate
        {
            Tick();
        };
        timer.Start();
        pic.RenderTransformOrigin = new Point(.5, .85);
        var pulse = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(40) };
        pulse.Tick += delegate
        {
            double t = Math.Sin(Environment.TickCount * .003);
            var tr = new TransformGroup();
            if (delays.Count == 1)
            {
                tr.Children.Add(new ScaleTransform(1 - .018 * t, 1 + .03 * t));
                tr.Children.Add(new RotateTransform(IsMouseOver ? 6 : 1.8 * t));
            }
            tr.Children.Add(new TranslateTransform(0, size * .023 * t));
            pic.RenderTransform = tr;
        };
        pulse.Start();
        MouseEnter += delegate
        {
            Play(4);
        };
        MouseLeftButtonDown += delegate
        {
            Play(3);
            try
            {
                DragMove();
            }
            catch
            {
            }
            Save();
        };
        MouseWheel += (o, e) =>
        {
            Resize(size + (e.Delta > 0 ? 12 : -12));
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
        SetupAlarm(menu);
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
        string[] labelsPet = { "小芽", "桃桃", "橘子", "冰糖", "芋泥", "红豆", "薄荷", "布丁", "米糕" };
        foreach (string name in names)
        {
            string k = name;
            pets.Items.Add(Item(labelsPet[Array.IndexOf(names, k)], () => LoadPet(k)));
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
        var acts = new MenuItem { Header = "播放动作" };
        menu.Items.Add(acts);
        string[] labels = { "向右跑", "向左跑", "挥手", "跳跃", "惊讶", "等待", "工作", "开心", "翻滚", "休息" };
        for (int i = 1; i < 11; i++)
        {
            int a = i;
            acts.Items.Add(Item(labels[i - 1], () => Play(a)));
        }
        menu.Opened += delegate
        {
            acts.IsEnabled = delays.Count == 0;
            for (int i = 1; i < 11; i++)
                ((MenuItem)acts.Items[i - 1]).Visibility =
                    rows[i].Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        };
        menu.Items.Add(Item("使用说明 PDF", delegate {
            try
            {
                System.Diagnostics.Process.Start(Guide());
            }
            catch
            {
                MessageBox.Show("请在 SproutData 中打开说明书。");
            }
        }));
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




