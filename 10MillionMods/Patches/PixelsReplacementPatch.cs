using System.IO;
using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace _10MillionMods.Patches;
[HarmonyPatch]
public class PixelsReplacementPatch
{
    [HarmonyPrefix]
    [HarmonyPatch(typeof(WorldManager), "BuildTreasureMask")]
    private static void WorldManager_BuildTreasureMask(WorldManager __instance)
    {
        if (!Plugin.CustomMap) return;

        var mapPath = Path.Combine(Paths.GameRootPath, "map.png");
        if (!File.Exists(mapPath))
        {
            Plugin.Logger.LogWarning($"{mapPath} not found, keeping the original map.");
            return;
        }
        Plugin.Logger.LogInfo($"Replacing the map with custom one rn...");
        var treasuresField = AccessTools.Field(typeof(WorldManager), "treasures");
        var treasures = (Texture2D[]) treasuresField.GetValue(__instance);
        var newTreasureTexture = AssetLoader.LoadImage(mapPath);
        treasures[0] = newTreasureTexture;
    }
}