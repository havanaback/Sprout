using System;
using System.IO;
using System.Net;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Threading;
partial class Pet
{
    const string releases = "https://github.com/havanaback/Sprout/releases";
    const string latestApi = "https://api.github.com/repos/havanaback/Sprout/releases/latest";
    static readonly Version localVersion = typeof(Pet).Assembly.GetName().Version;
    public class ReleaseInfo
    {
        public DownloadAsset[] assets { get; set; }
        public string tag_name { get; set; }
        public string body { get; set; }
        public bool draft { get; set; }
        public bool prerelease { get; set; }
    }
    Window updateWindow;
    bool checking;
    string snoozed;
    static bool Newer(ReleaseInfo release)
    {
        Version v;
        return release != null && !release.draft && !release.prerelease &&
               Version.TryParse((release.tag_name ?? "").TrimStart('v', 'V'), out v) && v > localVersion;
    }
    static HttpWebRequest GitHubRequest(string url)
    {
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        var r = (HttpWebRequest)WebRequest.Create(url);
        r.UserAgent = "Sprout-Desktop/" + localVersion.ToString(3);
        r.Proxy = WebRequest.GetSystemWebProxy();
        r.Timeout = r.ReadWriteTimeout = 9000;
        r.KeepAlive = false;
        r.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
        r.CachePolicy = new System.Net.Cache.RequestCachePolicy(System.Net.Cache.RequestCacheLevel.NoCacheNoStore);
        return r;
    }
    static ReleaseInfo ParseRelease(string json)
    {
        ReleaseInfo info;
        try
        {
            info = new JavaScriptSerializer().Deserialize<ReleaseInfo>(json);
        }
        catch (ArgumentException)
        {
            throw new InvalidDataException();
        }
        catch (InvalidOperationException)
        {
            throw new InvalidDataException();
        }
        Version v;
        if (info == null || info.draft || info.prerelease ||
            !Version.TryParse((info.tag_name ?? "").TrimStart('v', 'V'), out v))
            throw new InvalidDataException();
        return info;
    }
    static ReleaseInfo ApiRelease(string endpoint)
    {
        var request = GitHubRequest(endpoint);
        request.Accept = "application/vnd.github+json";
        using (var response = request.GetResponse()) using (
            var reader = new StreamReader(response.GetResponseStream())) return ParseRelease(reader.ReadToEnd());
    }
    static ReleaseInfo ReleaseRedirect()
    {
        var req = GitHubRequest(releases + "/latest");
        req.AllowAutoRedirect = false;
        using (var response = (HttpWebResponse)req.GetResponse())
        {
            Uri destination;
            if (!Uri.TryCreate(req.RequestUri, response.Headers["Location"], out destination) ||
                !destination.AbsoluteUri.StartsWith(releases + "/tag/", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException();
            string tag = destination.Segments[destination.Segments.Length - 1];
            Version v;
            if (!Version.TryParse(tag.TrimStart('v', 'V'), out v))
                throw new InvalidDataException();
            var result = new ReleaseInfo { tag_name = tag };
            if (!Newer(result))
                return result;
            try
            {
                return ApiRelease(latestApi.Replace("/latest", "/tags/") + tag);
            }
            catch (WebException)
            {
                return result;
            }
            catch (InvalidDataException)
            {
                return result;
            }
        }
    }
    static ReleaseInfo Latest()
    {
        Exception problem;
        try
        {
            return ApiRelease(latestApi);
        }
        catch (WebException e)
        {
            problem = e;
        }
        catch (InvalidDataException e)
        {
            problem = e;
        }
        var http = problem as WebException;
        if (http != null && http.Response != null)
        {
            try
            {
                return ReleaseRedirect();
            }
            catch (WebException)
            {
                throw problem;
            }
            catch (InvalidDataException)
            {
                throw problem;
            }
        }
        // Retry transient failures alongside the GitHub release redirect.
        var fallback = Task.Run(() =>
                                {
                                    try
                                    {
                                        return ReleaseRedirect();
                                    }
                                    catch (WebException)
                                    {
                                        return null;
                                    }
                                    catch (InvalidDataException)
                                    {
                                        return null;
                                    }
                                });
        var retry = Task.Run(() =>
                             {
                                 System.Threading.Thread.Sleep(500);
                                 try
                                 {
                                     return ApiRelease(latestApi);
                                 }
                                 catch (WebException)
                                 {
                                     return null;
                                 }
                                 catch (InvalidDataException)
                                 {
                                     return null;
                                 }
                             });
        int first = Task.WaitAny(fallback, retry);
        var result = first == 0 ? fallback.Result ?? retry.Result : retry.Result ?? fallback.Result;
        if (result == null)
            throw problem;
        return result;
    }
    static string UpdateError(Exception error)
    {
        var e = error as WebException;
        if (e == null)
            return error is InvalidDataException ? "GitHub 返回的版本信息不完整，请稍后重试。"
                                                 : "检查未完成，请稍后重试。";
        var response = e.Response as HttpWebResponse;
        if (response != null)
        {
            int code = (int)response.StatusCode;
            if (code == 429 || code == 403 && response.Headers["X-RateLimit-Remaining"] == "0")
                return "GitHub 请求次数已达上限，请稍后再试。";
            if (code == 404)
                return "未找到公开发布的正式版本。";
            return "GitHub 返回 HTTP " + code + "，请稍后重试。";
        }
        switch (e.Status)
        {
        case WebExceptionStatus.Timeout:
            return "连接 GitHub 超时，请检查网络后重试。";
        case WebExceptionStatus.NameResolutionFailure:
            return "无法解析 GitHub 域名，请检查网络或 DNS。";
        case WebExceptionStatus.TrustFailure:
            return "GitHub 证书验证失败，请检查系统时间。";
        case WebExceptionStatus.SecureChannelFailure:
            return "无法建立安全连接，请检查网络或系统代理。";
        default:
            return "GitHub 连接中断，请检查网络或系统代理。";
        }
    }
    void SetupUpdates(ContextMenu menu)
    {
        menu.Items.Add(Item("检查更新…", () => CheckVersion(true)));
        if (Application.Current.ShutdownMode == ShutdownMode.OnExplicitShutdown)
            return;
        var clock = new DispatcherTimer { Interval = TimeSpan.FromMinutes(30) };
        clock.Tick += delegate
        {
            CheckVersion(false);
        };
        ContentRendered += delegate
        {
            if (!clock.IsEnabled)
            {
                clock.Start();
                CheckVersion(false);
            }
        };
        Closed += delegate
        {
            clock.Stop();
        };
    }
    Border progressShell, progressInk;
    Grid updateSymbol;
    TextBlock updateHeading, updateNote;
    StackPanel updateActions;
    ScrollViewer changeLog;
    static void Tween(FrameworkElement element, double to, int ms)
    {
        double from = element.ActualWidth > 0 ? element.ActualWidth : 0;
        element.BeginAnimation(FrameworkElement.WidthProperty, null);
        element.Width = to;
        element.BeginAnimation(FrameworkElement.WidthProperty, new System.Windows.Media.Animation.DoubleAnimation(
                                                                   from, to, TimeSpan.FromMilliseconds(ms)) {
            EasingFunction =
                new System.Windows.Media.Animation.CubicEase { EasingMode =
                                                                   System.Windows.Media.Animation.EasingMode.EaseOut },
            FillBehavior = System.Windows.Media.Animation.FillBehavior.Stop
        });
    }
    void MakeUpdateWindow()
    {
        var a = SystemParameters.WorkArea;
        var w = new Window { Owner = this,
                             Title = "Sprout · 检查更新",
                             Topmost = true,
                             ShowInTaskbar = false,
                             WindowStyle = WindowStyle.None,
                             AllowsTransparency = true,
                             Background = Brushes.Transparent,
                             ResizeMode = ResizeMode.NoResize,
                             FontFamily = new FontFamily("Microsoft YaHei UI"),
                             Width = Math.Min(424, a.Width),
                             SizeToContent = SizeToContent.Height,
                             MaxHeight = a.Height };
        updateWindow = w;
        var card = new StackPanel();
        w.Content =
            new Border { Margin = new Thickness(20),
                         Padding = new Thickness(24, 24, 24, 19),
                         CornerRadius = new CornerRadius(24),
                         Background = Brushes.White,
                         Child = card,
                         Effect = new System.Windows.Media.Effects.DropShadowEffect { Opacity = .18, BlurRadius = 20,
                                                                                      ShadowDepth = 4 } };
        var area = new Grid { Height = 54 };
        progressInk = new Border { Background = Brushes.Black, HorizontalAlignment = HorizontalAlignment.Left,
                                   Width = 0, CornerRadius = new CornerRadius(8) };
        progressShell = new Border { Height = 14, Width = 0, Background = Mist, CornerRadius = new CornerRadius(8),
                                     Child = progressInk };
        area.Children.Add(progressShell);
        updateSymbol = new Grid { Width = 50, Height = 50, Background = Brushes.Transparent };
        area.Children.Add(updateSymbol);
        card.Children.Add(area);
        updateHeading = Caption("", 17);
        updateHeading.TextAlignment = TextAlignment.Center;
        updateHeading.Margin = new Thickness(0, 7, 0, 3);
        card.Children.Add(updateHeading);
        updateNote = Caption("", 13);
        updateNote.TextAlignment = TextAlignment.Center;
        updateNote.Foreground = Brushes.DimGray;
        updateNote.LineHeight = 20;
        card.Children.Add(updateNote);
        changeLog = new ScrollViewer { MaxHeight = Math.Max(45, Math.Min(210, a.Height - 320)),
                                       VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                                       Visibility = Visibility.Collapsed };
        card.Children.Add(changeLog);
        updateActions =
            new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center,
                             Margin = new Thickness(0, 7, 0, 0) };
        card.Children.Add(updateActions);
        w.SizeChanged += delegate
        {
            w.Left = a.Left + (a.Width - w.ActualWidth) / 2;
            w.Top = a.Top + (a.Height - w.ActualHeight) / 2;
        };
        w.MouseLeftButtonDown += (o, e) =>
        {
            if (e.ButtonState == System.Windows.Input.MouseButtonState.Pressed)
                w.DragMove();
        };
        w.KeyDown += (o, e) =>
        {
            if (e.Key == System.Windows.Input.Key.Escape && !downloading)
                w.Close();
        };
        w.Closing += (o, e) =>
        {
            if (downloading && !shuttingDown)
                e.Cancel = true;
        };
        w.Closed += delegate
        {
            if (updateWindow == w)
                updateWindow = null;
        };
    }
    void Symbol(string icon)
    {
        progressInk.BeginAnimation(FrameworkElement.WidthProperty, null);
        progressInk.Width = 0;
        Tween(progressShell, 0, 180);
        updateSymbol.Children.Clear();
        updateSymbol.Children.Add(new System.Windows.Shapes.Ellipse { Fill = Brushes.Black });
        var mark = new System.Windows.Shapes.Path { Data = Geometry.Parse(icon == "ok" ? "M15,25 L22,32 35,17"
                                                                          : icon == "error"
                                                                              ? "M25,14 L25,27 M25,35 L25,35.2"
                                                                              : "M25,13 V32 M16,24 L25,33 34,24"),
                                                    Stroke = Brushes.White,
                                                    StrokeThickness = 3.6,
                                                    StrokeLineJoin = PenLineJoin.Round,
                                                    StrokeStartLineCap = PenLineCap.Round,
                                                    StrokeEndLineCap = PenLineCap.Round };
        updateSymbol.Children.Add(mark);
        updateSymbol.Visibility = Visibility.Visible;
        updateSymbol.RenderTransformOrigin = new Point(.5, .5);
        var scale = new ScaleTransform();
        updateSymbol.RenderTransform = scale;
        var pop = new System.Windows.Media.Animation.DoubleAnimation(
            .2, 1, TimeSpan.FromMilliseconds(315)) { EasingFunction = new System.Windows.Media.Animation.BackEase {
            Amplitude = .55, EasingMode = System.Windows.Media.Animation.EasingMode.EaseOut
        } };
        scale.BeginAnimation(ScaleTransform.ScaleXProperty, pop);
        scale.BeginAnimation(ScaleTransform.ScaleYProperty, pop);
    }
    void Meter(int value)
    {
        double width = Math.Min(264, updateWindow.Width - 96);
        updateSymbol.Visibility = Visibility.Collapsed;
        if (progressShell.Width != width)
            Tween(progressShell, width, 220);
        if (value < 0)
        {
            var pulse = new System.Windows.Media.Animation.DoubleAnimation(22, width, TimeSpan.FromMilliseconds(900)) {
                AutoReverse = true, RepeatBehavior = System.Windows.Media.Animation.RepeatBehavior.Forever
            };
            progressInk.BeginAnimation(FrameworkElement.WidthProperty, pulse);
            updateHeading.Text = "正在检查更新…";
        }
        else
        {
            Tween(progressInk, width * value / 100, 110);
            updateHeading.Inlines.Clear();
            updateHeading.Inlines.Add(new System.Windows.Documents.Run(
                "正在下载  ") { Foreground = Brushes.Gray, FontWeight = FontWeights.Normal });
            updateHeading.Inlines.Add(new System.Windows.Documents.Run(
                value + "%") { Foreground = Brushes.Black, FontWeight = FontWeights.Bold });
        }
    }
    void UpdatePanel(string title, string detail, string notes, ReleaseInfo release, bool failed = false)
    {
        if (updateWindow == null)
            MakeUpdateWindow();
        var w = updateWindow;
        updateHeading.Text = title;
        updateNote.Text = detail;
        updateActions.Children.Clear();
        changeLog.Visibility = notes == "" ? Visibility.Collapsed : Visibility.Visible;
        if (notes != "")
        {
            var content = Caption(notes, 13);
            content.LineHeight = 21;
            changeLog.Content = content;
            changeLog.ScrollToHome();
        }
        if (title == "正在检查更新…")
            Meter(-1);
        else
            Symbol(failed ? "error" : release == null ? "ok" : "download");
        updateActions.Children.Add(Choice(release != null ? "稍后" : "关闭", w.Close));
        if (failed)
            updateActions.Children.Add(Choice("重试",
                                              () =>
                                              {
                                                  w.Close();
                                                  CheckVersion(true);
                                              },
                                              true));
        if (release != null)
        {
            snoozed = release.tag_name;
            updateActions.Children.Add(Choice("立即更新", () => SaveUpdate(release, updateNote, updateActions), true));
        }
        if (!w.IsVisible)
            w.Show();
    }
    async void CheckVersion(bool manual)
    {
        if (!IsVisible)
            return;
        if (updateWindow != null)
        {
            if (manual)
                updateWindow.Activate();
            return;
        }
        if (manual)
            UpdatePanel("正在检查更新…", "正在连接 GitHub Releases…", "", null);
        if (checking)
            return;
        checking = true;
        try
        {
            var r = await Task.Run(() => Latest());
            if (shuttingDown)
                return;
            bool show = updateWindow != null;
            if (Newer(r) && (show || IsVisible && snoozed != r.tag_name))
            {
                string body = (r.body ?? "")
                                  .Split(new[] { "### SHA-256" }, StringSplitOptions.None) [0]
                                  .Trim()
                                  .Replace("**", "")
                                  .Replace("## ", "");
                UpdatePanel("发现新版本 " + r.tag_name,
                            "当前版本 " + localVersion.ToString(3) + "  →  新版本 " + r.tag_name, body, r);
            }
            else if (show)
                UpdatePanel("暂无可用更新", "当前版本 " + localVersion.ToString(3) + "   ·   GitHub " + r.tag_name, "",
                            null);
        }
        catch (Exception e)
        {
            if (updateWindow != null && !shuttingDown)
                UpdatePanel("检查未完成", UpdateError(e), "", null, true);
        }
        finally
        {
            checking = false;
        }
    }
}
