using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls;

partial class Pet
{
    BitmapSource Cut(BitmapSource frame, string path)
    {
        if (!On("cut"))
            return frame;
        int w = frame.PixelWidth, h = frame.PixelHeight;
        var pixels = new byte[w * h * 4];
        frame.CopyPixels(pixels, w * 4, 0);
        if (pixels[3] < 240)
            return frame;
        int b = pixels[0], g = pixels[1], r = pixels[2];
        // Remove only the background connected to the border.
        int[] q = new int[w * h];
        int end = 0;
        Action<int> visit = idx =>
        {
            int i = idx * 4;
            if (pixels[i + 3] < 240 || Math.Abs(pixels[i] - b) > 32 || Math.Abs(pixels[i + 1] - g) > 32 ||
                Math.Abs(pixels[i + 2] - r) > 32)
                return;
            pixels[i] = pixels[i + 1] = pixels[i + 2] = pixels[i + 3] = 0;
            q[end++] = idx;
        };
        for (int i = 0; i < w; i++)
        {
            visit(i);
            visit(w * (h - 1) + i);
        }
        for (int i = 0; i < h; i++)
        {
            visit(i * w);
            visit(i * w + w - 1);
        }
        for (int j = 0; j < end; j++)
        {
            int k = q[j];
            if (k % w != 0)
                visit(k - 1);
            if (k % w < w - 1)
                visit(k + 1);
            if (k >= w)
                visit(k - w);
            if (k < w * (h - 1))
                visit(k + w);
        }
        if (end == w * h)
            return frame;
        var bm = BitmapSource.Create(w, h, 96, 96, PixelFormats.Pbgra32, null, pixels, w * 4);
        bm.Freeze();
        return bm;
    }
    bool ReadBundle(Dictionary<string, ZipArchiveEntry> entries)
    {
        if (!entries.ContainsKey("sprout.txt"))
            return false;
        var info =
            System.Text.Encoding.UTF8.GetString(ReadPart(entries["sprout.txt"], 8192)).Replace("\r", "").Split('\n');
        if (info.Length < 4)
            throw new InvalidDataException();
        if (entries.ContainsKey("sheet.png") && names.Contains(info[0]))
            LoadPet(info[0]);
        else if (entries.ContainsKey("spritesheet.webp"))
        {
            entries.Remove("sprout.txt");
            LoadEntries(entries);
        }
        else
        {
            string n = new[] { "image.gif", "image.png", "video.clip" }.FirstOrDefault(entries.ContainsKey);
            if (n == null)
                throw new InvalidDataException();
            string tmp = Path.Combine(dir, "Images", Guid.NewGuid().ToString("N") + Path.GetExtension(n));
            try
            {
                File.WriteAllBytes(tmp, ReadPart(entries[n], 33554432));
                InstallImage(tmp);
            }
            finally
            {
                File.Delete(tmp);
            }
        }
        int i = 1;
        foreach (string s in new[] { "name", "words", "mood" })
            Put(Profile(s), info[i++]);
        Commit();
        return true;
    }
    void InstallImage(string file)
    {
        string path = Path.Combine(dir, "Images", "mine" + Path.GetExtension(file).ToLowerInvariant());
        LoadPet(file);
        if (!string.Equals(path, file, StringComparison.OrdinalIgnoreCase))
            File.Copy(file, path, true);
        key = path;
        Save();
    }
    void ReadClip(string path, List<BitmapSource> frames, List<int> times)
    {
        using (var r = new BinaryReader(File.OpenRead(path)))
        {
            int w = r.ReadInt32(), h = r.ReadInt32(), n = r.ReadInt32();
            if (w < 1 || h < 1 || w > 256 || h > 256 || n < 1 || n > 50 || r.BaseStream.Length != 12 + w * h * 4 * n)
                throw new InvalidDataException();
            for (int i = 0; i < n; i++)
            {
                var bm = BitmapSource.Create(w, h, 96, 96, PixelFormats.Pbgra32, null, r.ReadBytes(w * h * 4), w * 4);
                bm.Freeze();
                frames.Add(Cut(bm, path));
                times.Add(100);
            }
        }
    }
}
