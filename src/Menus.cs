using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
partial class Pet
{
    MenuItem Group(ContextMenu menu, string title, Action<MenuItem> fill)
    {
        var item = new MenuItem { Header = title };
        item.Items.Add(new MenuItem());
        menu.Opened += delegate
        {
            item.Items.Clear();
            fill(item);
        };
        menu.Items.Add(item);
        return item;
    }
    void Option(MenuItem m, string label, string k, Action after = null)
    {
        var it = Item(label, () =>
                             {
                                 Put(k, On(k) ? 0 : 1);
                                 Commit();
                                 if (after != null)
                                     after();
                                 UpdateStatus();
                             });
        it.IsChecked = On(k);
        m.Items.Add(it);
    }
    void Form(string label, string[] labels, string[] values, Func<string[], bool> save)
    {
        if (editor != null)
        {
            editor.Activate();
            return;
        }
        if (notice != null)
        {
            notice.Activate();
            return;
        }
        HideTools();
        PauseIdle();
        DismissCare();
        var stack = new StackPanel();
        var w = PanelFor(stack, false);
        editor = w;
        w.Title = "Sprout · " + label;
        stack.Children.Add(Caption(label, 16));
        var boxes = new TextBox[values.Length];
        for (int i = 0; i < values.Length; i++)
        {
            var row = new DockPanel { Margin = new Thickness(0, 4, 0, 4) };
            var title = Caption(labels[i]);
            title.Width = 102;
            row.Children.Add(title);
            var box =
                new TextBox { Text = values[i], Padding = new Thickness(7, 4, 7, 4), FontSize = 14, MaxLength = 1000 };
            boxes[i] = box;
            row.Children.Add(box);
            stack.Children.Add(row);
        }
        Action confirm = () =>
        {
            if (save(boxes.Select(b => b.Text.Trim()).ToArray()))
            {
                Commit();
                w.Close();
                UpdateStatus();
            }
        };
        var buttons =
            new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        buttons.Children.Add(Choice("取消", w.Close));
        buttons.Children.Add(Choice("确定", confirm, true));
        stack.Children.Add(buttons);
        w.KeyDown += (o, e) =>
        {
            if (e.Key == Key.Escape)
                w.Close();
            else if (e.Key == Key.Return)
            {
                e.Handled = true;
                confirm();
            }
        };
        w.Closed += delegate
        {
            editor = null;
            RestBar();
        };
        w.Show();
        w.Activate();
        boxes[0].Focus();
        boxes[0].SelectAll();
    }
    void LifeMenus(ContextMenu menu)
    {
        Group(menu, "番茄专注",
              m =>
              {
                  m.Items.Add(new MenuItem { Header = "已完成 " + Num("rounds") + " 轮", IsEnabled = false });
                  if (At("until") > 0)
                      m.Items.Add(Item("停止当前计时", () =>
                                                       {
                                                           Put("until", 0);
                                                           Put("rest", 0);
                                                           Commit();
                                                           UpdateStatus();
                                                       }));
                  else
                      m.Items.Add(
                          Item("开始专注…", () => Form("番茄专注", new[] { "专注分钟", "休息分钟" },
                                                       new[] { Get("minutes", "25"), Get("break", "5") },
                                                       v =>
                                                       {
                                                           int n, b;
                                                           if (!int.TryParse(v[0], out n) || n < 1 || n > 180 ||
                                                               !int.TryParse(v[1], out b) || b < 1 || b > 60)
                                                           {
                                                               MessageBox.Show("专注 1–180 分钟，休息 1–60 分钟");
                                                               return false;
                                                           }
                                                           Put("minutes", n);
                                                           Put("break", b);
                                                           Put("until", Stamp() + TimeSpan.FromMinutes(n).Ticks);
                                                           Put("rest", 0);
                                                           return true;
                                                       })));
              });
        Group(menu, "工资与下班倒计时",
              m =>
              {
                  Option(m, "显示工资条", "pay");
                  m.Items.Add(
                      Item("设置月薪与工时…",
                           () => Form("工资估算 · 按本月工作日均摊", new[] { "月薪 / 元", "上班时间", "下班时间" },
                                      new[] { Get("salary", ""), HM(Num("start", 540)), HM(Num("end", 1080)) },
                                      v =>
                                      {
                                          int n;
                                          TimeSpan x, y;
                                          if (!int.TryParse(v[0], out n) || n < 0 ||
                                              !TimeSpan.TryParseExact(v[1], @"hh\:mm", null, out x) ||
                                              !TimeSpan.TryParseExact(v[2], @"hh\:mm", null, out y) || x >= y)
                                          {
                                              MessageBox.Show("请输入整数月薪和同一天的时间，例如 09:00 和 18:00");
                                              return false;
                                          }
                                          Put("salary", n);
                                          Put("start", x.TotalMinutes);
                                          Put("end", y.TotalMinutes);
                                          Put("pay", 1);
                                          return true;
                                      })));
                  foreach (var label in new[] { "双休", "单休（周日）" })
                  {
                      bool six = label != "双休";
                      var b = Item(label, () =>
                                          {
                                              Put("six", six ? 1 : 0);
                                              Commit();
                                              UpdateStatus();
                                          });
                      b.IsChecked = On("six") == six;
                      m.Items.Add(b);
                  }
              });
    }
    static string HM(int t)
    {
        return (t / 60).ToString("00") + ":" + (t % 60).ToString("00");
    }
    string Stats()
    {
        string[] attrs = { "水分", "饱腹", "心情", "精力" };
        var stats = new string[4];
        for (int i = 0; i < 4; i++)
        {
            long t = At("fed" + i);
            if (t == 0)
            {
                t = Stamp();
                Put("fed" + i, t);
            }
            int val =
                (int)Math.Max(0, Math.Min(100, 100 - (Stamp() - t) / (TimeSpan.TicksPerMinute * (i == 3 ? 6 : 2))));
            stats[i] = attrs[i] + " " + val;
        }
        return string.Join("   ", stats);
    }
}
