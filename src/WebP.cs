using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
partial class Pet
{
    string UnpackTool(string name)
    {
        string folder = Path.Combine(dir, "Runtime", "webp-1.6.0");
        Directory.CreateDirectory(folder);
        string dest = Path.Combine(folder, name);
        using (var input = typeof(Pet).Assembly.GetManifestResourceStream(name))
        {
            byte[] expected = new BinaryReader(input).ReadBytes((int)input.Length);
            if (File.Exists(dest) && new FileInfo(dest).Length == expected.Length &&
                System.Linq.Enumerable.SequenceEqual(File.ReadAllBytes(dest), expected))
                return dest;
            File.WriteAllBytes(dest, expected);
        }
        return dest;
    }
    BitmapSource ReadSheet(Stream input)
    {
        var reader = new BinaryReader(input);
        if (input.Length > 33554432)
            throw new InvalidDataException("动作图超过 32 MB");
        if (reader.ReadUInt32() == 0x474E5089)
        {
            input.Position = 0;
            return new PngBitmapDecoder(input, BitmapCreateOptions.None, BitmapCacheOption.OnLoad).Frames[0];
        }
        input.Position = 0;
        return DecodeSheet(reader.ReadBytes((int)input.Length));
    }
    BitmapSource DecodeSheet(byte[] data)
    {
        if (data.Length < 30 || BitConverter.ToUInt32(data, 0) != 0x46464952 ||
            BitConverter.ToUInt32(data, 8) != 0x50424557)
            throw new InvalidDataException("无效的 WebP 文件");
        int width = 0, height = 0;
        switch (System.Text.Encoding.ASCII.GetString(data, 12, 4))
        {
        case "VP8X":
            width = 1 + (BitConverter.ToInt32(data, 24) & 0xffffff);
            height = 1 + data[27] + 256 * data[28] + 65536 * data[29];
            break;
        case "VP8L":
            int bits = BitConverter.ToInt32(data, 21);
            width = 1 + (bits & 16383);
            height = 1 + ((bits >> 14) & 16383);
            break;
        case "VP8 ":
            width = BitConverter.ToUInt16(data, 26) & 16383;
            height = BitConverter.ToUInt16(data, 28) & 16383;
            break;
        }
        if (width != 1536 || (height != 1872 && height != 2288))
            throw new InvalidDataException("动作图应为 1536×1872 或 1536×2288");
        UnpackTool("WebP-LICENSE.txt");
        string decoder = UnpackTool("dwebp.exe");
        string folder = Path.GetDirectoryName(decoder);
        string filename = Guid.NewGuid().ToString("N") + ".webp";
        string inputFile = Path.Combine(folder, filename);
        var info = new ProcessStartInfo(decoder, "-quiet -pam -o - -- " + filename) {
            UseShellExecute = false, RedirectStandardOutput = true, CreateNoWindow = true, WorkingDirectory = folder
        };
        byte[] pixels = new byte[width * height * 4];
        try
        {
            File.WriteAllBytes(inputFile, data);
            using (var child = Process.Start(info))
            {
            var task = System.Threading.Tasks.Task.Run(delegate {

                using (var output = child.StandardOutput.BaseStream)
                {
                    string header = "P7\nWIDTH " + width + "\nHEIGHT " + height +
                                    "\nDEPTH 4\nMAXVAL 255\nTUPLTYPE RGB_ALPHA\nENDHDR\n";
                    foreach (char c in header)
                        if (output.ReadByte() != c)
                            throw new InvalidDataException("WebP 动作图损坏");
                    int pos = 0;
                    while (pos < pixels.Length)
                    {
                    int n = output.Read(pixels, pos, pixels.Length - pos);
                    if (n == 0)
                        throw new EndOfStreamException();
                    pos += n;
                    }
            }
        });
        try
        {
            if (!task.Wait(15000) || !child.WaitForExit(2000) || child.ExitCode != 0)
                throw new InvalidDataException("WebP 解码失败");
        }
        finally
        {
            if (!child.HasExited)
                child.Kill();
        }
    }
}
finally
{
    File.Delete(inputFile);
}
// WPF layered windows expect premultiplied BGRA, including partially transparent edges.
for (int i = 0; i < pixels.Length; i += 4)
{
    int a = pixels[i + 3], red = pixels[i];
    pixels[i] = (byte)((pixels[i + 2] * a + 127) / 255);
    pixels[i + 1] = (byte)((pixels[i + 1] * a + 127) / 255);
    pixels[i + 2] = (byte)((red * a + 127) / 255);
}
var sheet = BitmapSource.Create(width, height, 96, 96, PixelFormats.Pbgra32, null, pixels, width * 4);
sheet.Freeze();
return sheet;
}
}
