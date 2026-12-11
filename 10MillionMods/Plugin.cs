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

    internal static bool InfiniteSkills = true, InfinitePixels = true, InfiniteSilver = true, CustomMap = true;

    // Main menu only (menu and game share one scene, so check the menu canvas).
    private void OnGUI()
    {
        var menu = MainMenuManager.Instance;
        if (menu == null || menu.mainMenuCanvas == null || !menu.mainMenuCanvas.activeInHierarchy) return;
        GUILayout.BeginArea(new Rect(10, 10, 220, 120), GUI.skin.box);
        InfiniteSkills = GUILayout.Toggle(InfiniteSkills, "Infinite skills");
        InfinitePixels = GUILayout.Toggle(InfinitePixels, "Infinite pixels");
        InfiniteSilver = GUILayout.Toggle(InfiniteSilver, "Infinite silver pixels");
        CustomMap = GUILayout.Toggle(CustomMap, "Load custom map");
        GUILayout.EndArea();
    }

    private void Awake()
    {
        Logger = base.Logger;
        SpeedBoostKey = Config.Bind("Speed", "HoldKey", KeyCode.Z, "speed boost(hold)");
        Logger.LogInfo($"Ok lets start making some modsssss");
        DoHarmonyPatch();
    }

    private void DoHarmonyPatch()
    {
        var harmony = new Harmony("com.tree.10MillionPixels");
        harmony.PatchAll();
    }
}