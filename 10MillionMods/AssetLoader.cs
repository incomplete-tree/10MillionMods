using System.IO;
using UnityEngine;

namespace _10MillionMods;

public class AssetLoader
{
    public static Texture2D LoadImage(string path)
    {
        byte[] imageData = File.ReadAllBytes(path);
        var tex = new Texture2D(2, 2, TextureFormat.ARGB32, false);
        tex.LoadImage(imageData);
        return tex;
    }
}