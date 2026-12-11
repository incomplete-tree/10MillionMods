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
        Plugin.Logger.LogInfo("I'm going to try to replace the map with custom one rn");
        var treasuresField = AccessTools.Field(typeof(WorldManager), "treasures");
        var treasures = (Texture2D[]) treasuresField.GetValue(__instance);
        var newTreasureTexture = AssetLoader.LoadImage("Z:/home/jouke/Downloads/obama.png");
        treasures[0] = newTreasureTexture;
    }
}