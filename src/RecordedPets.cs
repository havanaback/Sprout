using System;
using System.IO;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media.Imaging;
partial class Pet
{
    static readonly Dictionary<string,int> clips=new Dictionary<string,int> {
        {"lion",248},{"panda",205},{"persian",157},{"jackrussell",228},{"frog",252}
    };
    bool recorded;
    long clipStart;
    void LoadRecording(string id,List<BitmapSource> frames)
    {
        using(var stream=typeof(Pet).Assembly.GetManifestResourceStream(id+".png")){
            var atlas=ReadSheet(stream);
            const int span=160;
            if(atlas.PixelWidth!=10*span || atlas.PixelHeight!=(clips[id]+9)/10*span)
                throw new InvalidDataException("录屏帧尺寸错误");
            for(int n=0;n<clips[id];n++){
                var part=new CroppedBitmap(atlas,new Int32Rect(n%10*span,n/10*span,span,span));
                part.Freeze();
                frames.Add(part);
            }
        }
    }
    bool walking;
    BitmapSource strideSheet;
    BitmapSource[] strides;
    double strideDirection, phase, cycles;
    long lastStep;
    void BeginStride(){
        string[] order={"lion","panda","persian","jackrussell","frog"};
        int y=Array.IndexOf(order,key)*160;
        var area=SystemParameters.WorkArea;
        strideDirection=Left-area.Left > area.Right-Width-Left ? -1 : 1;
        strides=new BitmapSource[16];
        using(var stream=typeof(Pet).Assembly.GetManifestResourceStream("stride.png")){
            var atlas=strideSheet ?? (strideSheet=ReadSheet(stream));
            for(int j=0;j<16;j++){
                BitmapSource bmp=new CroppedBitmap(atlas,new Int32Rect(j*160,y,160,160));
                if(strideDirection>0)bmp=new TransformedBitmap(bmp,new System.Windows.Media.ScaleTransform(-1,1));
                bmp.Freeze();
                strides[j]=bmp;
            }
        }
        phase=0;
        cycles=rng.Next(3,7);
        lastStep=System.Diagnostics.Stopwatch.GetTimestamp();
        walking=true;
    }
    double DistanceAt(double t){
        if(key!="frog")return t;
        double whole=Math.Floor(t);
        return whole+Limit((t-whole-.125)/.75,0,1);
    }
    void AdvanceStride(double elapsed){
        double duration=key=="panda"?.92:key=="jackrussell"?.49:.68;
        double next=Math.Min(cycles,phase+elapsed/duration);
        double dx=(DistanceAt(next)-DistanceAt(phase))*size*(key=="frog"?.55:.28);
        var area=SystemParameters.WorkArea;
        double dest=Left+strideDirection*dx;
        if(dest>=area.Left && dest+Width<=area.Right){
            Left=dest;
            phase=next;
            pic.Source=strides[(int)(phase*16)%16];
            if(phase<cycles)return;
        }
        walking=false;
        strides=null;
        clipStart=System.Diagnostics.Stopwatch.GetTimestamp();
    }
    void PlayRecording(){
        if(walking){
            long now=System.Diagnostics.Stopwatch.GetTimestamp();
            if(!CatBusy)AdvanceStride(Math.Min(.08,(now-lastStep)/(double)System.Diagnostics.Stopwatch.Frequency));
            lastStep=now;
            timer.Interval=TimeSpan.FromMilliseconds(32);
            return;
        }
        long ticks=System.Diagnostics.Stopwatch.GetTimestamp()-clipStart;
        double position=ticks*30.0/System.Diagnostics.Stopwatch.Frequency;
        long index=(long)position;
        if(index>=rows[0].Count && WalkEnabled && !CatBusy){
            BeginStride();
            return;
        }
        frame=(int)(index%rows[0].Count);
        pic.Source=rows[0][frame];
        timer.Interval=TimeSpan.FromMilliseconds(Math.Max(8,Math.Ceiling((1-(position-index))*1000/30)));
    }
}
