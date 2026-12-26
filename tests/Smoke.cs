using System;
using System.Windows;
using System.Linq;
class Tester
{
    [STAThread]
    static void Main()
    {
        try
        {
            Pet.Verify();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            Environment.ExitCode = 1;
        }
    }
}
partial class Pet
{
    public static void Verify()
    {
        new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        System.Threading.SynchronizationContext.SetSynchronizationContext(
            new System.Windows.Threading.DispatcherSynchronizationContext());
        var p = new Pet();
        p.Put("wardrobeOn",0);
        if (!p.key.Contains("cozy-nailoong") || p.installed.Count + p.names.Length != 12)
            throw new Exception("Unexpected library");
        if(p.sayings.Count!=120 || p.sayings.Distinct().Count()!=120 || typeof(Pet).Assembly.GetManifestResourceNames().Contains("yoyo.png"))
            throw new Exception("resource check");
        string last=null;
        for(int round=0;round<3;round++){
            var seen=new System.Collections.Generic.HashSet<string>();
            for(int i=0;i<120;i++){
                if(i==57){
                    System.IO.File.WriteAllLines(p.Config("recent.txt"),p.recent);
                    p.recent.Clear();p.sayings.Clear();p.LoadChat();
                }
                string line=p.PickLine();
                if(line==last||!seen.Add(line))throw new Exception("duplicate");
                last=line;
            }
        }
        foreach (var name in p.names)
            p.LoadPet(name);
        foreach (var pair in p.installed)
        {
            p.LoadPet(pair.Key);
            if (p.rows[p.idle].Count == 0)
                throw new Exception(pair.Value);
        }
        p.Show();
        p.UpdateLayout();
        p.RestBar();
        p.ShowTools();
        p.HideTools();
        p.ContextMenu.IsOpen = true;
        p.ContextMenu.UpdateLayout();
        foreach (var node in p.ContextMenu.Items.OfType<System.Windows.Controls.MenuItem>().Take(2))
        {
            Console.WriteLine(node.Header + " " + node.Items.Count);
            if (node.Items.Count == 0)
                throw new Exception("empty menu");
        }
        p.ContextMenu.IsOpen = false;
        p.Form("test", new[] { "one" }, new[] { "value" }, v => true);
        p.editor.Close();
        p.Conceal();
        p.Reveal();
        if (!p.IsVisible || p.ContextMenu.Items.OfType<System.Windows.Controls.MenuItem>()
            .Any(x => new[]{"桌宠行为","装扮与天气","播放动作","便签与待办","素材工坊","区域截图"}.Contains(x.Header as string)))
            throw new Exception("menu");
        p.Put("salary", 22000);
        var now = new DateTime(2026, 12, 21, 16, 54, 53);
        if(p.Pay(now)!="今天你已经赚了841.18元窝囊费啦\n距离下班还有65分钟07秒")
            throw new Exception(p.Pay(now));
        p.DrawStatus(p.Pay(now));
        p.idleBar.UpdateLayout();
        if(p.statusText.Inlines.Count(x=>x.FontWeight==FontWeights.Bold)!=2 || p.statusText.ActualHeight<36)
            throw new Exception("salary layout");
        var area=SystemParameters.WorkArea;
        if (SpeechSide(new Rect(0,0,440,600),new Rect(160,10,120,120),280)!=0) throw new Exception("fallback");
        p.Top=area.Top+100;
        foreach(bool right in new[]{false,true}){
            p.Left=right?area.Right-p.Width:area.Left;
            p.RestBar();
            p.DrawStatus(p.Pay(now));p.idleBar.UpdateLayout();
            if(right ? p.idleBar.Left+p.idleBar.ActualWidth>p.VisiblePet().Left+5 : p.idleBar.Left<p.VisiblePet().Right-5) throw new Exception("salary side");
            p.Bubble(-2,"你问我家在哪？鼠标往心口指一下。",7);
            p.care.UpdateLayout();
            if(right ? p.care.Left+p.care.ActualWidth>p.VisiblePet().Left+5 : p.care.Left<p.VisiblePet().Right-5) throw new Exception("speech side");
            if(Math.Abs(p.care.Top+p.care.ActualHeight/2-p.VisiblePet().Top-p.size*.55)>2) throw new Exception("mouth offset");
            var body=(System.Windows.Controls.StackPanel)((System.Windows.Controls.Border)p.care.Content).Child;
            var tip=(System.Windows.Shapes.Path)((System.Windows.Controls.Canvas)body.Children[0]).Children[0];
            if(tip.Data!=(right?PointRight:PointLeft))throw new Exception("pointer");
            Console.WriteLine("PASS "+(right?"left":"right")+" speech and salary");
            p.ShowTools();
            if(p.toolsPill==null || p.toolsPill.Top<p.Top+p.Height-21)throw new Exception("toolbar");
            p.HideTools();
            p.DismissCare();
        }
        p.ChangeBond(-2000);
        var initial=p.size;
        p.ChangeBond(1200);
        if(p.affection!=1000||Math.Abs(p.size-initial*1.4)>.01||p.fill.Width!=p.meter.Width)throw new Exception("cap");
        p.Interact(0);p.DismissCare();
        if(p.affection!=1000)throw new Exception("interaction overflow");
        p.chatter=false;p.times[1]=DateTime.UtcNow.AddSeconds(-1);p.CheckCare(DateTime.UtcNow);
        if(p.asking!=1 || Math.Abs((p.hideAt-DateTime.UtcNow).TotalSeconds-60)>2)throw new Exception("timer");
        p.CheckCare(DateTime.UtcNow.AddSeconds(58));if(p.affection!=1000)throw new Exception("too early");
        p.CheckCare(DateTime.UtcNow.AddSeconds(62));p.CheckCare(DateTime.UtcNow.AddSeconds(63));
        if(p.care!=null)throw new Exception("silent penalty");
        if(!RainAdvice("test","",true).Contains("带伞")||RainAdvice("test","",false)!="")throw new Exception("rain");
        if(p.affection!=950)throw new Exception("penalty");
        p.Bubble(-2,"test",7);p.CheckCare(DateTime.UtcNow.AddMinutes(1));
        if(p.affection!=950)throw new Exception("normal chat");
        p.ChangeBond(-945);p.Bubble(0,"test",300);p.CheckCare(DateTime.UtcNow.AddMinutes(6));p.DismissCare();
        if(p.affection!=0||p.size!=initial)throw new Exception("floor");
        Console.WriteLine("PASS bond growth, cap, one penalty, normal chat, floor");
        Console.WriteLine(p.Pay(now));
        if(!p.Pay(now.Date.AddHours(18)).EndsWith("已下班啦") || !p.Pay(now.AddDays(-1)).StartsWith("休息日"))
            throw new Exception("pay boundary");
        p.Put("until", p.Stamp() - 1);
        p.UpdateStatus();
        if (p.Num("rounds") != 1 || !p.On("rest"))
            throw new Exception("focus");
        p.DismissCare();
        p.Put("until", p.Stamp() - 1);
        p.UpdateStatus();
        p.DismissCare();
        p.Put("pay", 1);
        p.UpdateStatus();
        Console.WriteLine(p.statusText.Text);
        p.Put("cut", 1);
        using (var bm = new System.Drawing.Bitmap(50, 50))
        {
            using (var g = System.Drawing.Graphics.FromImage(bm))
            {
                g.Clear(System.Drawing.Color.White);
                g.FillRectangle(System.Drawing.Brushes.Black, 10, 10, 20, 20);
            }
            bm.Save(p.Config("a.png"), System.Drawing.Imaging.ImageFormat.Png);
        }
        p.InstallImage(p.Config("a.png"));
        byte[] check = new byte[10000];
        p.rows[0][0].CopyPixels(check, 200, 0);
        if (check[3] != 0 || check[4083] != 255)
            throw new Exception("cut");
        string zip = p.Config("test.zip");
        using (var z=System.IO.Compression.ZipFile.Open(zip,System.IO.Compression.ZipArchiveMode.Create)){
            System.IO.Compression.ZipFileExtensions.CreateEntryFromFile(z,p.Config("a.png"),"image.png");
            using(var sw=new System.IO.StreamWriter(z.CreateEntry("sprout.txt").Open())) sw.Write("-\nTestPet\n\n\n");
        }
        p.ImportZip(zip);
        if(Advice("test",11,29)!=""||Advice("test",10,25)==""||Advice("test",22,30)==""||Advice("test",0,36)=="")throw new Exception("temperature");
        p.DismissCare();p.Put("until",0);
        p.Put("wardrobePending",Advice("test",8,15));p.Commit();p.CheckClothing();
        var outfit=p.clothing;
        p.CheckCare(DateTime.UtcNow.AddDays(1));p.SayHello();
        if(outfit==null||!outfit.IsVisible||p.clothing!=outfit)throw new Exception("weather timeout");
        p.Conceal();p.Reveal();
        if(!outfit.IsVisible)throw new Exception("weather restore");
        p.AcknowledgeClothing();p.CheckClothing();
        if(p.clothing!=null||p.Get("wardrobePending")!="")throw new Exception("ack");
        Console.WriteLine("PASS weather thresholds and manual dismissal");
        if(Environment.GetEnvironmentVariable("SPROUT_WEATHER_TEST")=="1"){
            QueryClothing(ResolvePlace(""),p.WeatherDay);Console.WriteLine("PASS forecast API");
        }
        p.Close();
        Console.WriteLine("PASS: 12 pets, default selection, 120 distinct lines");
    }
}
