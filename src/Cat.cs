using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Input;
partial class Pet
{
    readonly System.Windows.Shapes.Ellipse toy =
        new System.Windows.Shapes.Ellipse { HorizontalAlignment = HorizontalAlignment.Left,
                                            VerticalAlignment = VerticalAlignment.Top,
                                            Fill = Brushes.Black,
                                            Stroke = Brushes.White,
                                            IsHitTestVisible = false,
                                            Visibility = Visibility.Collapsed };
    int catPose, catCycles, catFrame;
    double catTarget, catTargetY;
    bool catPaused;
    DateTime catLast;
    bool Roaming {get{return key=="inkcat";}}
    void StartCat()
    {
        toy.Visibility = key == "inkcat" ? Visibility.Visible : Visibility.Collapsed;
        catPose = 0;
        catFrame = 0;
        catCycles = 2;
        catLast = DateTime.UtcNow;
    }
    void Pose(int pose, int cycles = 1)
    {
        catPose = pose;
        catCycles = cycles;
        catFrame = 0;
    }
    bool WalkEnabled { get { return Get("desktopWalk", "1") != "0"; } }
    void SetWalking(bool enabled)
    {
        Put("desktopWalk", enabled ? 1 : 0);
        if (!enabled && walking)
        {
            walking = false;
            strides = null;
            clipStart = System.Diagnostics.Stopwatch.GetTimestamp();
            PlayRecording();
        }
        if (!enabled && Roaming && CatRunning)
        {
            Pose(3);
            CatTick();
        }
        Commit();
    }
    void CatWalk()
    {
        if (!WalkEnabled) { Pose(3); return; }
        var area = SystemParameters.WorkArea;
        double distance = size * (1.6 + rng.NextDouble() * 3.2);
        bool right = Left < area.Left + size || (Left + size * 2 < area.Right && rng.Next(2) == 0);
        catTarget = Limit(Left + (right ? distance : -distance), area.Left, area.Right - Width);
        catTargetY = Limit(Top + size * (rng.NextDouble() - .5) * 1.5, area.Top, area.Bottom - Height);
        Pose(catTarget > Left ? 1 : 2);
        catLast = DateTime.UtcNow;
    }
    bool CatRunning
    {
        get {
            return catPose == 1 || catPose == 2;
        }
    }
    bool CatBusy
    {
        get {
            return !IsVisible || catPaused || IsMouseOver || IsMouseCaptured || ContextMenu == null ||
                   ContextMenu.IsOpen || toolsPill != null || editor != null || notice != null || care != null ||
                   clothing != null || Focusing || help != null || updateWindow != null;
        }
    }
    void WalkStep()
    {
        DateTime now = DateTime.UtcNow;
        double dt = Math.Min(.09, Math.Max(0, (now - catLast).TotalSeconds));
        catLast = now;
        if (!CatRunning || CatBusy)
            return;
        double x = catTarget - Left, y = catTargetY - Top, d = Math.Sqrt(x * x + y * y);
        double speed = size * 1.55 * dt;
        if (d <= speed)
        {
            Left = catTarget;
            Top = catTargetY;
            Pose(3);
            return;
        }
        Left += x / d * speed;
        Top += y / d * speed;
    }
    void CatTick()
    {
        if (CatRunning && CatBusy)
            Pose(3);
        if (catFrame >= 8)
        {
            catFrame = 0;
            if (!CatRunning && --catCycles <= 0)
            {
                switch (catPose)
                {
                case 0:
                    if (CatBusy)
                        Pose(0);
                    else if (rng.Next(2) == 0)
                        CatWalk();
                    else
                        Pose(9);
                    break;
                case 3:
                    Pose(8);
                    break;
                case 4:
                    Pose(5);
                    break;
                case 5:
                    Pose(6);
                    break;
                case 6:
                    if (CatBusy)
                        Pose(7);
                    else
                        CatWalk();
                    break;
                case 7:
                    Pose(0, 2);
                    break;
                case 8:
                    Pose(7);
                    break;
                case 9:
                    Pose(10);
                    break;
                case 10:
                    Pose(11, 5);
                    break;
                case 11:
                    Pose(4);
                    break;
                }
            }
        }
        pic.Source = rows[catPose][catFrame++];
        timer.Interval = TimeSpan.FromMilliseconds(CatRunning ? 78 : catPose >= 10 ? 155 : catPose == 0 ? 140 : 80);
        if(key=="inkcat")PositionToy();
    }
    void PositionToy()
    {
        double unit = size * .85 / 208;
        double x = catPose == 1                   ? 99
                   : catPose == 2                 ? -99
                   : catPose >= 4 && catPose <= 6 ? -52
                   : catPose == 3                 ? -56
                                                  : -50;
        double y = CatRunning ? 80 : catPose == 5 || catPose == 6 ? 92 : 82;
        toy.Width = toy.Height = 20 * unit;
        toy.StrokeThickness = 2.2 * unit;
        toy.Margin = new Thickness(size * .5 + (x - 10) * unit, size * .5 + (y - 10) * unit, 0, 0);
    }
}
