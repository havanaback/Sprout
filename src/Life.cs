using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Interop;
using System.Runtime.InteropServices;
partial class Pet
{
    readonly Dictionary<string, string> prefs = new Dictionary<string, string>();
    string Get(string k, string fallback = "")
    {
        string s;
        return prefs.TryGetValue(k, out s) ? s : fallback;
    }
    int Num(string k, int d = 0)
    {
        int n;
        return int.TryParse(Get(k), out n) ? n : d;
    }
    bool On(string k)
    {
        return Get(k, k == "cut" || k == "pay" || k == "wardrobeOn" || k == "autoCity"
                          ? "1"
                          : "0") == "1";
    }
    void ReadPrefs()
    {
        try
        {
            foreach (var line in File.ReadAllLines(Config("life.ini")))
            {
                int i = line.IndexOf('=');
                if (i > 0)
                    prefs[line.Substring(0, i)] = line.Substring(i + 1);
            }
        }
        catch (IOException)
        {
        }
    }
    void Put(string k, object v)
    {
        prefs[k] = v.ToString().Replace("\n", " ").Replace("\r", " ");
    }
    void Commit()
    {
        try
        {
            File.WriteAllLines(Config("life.ini"), prefs.Select(x => x.Key + "=" + x.Value));
        }
        catch (Exception)
        {
            MessageBox.Show("设置未写入，请检查目录权限和可用空间。");
        }
    }
    long Stamp()
    {
        return DateTime.UtcNow.Ticks;
    }
    long At(string k)
    {
        long x;
        return long.TryParse(Get(k), out x) ? x : 0;
    }
    int Level
    {
        get {
            return 1 + affection / 20;
        }
    }
    string Rank
    {
        get {
            return Level >= 8 ? "灵魂搭档" : Level >= 4 ? "快乐室友" : Level >= 2 ? "贴心伙伴" : "初来乍到";
        }
    }
    void Reward(int i, int score)
    {
        Put("fed" + i, Stamp());
        Commit();
    }
    void Cheer(string s)
    {
        if (clothing!=null || notice != null || editor != null || asking >= 0 || !IsVisible)
            return;
        DismissCare();
        Bubble(-1, s, 5);
        Play(8);
    }
    readonly StackPanel statusStack = new StackPanel();
    readonly TextBlock statusText =
        new TextBlock { FontSize = 12, Foreground = Ink, TextAlignment = TextAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 4, 0, 4), LineHeight = 19 };
    string Pay(DateTime now)
    {
        int days = 0;
        for (int i = 1; i <= DateTime.DaysInMonth(now.Year, now.Month); i++)
            if (Workday(new DateTime(now.Year, now.Month, i)))
                days++;
        if (!Workday(now))
            return "休息日 · 今天放松一下";
        int start = Num("start", 540) * 60, end = Num("end", 1080) * 60;
        int sec = (int)now.TimeOfDay.TotalSeconds;
        double money = Num("salary", 0) / (double)days *
                       Math.Max(0, Math.Min(1, (sec - start) / (double)Math.Max(1, end - start)));
        string earned = Get("salary") == "" ? "" : "今天你已经赚了" + money.ToString("0.00") + "元窝囊费啦";
        if (sec >= end)
            return earned == "" ? "今天已下班啦" : earned + "\n已下班啦";
        int remaining = end - sec;
        return (earned == "" ? "" : earned + "\n") + "距离下班还有" + remaining / 60 + "分钟" +
               (remaining % 60).ToString("00") + "秒";
    }
    string briefKey;
    DateTime briefUntil;
    string VisiblePay(DateTime now)
    {
        if(!On("pay")){briefKey=null;return "";}
        bool dayOff=!Workday(now);
        if(!dayOff && now.TimeOfDay.TotalMinutes<Num("end",1080)){
            briefKey=null;
            return Pay(now);
        }
        string key=now.ToString("yyyyMMdd")+(dayOff?"rest":"end");
        if(key!=briefKey){
            briefKey=key;
            briefUntil=now.AddSeconds(7);
        }
        return now<briefUntil ? Pay(now) : "";
    }
    bool Workday(DateTime d)
    {
        return d.DayOfWeek != DayOfWeek.Sunday && (On("six") || d.DayOfWeek != DayOfWeek.Saturday);
    }
    bool Focusing
    {
        get {
            return At("until") > Stamp() && !On("rest");
        }
    }
    void UpdateStatus()
    {
        long ticks = At("until") - Stamp();
        if (At("until") > 0 && ticks <= 0 && notice == null && editor == null && asking < 0 && IsVisible)
        {
            if (!On("rest"))
            {
                ChangeBond(3);
                SaveCare();
                Put("rounds", Num("rounds") + 1);
                Put("rest", 1);
                Put("until", Stamp() + TimeSpan.FromMinutes(Num("break", 5)).Ticks);
                Cheer("专注完成！起来伸伸腰吧");
                jump = 1;
            }
            else
            {
                Put("until", 0);
                Put("rest", 0);
                Cheer("休息结束，准备好再开启下一轮吧");
            }
            Commit();
            ticks = At("until") - Stamp();
        }
        string focus = ticks > 0 ? (On("rest") ? "休息 " : "专注 ") + (ticks / TimeSpan.TicksPerMinute).ToString("00") +
                                       ":" + ((ticks / TimeSpan.TicksPerSecond) % 60).ToString("00")
                                 : "";
        string pay = VisiblePay(DateTime.Now);
        if (idleBar == null)
            return;
        string s = focus != "" ? focus : pay;
        DrawStatus(s,focus=="" && pay!="");
    }
    string lastStatus;
    void DrawStatus(string s,bool salary=true)
    {
        if (lastStatus == s && salaryVisible==salary) return;
        bool changed=salaryVisible!=salary;
        salaryVisible=salary;
        lastStatus = s;
        if(s=="")PauseIdle();
        statusText.Inlines.Clear();
        foreach (string part in System.Text.RegularExpressions.Regex.Split(s, @"([0-9]+\.[0-9]+元窝囊费|[0-9]+分钟[0-9]+秒)"))
        {
            if (part.Length == 0) continue;
            var run = new System.Windows.Documents.Run(part);
            if (char.IsDigit(part[0]) && (part.EndsWith("元窝囊费") || part.EndsWith("秒")))
                run.FontWeight = FontWeights.Bold;
            statusText.Inlines.Add(run);
        }
        statusStack.Height = s == "" ? 4 : double.NaN;
        statusText.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        idleBar.Width = s == "" ? 66 : Math.Min(SystemParameters.WorkArea.Width,
            Math.Max(126, Math.Ceiling(statusText.DesiredSize.Width) + 72));
        if(changed && idleBar.IsVisible && repositionStatus!=null) repositionStatus();
    }
}