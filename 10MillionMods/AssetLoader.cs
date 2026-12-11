using System.IO;
using UnityEngine;

namespace _10MillionMods;

public class AssetLoader
{
    public static Texture2D LoadImage(string path) => LoadImage(File.ReadAllBytes(path));

    public static Texture2D LoadImage(byte[] imageData)
    {
        var tex = new Texture2D(2, 2, TextureFormat.ARGB32, false);
        tex.LoadImage(imageData);
        return tex;
    }
}