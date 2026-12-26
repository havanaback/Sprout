using System;
using System.IO;
using System.Net;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Web.Script.Serialization;

partial class Pet
{
    Window clothing;
    bool fetching;
    DateTime retryWeather;

    string WeatherDay
    {
        get {
            return DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }
    }
    public class Place
    {
        public string city { get; set; }
        public string name { get; set; }
        public double latitude { get; set; }
        public double longitude { get; set; }
    }
    public class Locations
    {
        public Place[] results { get; set; }
    }
    public class Daily
    {
        public double?[] rain_sum { get; set; }
        public double?[] showers_sum { get; set; }
        public string[] time { get; set; }
        public double?[] temperature_2m_min { get; set; }
        public double?[] temperature_2m_max { get; set; }
    }
    public class Forecast
    {
        public Daily daily { get; set; }
    }

    static T FetchJson<T>(string url)
    {
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        var req = (HttpWebRequest)WebRequest.Create(url);
        req.Timeout = req.ReadWriteTimeout = 8000;
        using (var response = req.GetResponse()) using (
            var r = new StreamReader(response.GetResponseStream())) return new JavaScriptSerializer()
            .Deserialize<T>(r.ReadToEnd());
    }
    static string Advice(string city, double low, double high)
    {
        bool hot = high >= 30, cold = low <= 10;
        if (!hot && !cold)
            return "";
        string range = city + "今天 " + low.ToString("0.#") + "～" + high.ToString("0.#") + "℃";
        if (hot && cold)
            return range + "。早晚凉、午后热，短袖外面套件外套，热了就脱，别让自己忽冷忽热呀。";
        if (cold)
            return range + (low <= 0 ? "。出门穿厚外套，围巾也带好。你的手我隔着屏幕牵不到，记得戴手套呀。"
                                     : "。早晚记得加件外套，拉链拉好。我想把你放心上，可不想让你受凉。");
        return range + (high >= 35
                            ? "。出门穿轻薄透气的衣服，带上遮阳伞和水。太阳再热，也别跟它硬碰硬呀。"
                            : "。今天穿得轻薄点吧，出门记得戴帽子。要是空调开得凉，带件薄衫，我可舍不得你挨冻。");
    }
    static Place ResolvePlace(string city)
    {
        if (city == "")
        {
            var result = FetchJson<Place>("https://ipwho.is/?lang=zh-CN&fields=success,city,latitude,longitude");
            if (result == null || string.IsNullOrWhiteSpace(result.city))
                throw new InvalidDataException();
            result.name = result.city;
            return result;
        }
        var places = FetchJson<Locations>("https://geocoding-api.open-meteo.com/v1/search?count=1&language=zh&name=" +
                                          Uri.EscapeDataString(city));
        if (places == null || places.results == null || places.results.Length == 0)
            throw new InvalidDataException();
        return places.results[0];
    }
    static string RainAdvice(string city, string advice, bool wet)
    {
        if (!wet)
            return advice;
        return (advice == "" ? city + "今天有雨。" : advice + " 今天还有雨。") +
               "主人，出门记得带伞，我可不想你淋成落汤鸡呀。";
    }
    static string QueryClothing(Place p, string day)
    {
        string url =
            "https://api.open-meteo.com/v1/forecast?latitude=" + p.latitude.ToString(CultureInfo.InvariantCulture) +
            "&longitude=" + p.longitude.ToString(CultureInfo.InvariantCulture) +
            ("&daily=temperature_2m_max,temperature_2m_min,rain_sum,showers_sum&timezone=auto&past_days=1&forecast_" +
             "days=2");
        var data = FetchJson<Forecast>(url).daily;
        int i = Array.IndexOf(data.time, day);
        if (i < 0)
            throw new InvalidDataException();
        string advice = Advice(p.name, data.temperature_2m_min[i].Value, data.temperature_2m_max[i].Value);
        return RainAdvice(p.name, advice, data.rain_sum[i] > 0 || data.showers_sum[i] > 0);
    }
    string SelectedCity
    {
        get {
            return On("autoCity") ? "" : Get("wardrobeCity");
        }
    }
    void WeatherMenu(MenuItem group)
    {
        var m = new MenuItem { Header = "穿衣与带伞提醒  ·  " +
                                        (On("autoCity") ? Get("detectedCity", "自动定位") : SelectedCity) };
        var auto = Item("自动识别城市", () =>
                                        {
                                            Put("autoCity", 1);
                                            Put("wardrobeOn", 1);
                                            Put("forecastChecked", "");
                                            Commit();
                                            retryWeather = DateTime.MinValue;
                                            RefreshWeather(true);
                                        });
        auto.IsChecked = On("autoCity");
        m.Items.Add(auto);
        m.Items.Add(Item("手动纠正城市…", () => Form("穿衣提醒 · 城市名将发送至 Open-Meteo", new[] { "所在城市" },
                                                     new[] { Get("wardrobeCity") },
                                                     v =>
                                                     {
                                                         if (v[0].Length < 2 || v[0].Length > 32)
                                                         {
                                                             MessageBox.Show("请填写 2–32 字的城市名，如杭州。");
                                                             return false;
                                                         }
                                                         Put("autoCity", 0);
                                                         Put("wardrobeCity", v[0]);
                                                         Put("wardrobeOn", 1);
                                                         Put("forecastChecked", "");
                                                         retryWeather = DateTime.MinValue;
                                                         Dispatcher.BeginInvoke(new Action(() => RefreshWeather(true)));
                                                         return true;
                                                     })));
        {
            Option(m, "每日穿衣与带伞提醒", "wardrobeOn",
                   () =>
                   { retryWeather = DateTime.MinValue; });
            var check = Item(fetching ? "正在查询…" : "重新查询", () => RefreshWeather(true));
            check.IsEnabled = !fetching && On("wardrobeOn");
            m.Items.Add(check);
        }
        group.Items.Add(m);
    }
    async void RefreshWeather(bool manual)
    {
        string city = SelectedCity, day = WeatherDay;
        if (fetching || !On("wardrobeOn") || clothing != null || Get("wardrobePending") != "")
            return;
        if (!manual && (Get("forecastChecked") == day || DateTime.UtcNow < retryWeather))
            return;
        fetching = true;
        try
        {
            var place = await Task.Run(() => ResolvePlace(city));
            string msg = await Task.Run(() => QueryClothing(place, day));
            if (shuttingDown || !On("wardrobeOn") || city != SelectedCity || day != WeatherDay)
                return;

            if (city == "")
                Put("detectedCity", place.name);
            Put("wardrobeDay", day);
            Put("forecastChecked", day);
            if (msg != "")
                Put("wardrobePending", msg);
            Commit();
            if (manual && msg == "")
                Cheer("今天气温适中，穿自己喜欢的那一套吧。");
        }
        catch
        {
            retryWeather = DateTime.UtcNow.AddMinutes(30);
            if (manual && !shuttingDown)
                MessageBox.Show("暂时查不到天气，请检查城市名或网络。稍后会自动重试。");
        }
        finally
        {
            fetching = false;
        }
    }
    void CheckClothing()
    {
        if (clothing != null || !IsVisible || shuttingDown)
            return;
        RefreshWeather(false);
        string message = Get("wardrobePending");
        if (message == "" || care != null || editor != null || notice != null || ContextMenu.IsOpen || Focusing)
            return;
        PauseIdle();
        var stack = new StackPanel();
        var w = PanelFor(stack, true, true);
        clothing = w;
        w.Title = "Sprout · 穿衣与带伞提醒";
        w.Width = 336;
        var border = (Border)w.Content;
        border.Padding = new Thickness(18, 12, 18, 10);
        border.CornerRadius = new CornerRadius(19);
        if (Get("wardrobeDay") != WeatherDay)
            message = message.Replace("今天", " " + Get("wardrobeDay") + " ");
        var text = Caption(message, 14);
        text.LineHeight = 22;
        stack.Children.Add(text);
        var ok = Choice("知道啦", AcknowledgeClothing, true);
        ok.HorizontalAlignment = HorizontalAlignment.Right;
        stack.Children.Add(ok);
        w.Closed += delegate
        {
            clothing = null;
        };
        w.Show();
    }
    void AcknowledgeClothing()
    {
        if (clothing == null)
            return;
        Put("wardrobePending", "");
        Commit();
        clothing.Close();
        ScheduleChat();
        RestBar();
    }
}
