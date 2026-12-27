using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Documents;
partial class Pet
{
    Window help;
    void ShowHelp()
    {
        if (help != null)
        {
            help.Activate();
            return;
        }
        var area = SystemParameters.WorkArea;
        var w = new Window { Title = "Sprout · 使用说明",
                             Owner = this,
                             Topmost = true,
                             ShowInTaskbar = false,
                             WindowStyle = WindowStyle.None,
                             AllowsTransparency = true,
                             Background = Brushes.Transparent,
                             ResizeMode = ResizeMode.NoResize,
                             FontFamily = new FontFamily("Microsoft YaHei UI"),
                             Width = Math.Min(556, area.Width),
                             Height = Math.Min(698, area.Height) };
        help = w;
        w.Left = area.Left + (area.Width - w.Width) / 2;
        w.Top = area.Top + (area.Height - w.Height) / 2;
        w.Closed += delegate
        {
            help = null;
        };
        var root = new DockPanel();
        w.Content =
            new Border { Margin = new Thickness(18),
                         Padding = new Thickness(24, 18, 18, 16),
                         Background = Brushes.White,
                         CornerRadius = new CornerRadius(24),
                         Child = root,
                         Effect = new System.Windows.Media.Effects.DropShadowEffect { Opacity = .23, BlurRadius = 16,
                                                                                      ShadowDepth = 3 } };
        var top = new DockPanel { Margin = new Thickness(0, 0, 6, 8) };
        var close = Choice("关闭", w.Close);
        close.IsCancel = true;
        close.VerticalAlignment = VerticalAlignment.Center;
        DockPanel.SetDock(close, Dock.Right);
        top.Children.Add(close);
        var title = Caption("使用说明", 22);
        title.MouseLeftButtonDown += delegate
        {
            if (System.Windows.Input.Mouse.LeftButton == System.Windows.Input.MouseButtonState.Pressed)
                w.DragMove();
        };
        top.Children.Add(title);
        DockPanel.SetDock(top, Dock.Top);
        root.Children.Add(top);
        var footer = Caption("Sprout   /   v2.2.7     ·     Windows 便携版", 12);
        footer.Foreground = Brushes.DimGray;
        footer.Margin = new Thickness(0, 14, 0, 0);
        DockPanel.SetDock(footer, Dock.Bottom);
        root.Children.Add(footer);
        var body = new StackPanel { Margin = new Thickness(0, 0, 12, 0) };
        root.Children.Add(new ScrollViewer { Content = body, VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                                             HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled });
        Action<string, string> section = delegate(string heading, string text)
        {
            var h = Caption(heading, 16);
            h.Margin = new Thickness(0, 12, 0, 4);
            body.Children.Add(h);
            var t = Caption(text, 14);
            t.LineHeight = 24;
            t.Margin = new Thickness(0, 0, 0, 4);
            body.Children.Add(t);
        };
        var terms = Caption("本自用整合版仅供个人学习、技术研究与非商业体验。未经相关权利人授权，不得用于销售、付费分" +
                                "发、商业推广或其他营利活动。独立授权的代码和组件仍按各自许可证使用。",
                            14);

        terms.LineHeight = 24;
        terms.Margin = new Thickness(15, 11, 15, 11);
        body.Children.Add(new Border { Background = Mist, CornerRadius = new CornerRadius(14), Child = terms });
        section("穿衣与带伞提醒", "默认通过 ipwho.is 按公网 IP 估算城市，用城市附近坐标向 Open-Meteo 查询天气。预报有雨时提醒带伞，高温或低温时提醒穿衣。右键进入陪伴桌宠可纠正城市或关闭天气提醒。点「知道啦」才收起，未确认时重启仍会显示。");
        section("亲密度与成长", "右键取消勾选「桌面行走」可停止自动移动，仍可手动拖动。鼠标悬停在桌宠上时，头顶才显示亲密度，范围 0–1000。满值时比滚轮设定的基础大小大 40%。主动互动加 1，完成照顾任务或专注加 3。桌宠撒娇时可直接回应或点稍后。");
        section("新伙伴", "右键切换狮子、熊猫、波斯猫、青蛙或杰克罗素梗。休息日与下班提示会在 7 秒后收起。");
        section("小黑猫", "右键 → 切换桌宠 → 小黑猫。它会追着黑点跑、坐下、伸懒腰和打盹。交互、专注或收到提醒时暂停移动。");
        section("检查更新", "启动及运行期间每 30 分钟检查一次 GitHub Releases。也可以右键手动检查。“立即更新”在软件内下载并校验文件，保存后退出旧版，替换 Sprout.exe，保留 SproutData。");
        section("桌宠操作", "双击桌宠随机聊天、求摸摸、喂水或喂饭。按住左键拖动，滚轮缩放。右键可切换桌宠或退出。左键单击桌宠后，点声波让桌宠说句话。60 条土味情话和 60 条网络热梗随机播放，一轮内不重复。");
        section("右键菜单", "说话气泡和工资条优先显示在桌宠嘴边，左右空间不足时改用上下位置。设置月薪与工时后，工资条每秒更新今日估算收入和下班剩余分钟、秒数。Ctrl + Alt + H 隐藏或恢复。");
        section("循环提醒",
                "左键单击桌宠后点铅笔，填写内容和间隔分钟数，点箭头或按回车保存。铃铛数字表示提醒总数，点开可修改" +
                    "。\n「点击确认」后重新计时，「不再提醒」只停止当前这条。右键「管理提醒」可分别管理多条提" +
                    "醒。退出期间不会弹窗，重启后会补发到期提醒。重要事项请另设备用提醒。");
        section("智能陪伴", "右键 → 陪伴桌宠 → 智能陪伴。键鼠空闲 15 秒后，随机聊天、求摸摸、请求喂水或喂饭。两次主动互动至少间隔 1 分钟，持续空闲时每 3–5 分钟一次。专注、系统忙碌或空闲 15 分钟后暂停。只在本机判断空闲时长和系统通知状态，不读取输入内容。关闭后仍可点声波互动，定时提醒和天气提醒独立运行。");
        section("导入素材", "把 GIF、PNG 或 ZIP 拖到桌宠上，也可右键导入。GIF 和 PNG 各保留最近一份。ZIP 内的 " +
                                "pet.json 和 spritesheet.webp 应位于同一目录，无需手动解压。");
        var link = new Hyperlink(new Run("打开 Pets Codex 中文素材库 ↗")) { Foreground = Charcoal };
        link.Click += delegate
        {
            try
            {
                System.Diagnostics.Process.Start("https://petscodex.com/zh/");
            }
            catch
            {
                MessageBox.Show(w, "请访问 https://petscodex.com/zh/");
            }
        };
        body.Children.Add(new TextBlock(link) { FontSize = 14 });
        section("本地数据与隐私",
                "程序位于你保存 Sprout.exe 的位置。素材、设置、提醒内容和解码组件均保存在旁边的 SproutData " +
                    "中。开启「液态玻璃」时，胶囊显示区域的背景仅在本机内存中用于折射效果，不保存或上传。可在右键菜单" +
                    "关闭。");
        section(
            "自启动、迁移与卸载",
            "首次运行默认开启「开机自启动」，右键取消后会记住。迁移或卸载前请取消勾选并退出。迁移时一起复制 " +
                "Sprout.exe 和 SproutData。卸载时先备份所需数据，再删除这两项。另存的压缩包和旧版说明书可按需删除。");
        section("权利归属与第三方许可",
                "上述使用范围不限制适用法律或独立许可证已授予的权利。Sprout " +
                    "开源代码及第三方组件按各自许可证使用。Liquid Glass 与 WebP " +
                    "的许可文件随相应组件提供。桌宠角色、图像、商标等权利归原权利人所有。请在导入" +
                    "、使用或分享素材前确认已取得相应授权。");
        section("侵权反馈", "如您认为本项目侵犯了您的合法权益，请通过下方链接联系仓库维护者，说明涉及的文件、权利依据" +
                                "及处理诉求。请勿在公开留言中提交身份证件等敏感信息。");
        var feedback = new Hyperlink(new Run("联系作者 · GitHub Issues ↗"));
        feedback.Click += delegate
        {
            try
            {
                System.Diagnostics.Process.Start("https://github.com/havanaback/Sprout/issues/new");
            }
            catch
            {
                MessageBox.Show(w, "https://github.com/havanaback/Sprout/issues");
            }
        };
        body.Children.Add(new TextBlock(feedback) { FontSize = 14 });
        w.Show();
        w.Activate();
    }
}
