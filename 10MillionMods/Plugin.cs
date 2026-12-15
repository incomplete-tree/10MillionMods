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

    internal static bool InfiniteSkills = true, InfinitePixels = true, InfiniteSilver = true, CustomMap = true, DogMode = false, AlwaysPierce = true;

    internal static ConfigEntry<string> MapPathSetting;

    internal static string MapPath() =>
        string.IsNullOrEmpty(MapPathSetting.Value) ? Path.Combine(Paths.GameRootPath, "map.png") : MapPathSetting.Value;

    private void Awake()
    {
        Logger = base.Logger;
        SpeedBoostKey = Config.Bind("Speed", "HoldKey", KeyCode.Z, "speed boost(hold)");
        MapPathSetting = Config.Bind("Map", "Path", "", "Custom map png.");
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