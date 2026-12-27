using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Controls;

partial class Pet
{
    public class DownloadAsset
    {
        public string name { get; set; }
        public string browser_download_url { get; set; }
        public string digest { get; set; }
        public long size { get; set; }
    }
    static DownloadAsset FindPackage(ReleaseInfo info)
    {
        var file = info.assets == null ? null : info.assets.SingleOrDefault(a => a.name == "Sprout.exe");
        string url = releases + "/download/" + Uri.EscapeDataString(info.tag_name) + "/Sprout.exe";
        if (file == null || file.browser_download_url != url || file.size < 1 || file.size > 40000000 ||
            string.IsNullOrEmpty(file.digest))
            throw new InvalidDataException("发布包信息不完整");
        return file;
    }
    static void SaveVerified(DownloadAsset asset, string destination, IProgress<int> progress)
    {
        string temp = destination + "." + Guid.NewGuid().ToString("N") + ".part";
        try
        {
            var request = GitHubRequest(asset.browser_download_url);
            request.UserAgent = "Sprout-Desktop";
            request.Timeout = 60000;
            request.ReadWriteTimeout = 120000;
            using (var response = request.GetResponse()) using (var input = response.GetResponseStream()) using (
                var output = new FileStream(temp, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None))
            {
                byte[] buffer = new byte[65536];
                int n, previous = -1;
                while ((n = input.Read(buffer, 0, buffer.Length)) > 0)
                {
                    if (output.Length + n > asset.size)
                        throw new InvalidDataException("下载长度异常");
                    output.Write(buffer, 0, n);
                    int percent = (int)(output.Length * 100 / asset.size);
                    if (percent != previous)
                    {
                        previous = percent;
                        progress.Report(percent);
                    }
                }
                output.Position = 0;
                using (var sha = SHA256.Create())
                {
                    string actual =
                        "sha256:" + BitConverter.ToString(sha.ComputeHash(output)).Replace("-", "").ToLowerInvariant();
                    if (output.Length != asset.size || asset.digest != actual)
                        throw new InvalidDataException("SHA-256 校验失败");
                }
            }
            File.Move(temp, destination);
        }
        finally
        {
            if (File.Exists(temp))
                File.Delete(temp);
        }
    }
    bool downloading;
    async void SaveUpdate(ReleaseInfo info, TextBlock status, StackPanel actions)
    {
        if (downloading)
            return;
        var dialog =
            new Microsoft.Win32.SaveFileDialog { Title = "保存新版桌宠到空闲位置", Filter = "Sprout 程序|*.exe",
                                                 FileName = "Sprout-" + info.tag_name + ".exe" };
        if (dialog.ShowDialog(updateWindow) != true)
            return;
        if (File.Exists(dialog.FileName))
        {
            status.Text = "请选择新文件名，防止覆盖已有程序。";
            return;
        }
        downloading = true;
        actions.IsEnabled = false;
        try
        {
            changeLog.Visibility = Visibility.Collapsed;
            actions.Visibility = Visibility.Collapsed;
            Meter(0);
            status.Text = "正在连接 GitHub Releases…";
            if (info.assets == null)
                info = await Task.Run(() => ApiRelease(latestApi.Replace("/latest", "/tags/") + info.tag_name));
            var asset = FindPackage(info);
            status.Text = "Sprout " + info.tag_name;
            var progress = new Progress<int>(p =>
                                             {
                                                 if (downloading && updateWindow != null)
                                                     Meter(Math.Min(99, p));
                                             });
            await Task.Run(() => SaveVerified(asset, dialog.FileName, progress));
            if (shuttingDown || updateWindow == null)
                return;
            Meter(100);
            await Task.Delay(320);
            if (shuttingDown || updateWindow == null)
                return;
            Symbol("ok");
            updateHeading.Text = "下载完成";
            status.Text = "校验通过，已保存至 " + dialog.FileName +
                          "。请退出旧版，将新文件改名为 Sprout.exe 并替换旧程序，保留 SproutData。";
            actions.Children.Clear();
            actions.Children.Add(Choice("关闭", updateWindow.Close));
        }
        catch (Exception e)
        {
            if (shuttingDown || updateWindow == null)
                return;
            Symbol("error");
            updateHeading.Text = "下载未完成";
            actions.Children.Clear();
            actions.Children.Add(Choice("关闭", updateWindow.Close));
            actions.Children.Add(Choice("重试", () => SaveUpdate(info, status, actions), true));
            status.Text = e is WebException ? UpdateError(e) : e.Message;
        }
        finally
        {
            downloading = false;
            actions.Visibility = Visibility.Visible;
            actions.IsEnabled = true;
        }
    }
}
