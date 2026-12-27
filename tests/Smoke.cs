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
        if(!p.smart || Classify(14,5,false)!=Availability.Active || Classify(15,5,false)!=Availability.Free ||
           Classify(900,5,false)!=Availability.Quiet || Classify(120,3,false)!=Availability.Quiet ||
           Classify(120,5,true)!=Availability.Quiet) throw new Exception("availability");
        var idleStart=DateTime.UtcNow;
        if(p.nextChat>idleStart)throw new Exception("startup delay");
        var choices=new System.Collections.Generic.HashSet<int>();
        for(int j=0;j<500;j++)choices.Add(p.PickActivity(idleStart));
        if(!choices.SetEquals(new[]{-2,0,1,2}))throw new Exception("activity pool");
        p.ScheduleChat();
        if((p.nextChat-DateTime.UtcNow).TotalSeconds<179 || (p.nextChat-DateTime.UtcNow).TotalSeconds>301)
            throw new Exception("smart interval");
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
        foreach(string asset in new[]{"codex","bsod","dewey","rocky","stacky","hoots","spitz"})
            if(p.names.Contains(asset)||typeof(Pet).Assembly.GetManifestResourceNames().Contains(asset+".png"))throw new Exception("legacy resource");
        if(p.bondBar.Visibility!=Visibility.Collapsed)throw new Exception("initial bond");
        var mouse=System.Windows.Input.Mouse.PrimaryDevice;
        p.stage.RaiseEvent(new System.Windows.Input.MouseEventArgs(mouse,0){RoutedEvent=UIElement.MouseEnterEvent});
        if(p.bondBar.Visibility!=Visibility.Visible)throw new Exception("hover bond");
        p.stage.RaiseEvent(new System.Windows.Input.MouseEventArgs(mouse,1){RoutedEvent=UIElement.MouseLeaveEvent});
        p.UpdateBond();
        if(p.bondBar.Visibility!=Visibility.Collapsed)throw new Exception("leave bond");
        Console.WriteLine("PASS hover-only bond");
        var preview=new System.Windows.Media.DrawingVisual();
        using(var dc=preview.RenderOpen()){
            dc.DrawRectangle(System.Windows.Media.Brushes.White,null,new Rect(0,0,800,640));
            int col=0;
            foreach(string id in clips.Keys){
                p.LoadPet(id);
                if(!p.recorded||p.Roaming||p.rows[0].Count!=clips[id]||p.toy.Visibility==Visibility.Visible)throw new Exception("recording");
                p.clipStart-=System.Diagnostics.Stopwatch.Frequency;
                p.Tick();if(p.frame<30||p.frame>34)throw new Exception("clip timing");
                int pos=0;
                int[][] shots={new[]{1,36,84},new[]{1,43,129},new[]{0,28,89},new[]{42,13,76},new[]{5,71,205}};
                foreach(int n in shots[col])dc.DrawImage(p.rows[0][n],new Rect(col*160,160*pos++,160,160));
                var bounds=SystemParameters.WorkArea;
                p.Left=bounds.Left+10;
                p.BeginStride();
                if(!p.walking || p.strides.Length!=16)throw new Exception("stride");
                dc.DrawImage(p.strides[4],new Rect(col*160,480,160,160));
                p.AdvanceStride(.35);
                if(p.Left<=bounds.Left+10)throw new Exception("right");
                p.Left=bounds.Right-p.Width;
                p.AdvanceStride(.4);
                if(p.walking||p.Left+p.Width>bounds.Right)throw new Exception("edge");
                p.BeginStride();
                p.AdvanceStride(.4);
                if(p.Left+p.Width>=bounds.Right)throw new Exception("left");
                double pausedAt=p.Left;
                p.catPaused=true;p.Tick();p.catPaused=false;
                if(p.Left!=pausedAt)throw new Exception("pause");
                p.SetWalking(false);
                p.clipStart-=System.Diagnostics.Stopwatch.Frequency*12;
                p.Tick();
                if(p.walking||p.WalkEnabled||p.Left!=pausedAt)throw new Exception("stop stride");
                p.SetWalking(true);
                col++;
            }
        }
        var sample=new System.Windows.Media.Imaging.RenderTargetBitmap(800,640,96,96,System.Windows.Media.PixelFormats.Pbgra32);
        sample.Render(preview);
        var encoder=new System.Windows.Media.Imaging.PngBitmapEncoder();encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(sample));
        using(var file=System.IO.File.Create(p.Config("animals.png")))encoder.Save(file);
        Console.WriteLine("PASS 1090 recorded frames");
        var sunday=new DateTime(2026,12,27,12,0,0);
        if(p.VisiblePay(sunday)==""||p.VisiblePay(sunday.AddSeconds(7))!=""||p.VisiblePay(sunday.AddHours(1))!="")throw new Exception("day off");
        var evening=new DateTime(2026,12,28,18,1,0);
        if(p.VisiblePay(evening)==""||p.VisiblePay(evening.AddSeconds(7))!=""||p.VisiblePay(evening.AddDays(1).AddHours(-4))=="")throw new Exception("work hours");
        Console.WriteLine("PASS day off and evening expire, work hours remain");
        foreach (var name in p.names)
            p.LoadPet(name);
        p.LoadPet("inkcat");
        if(p.rows.Take(12).Any(row=>row.Count!=8)||p.toy.Visibility!=Visibility.Visible) throw new Exception("cat frames");
        foreach(var sprite in p.rows[0]){
            var region=new byte[23*21*4];
            sprite.CopyPixels(new Int32Rect(39,175,23,21),region,23*4,0);
            for(int k=3;k<region.Length;k+=4)if(region[k]!=0)throw new Exception("duplicate toy");
        }
        Console.WriteLine("PASS no duplicate toy in sitting frames");
        p.Pose(9);for(int i=0;i<10;i++)p.CatTick();
        if(p.catPose!=10)throw new Exception("cat sleep");
        foreach (var pair in p.installed)
        {
            p.LoadPet(pair.Key);
            if (p.rows[p.idle].Count == 0)
                throw new Exception(pair.Value);
        }
        p.Show();
        p.LoadPet("inkcat");
        p.Left=SystemParameters.WorkArea.Left+120;
        p.Top=SystemParameters.WorkArea.Top+120;
        p.CatWalk();
        var before=p.Left;
        p.catLast=DateTime.UtcNow.AddSeconds(-1);
        p.WalkStep();
        if(!p.IsMouseOver&&before==p.Left)throw new Exception("cat walk");
        p.SetWalking(false);
        p.CatWalk();
        if(p.CatRunning || !System.IO.File.ReadAllText(p.Config("life.ini")).Contains("desktopWalk=0"))throw new Exception("walk toggle");
        p.SetWalking(true);
        p.CatWalk();
        if(!p.CatRunning)throw new Exception("resume walk");
        Console.WriteLine("PASS desktop walk toggle");
        p.LoadPet("seedy");
        if(p.toy.Visibility!=Visibility.Collapsed)throw new Exception("toy outside cat");
        Console.WriteLine("PASS cat walk, sleep, 96 frames and toy");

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
        var checkTime=DateTime.UtcNow;
        for(int i=0;i<3;i++)p.times[i]=checkTime.AddMinutes(10);
        p.cooldownUntil=checkTime.AddSeconds(-1);
        p.nextChat=checkTime.AddMinutes(3);
        p.CheckCare(checkTime,Availability.Active);
        if(p.care!=null)throw new Exception("busy chat");
        p.CheckCare(checkTime,Availability.Free);
        if(p.asking!=-2 || !p.automatic)throw new Exception("idle chat");
        p.CheckCare(checkTime.AddSeconds(1),Availability.Active);
        if(p.care!=null)throw new Exception("stop chat");
        p.CheckCare(checkTime.AddSeconds(16),Availability.Free);
        if(p.care!=null)throw new Exception("cooldown");
        for(int i=0;i<3;i++){
            p.times[i]=checkTime;
            for(int j=0;j<100;j++){
                int id=p.PickActivity(checkTime);
                if(id!=-2 && id!=i)throw new Exception("unavailable activity");
            }
            p.ShowActivity(i,checkTime);
            if(p.asking!=i || !p.automatic || p.times[i]<=checkTime)throw new Exception("care activity");
            p.DismissCare();
        }
        Console.WriteLine("PASS idle 15 seconds, chat, water, food, petting and cooldown");
        p.SetSmart(false);
        for(int n=0;n<6;n++){
            int prior=p.lastManual;
            p.FinishClick(false);
            if(!p.singleClick.IsEnabled)throw new Exception("single click pending");
            p.FinishClick(true);
            if(p.singleClick.IsEnabled || p.toolsPill!=null || p.care==null || p.automatic ||
               p.asking==prior || p.asking!=p.lastManual)throw new Exception("double click");
            p.CheckCare(DateTime.UtcNow.AddMinutes(2),Availability.Active);
            if(p.care!=null || p.affection!=1000)throw new Exception("manual timeout");
        }
        Console.WriteLine("PASS double click, manual activity, no repeat or penalty");
        p.SayHello();
        p.CheckCare(checkTime,Availability.Active);
        if(p.asking!=-2 || p.automatic)throw new Exception("manual chat");
        p.DismissCare();
        p.times[1]=checkTime.AddSeconds(-1);
        p.CheckCare(checkTime,Availability.Free);
        if(p.care!=null)throw new Exception("disabled care");
        p.SetSmart(true);
        p.ShowActivity(1,checkTime);
        if(p.asking!=1)throw new Exception("free care");
        p.CheckCare(checkTime.AddSeconds(1),Availability.Active);
        p.CheckCare(checkTime.AddSeconds(9),Availability.Active);
        if(p.care!=null||p.affection!=1000)throw new Exception("busy penalty");
        Console.WriteLine("PASS smart companion, focus, away, busy cancellation and toggle");
        p.ShowActivity(1,checkTime);
        if(p.asking!=1 || Math.Abs((p.hideAt-DateTime.UtcNow).TotalSeconds-60)>2)throw new Exception("timer");
        p.CheckCare(DateTime.UtcNow.AddSeconds(58),Availability.Free);if(p.affection!=1000)throw new Exception("too early");
        p.CheckCare(DateTime.UtcNow.AddSeconds(62),Availability.Free);p.CheckCare(DateTime.UtcNow.AddSeconds(63),Availability.Free);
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
        if(!Newer(new ReleaseInfo{tag_name="v2.10.0"})||Newer(new ReleaseInfo{tag_name="v2.2.7"})||Newer(new ReleaseInfo{tag_name="v3.0.0",prerelease=true}))throw new Exception("version comparison");
        p.UpdatePanel("发现新版本 v2.2.7","当前版本 2.2.7 → 新版本 v2.2.7","测试更新说明",new ReleaseInfo{tag_name="v2.2.7"});
        if(ParseRelease("{\"tag_name\":\"v2.1.0\"}").tag_name!="v2.1.0")throw new Exception("parse");
        try{ParseRelease("{}");throw new Exception("empty release");}catch(System.IO.InvalidDataException){}
        p.UpdatePanel("正在检查更新…","正在连接 GitHub Releases…","",null);
        p.UpdatePanel("检查未完成",UpdateError(new System.Net.WebException("test", System.Net.WebExceptionStatus.Timeout)),"",null,true);
        if(p.updateActions.Children.Count!=2||!p.updateNote.Text.Contains("超时"))throw new Exception("retry");
        p.updateActions.Visibility=Visibility.Collapsed;
        p.updateNote.Text="Sprout v2.2.7";
        p.Meter(67);
        if(p.updateHeading.Text.IndexOf("67%")<0)throw new Exception("progress text");
        p.Meter(100);p.Symbol("ok");
        p.UpdatePanel("暂无可用更新","当前版本 2.2.7   ·   GitHub v2.0.8","",null);
        if(p.updateSymbol.Visibility!=Visibility.Visible)throw new Exception("complete");
        Console.WriteLine("PASS progress, retry and version response");
        p.updateWindow.UpdateLayout();
        p.updateWindow.Close();
        if(Environment.GetEnvironmentVariable("SPROUT_TEST_RELEASE")=="check"){
            var remote=Latest();Console.WriteLine("PASS live GitHub "+remote.tag_name);
        }
        if(Environment.GetEnvironmentVariable("SPROUT_TEST_RELEASE")=="1"){
            var info=Latest();Console.WriteLine("GitHub "+info.tag_name);
            var asset=FindPackage(info);
            SaveVerified(asset,p.Config("verified.bin"),new Progress<int>());
            Console.WriteLine("PASS verified download");
        }
        p.Close();
        Console.WriteLine("PASS: 12 pets, default selection, 120 distinct lines");
    }
}
