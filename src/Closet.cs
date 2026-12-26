using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
partial class Pet
{
    string PetId
    {
        get {
            return Path.GetFileNameWithoutExtension(key) == "spritesheet" ? Path.GetFileName(Path.GetDirectoryName(key))
                                                                          : Path.GetFileName(key);
        }
    }
    string Profile(string k)
    {
        return k + "." + PetId;
    }
}
