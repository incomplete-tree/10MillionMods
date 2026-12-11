using System.IO;
using HarmonyLib;
using UnityEngine;

namespace _10MillionMods.Patches;

[HarmonyPatch]
public class DogPatch
{
    private static Sprite dogSprite;

    [HarmonyPatch(typeof(BounceSquare), nameof(BounceSquare.SetupBounceSquare))]
    [HarmonyPostfix]
    private static void DogSquare(BounceSquare __instance)
    {
        if (!Plugin.DogMode) return;
        var renderer = (SpriteRenderer) AccessTools.Field(typeof(BounceSquare), "sr").GetValue(__instance);
        if (dogSprite == null) dogSprite = MakeDogSprite(renderer.sprite.bounds.size.x);
        renderer.sprite = dogSprite;
    }

    private static Sprite MakeDogSprite(float squareWidth)
    {
        // randomDog.png is embedded in the dll
        using var stream = typeof(DogPatch).Assembly.GetManifestResourceStream("randomDog.png");
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        var texture = AssetLoader.LoadImage(memory.ToArray());
        var pixels = texture.GetPixels();
        for (var i = 0; i < pixels.Length; i++)
        {
            var grey = pixels[i].grayscale;
            pixels[i] = new Color(grey, grey, grey, pixels[i].a);
        }
        texture.SetPixels(pixels);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f), texture.width / squareWidth);
    }
}
