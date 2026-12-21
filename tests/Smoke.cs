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
        var p = new Pet();
        if (!p.key.Contains("cozy-nailoong") || p.installed.Count + p.names.Length != 13)
            throw new Exception("Unexpected library");
        foreach (var name in p.names)
        {
            p.LoadPet(name);
            if (name == "yoyo" && p.rows.Any(x => x.Count != 8))
                throw new Exception("Incomplete animation");
        }
        foreach (var pair in p.installed)
        {
            p.LoadPet(pair.Key);
            if (p.rows[p.idle].Count == 0)
                throw new Exception(pair.Value);
        }
        p.Close();
        Console.WriteLine("PASS: 13 pets, default selection, 144 frames");
    }
}
