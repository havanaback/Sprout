using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
partial class Pet
{
    static string exe = typeof(Pet).Assembly.Location;
    static string LinkTarget(string path, bool create)
    {
        dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
        dynamic link = shell.CreateShortcut(path);
        if (create)
        {
            link.TargetPath = exe;
            link.WorkingDirectory = Path.GetDirectoryName(exe);
            link.Arguments = "";
            link.Description = "Sprout 桌宠";
            link.Save();
        }
        return link.TargetPath;
    }
    static void ChangeStartup(string path, bool enabled)
    {
        if (enabled)
        {
            LinkTarget(path, true);
            if (!File.Exists(path) || !string.Equals(LinkTarget(path, false), exe, StringComparison.OrdinalIgnoreCase))
                throw new IOException("快捷方式未创建成功。");
        }
        else
            File.Delete(path);
    }
    void StartupMenu(ContextMenu menu)
    {
        string path =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup), "Sprout-DesktopPet.lnk");
        var item =
            new MenuItem { Header = "开机自启动", IsCheckable = true, ToolTip = "登录当前 Windows 账户后自动运行" };
        menu.Items.Add(item);
        if(Application.Current.ShutdownMode!=ShutdownMode.OnExplicitShutdown && Get("startupChoice")=="")
        {
            try
            {
                if(!File.Exists(path)) ChangeStartup(path,true);
                if(string.Equals(LinkTarget(path,false),exe,StringComparison.OrdinalIgnoreCase)){
                    Put("startupChoice",1);Commit();
                }
            }
            catch(Exception e){item.ToolTip="自启动未启用："+e.Message;}
        }
        menu.Opened += delegate
        {
            item.IsChecked = File.Exists(path);
            if (item.IsChecked)
                try
                {
                    if (!string.Equals(LinkTarget(path, false), exe, StringComparison.OrdinalIgnoreCase))
                        item.IsChecked = false;
                }
                catch
                {
                }
        };
        item.Click += delegate
        {
            try
            {
                ChangeStartup(path, item.IsChecked);
                Put("startupChoice",item.IsChecked?1:0);Commit();
            }
            catch (Exception e)
            {
                item.IsChecked = !item.IsChecked;
                MessageBox.Show("无法修改开机自启动。" + e.Message);
            }
        };
    }
}
