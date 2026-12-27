using System;
using System.Runtime.InteropServices;
partial class Pet
{
    [StructLayout(LayoutKind.Sequential)]
    struct InputStamp { public uint size, tick; }
    [DllImport("user32.dll")]
    static extern bool GetLastInputInfo(ref InputStamp stamp);
    [DllImport("shell32.dll")]
    static extern int SHQueryUserNotificationState(out int state);

    enum Availability { Active, Free, Quiet }
    static Availability Classify(uint idleSeconds, int shellState, bool focus)
    {
        // QUNS_ACCEPTS_NOTIFICATIONS = 5. Suppress when presenting, locked or away.
        if (focus || shellState != 5 || idleSeconds >= 900) return Availability.Quiet;
        return idleSeconds < 15 ? Availability.Active : Availability.Free;
    }
    Availability AvailabilityNow()
    {
        var stamp = new InputStamp { size = (uint)Marshal.SizeOf(typeof(InputStamp)) };
        int state;
        if (!smart || Focusing || !GetLastInputInfo(ref stamp) ||
            SHQueryUserNotificationState(out state) != 0) return Availability.Quiet;
        uint idle = unchecked((uint)Environment.TickCount - stamp.tick);
        return Classify(idle / 1000, state, Focusing);
    }
    DateTime cooldownUntil;
    bool wasActive;
    int PickActivity(DateTime now)
    {
        // Chat always remains available. Older unmet needs get a larger share.
        int choice = -2, total = 6;
        for (int i = 0; i < times.Length; i++)
        {
            if (times[i] > now) continue;
            long fed = At("fed" + i);
            int weight = fed != 0 && now.Ticks - fed >= TimeSpan.FromMinutes(45).Ticks ? 4 : 2;
            total += weight;
            if (rng.Next(total) < weight) choice = i;
        }
        return choice;
    }
    [DllImport("user32.dll")]
    static extern uint GetDoubleClickTime();
    readonly System.Windows.Threading.DispatcherTimer singleClick =
        new System.Windows.Threading.DispatcherTimer(System.Windows.Threading.DispatcherPriority.Background);
    bool manualActivity;
    int lastManual = -1;
    void FinishClick(bool twice)
    {
        singleClick.Stop();
        if (!twice)
        {
            singleClick.Interval = TimeSpan.FromMilliseconds(GetDoubleClickTime());
            singleClick.Start();
            return;
        }
        if (!IsVisible || notice != null || clothing != null || editor != null || ContextMenu.IsOpen) return;
        HideTools();
        DismissCare();
        int[] choices = { -2, 0, 1, 2 };
        int id;
        do { id = choices[rng.Next(choices.Length)]; } while (id == lastManual);
        lastManual = id;
        ShowActivity(id, DateTime.UtcNow, true);
    }
    bool smart = true, automatic;
    DateTime activeSince;
    void SetSmart(bool value)
    {
        smart = value;
        if (!smart && automatic) DismissCare();
        nextChat = cooldownUntil;
        SaveCare();
    }
    bool SuppressCompanion(DateTime now, Availability state)
    {
        if (state != Availability.Active) activeSince = DateTime.MinValue;
        if (smart && state == Availability.Free) return false;
        if (care != null && automatic)
        {
            // Give the user time to reach the care buttons after moving the mouse.
            if (smart && state == Availability.Active && asking >= 0)
            {
                if (activeSince == DateTime.MinValue) activeSince = now;
                if (care.IsMouseOver || IsMouseOver || (now-activeSince).TotalSeconds < 5) return true;
            }
            DismissCare();
        }
        return true;
    }
}
