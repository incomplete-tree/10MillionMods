using System.IO;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using UnityEngine;
using HarmonyLib;

namespace _10MillionMods;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;
    internal static ConfigEntry<KeyCode> SpeedBoostKey;

    internal static bool InfiniteSkills = true, InfinitePixels = true, InfiniteSilver = true, CustomMap = true, DogMode = false;

    internal static ConfigEntry<string> MapPathSetting;
    internal static ConfigEntry<string> SeedSetting;

    // empty = random world like the vanilla game
    internal static string Seed => SeedSetting.Value;

    // numbers are used as is, any other text is hashed (stable FNV-1a, string.GetHashCode differs per runtime)
    internal static int SeedHash()
    {
        var text = Seed.Trim();
        if (int.TryParse(text, out var number)) return number;
        unchecked
        {
            var hash = (int) 2166136261;
            foreach (var c in text) hash = (hash ^ c) * 16777619;
            return hash;
        }
    }

    internal static string MapPath() =>
        string.IsNullOrEmpty(MapPathSetting.Value) ? Path.Combine(Paths.GameRootPath, "map.png") : MapPathSetting.Value;

    private void Awake()
    {
        Logger = base.Logger;
        SpeedBoostKey = Config.Bind("Speed", "HoldKey", KeyCode.Z, "speed boost(hold)");
        MapPathSetting = Config.Bind("Map", "Path", "", "Custom map png.");
        SeedSetting = Config.Bind("World", "Seed", "", "Seed for newly created worlds (number or text). Empty = random.");
        gameObject.AddComponent<ModsMenu>();
        Logger.LogInfo($"modloader loaded.");
        DoHarmonyPatch();
    }

    private void DoHarmonyPatch()
    {
        var harmony = new Harmony("com.tree.10MillionPixels");
        harmony.PatchAll();
    }
}