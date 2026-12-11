using HarmonyLib;

namespace _10MillionMods.Patches;

[HarmonyPatch]
public class InfinitePixelsPatch
{
    [HarmonyPatch(typeof(PointsManager), nameof(PointsManager.MadePurchaseWithPixels))]
    [HarmonyPrefix]
    private static bool PointsManager_MadePurchaseWithPixels()
    {
        if (!Plugin.InfinitePixels) return true;
        Plugin.Logger.LogInfo("pixel purchase prevented");
        return false; // skip original method and grant infinite pixels.
    }

    [HarmonyPatch(typeof(SkillTreeManager), nameof(SkillTreeManager.TryPurchase))]
    [HarmonyPostfix]
    private static void InfiniteSkills(SkillTreeManager __instance)
    {
        if (!Plugin.InfiniteSkills) return;
        var pointsField = AccessTools.Field(typeof(SkillTreeManager), "skillPoints");
        pointsField.SetValue(__instance, 1000);
    }

    [HarmonyPatch(typeof(GoldenTreeManager), nameof(GoldenTreeManager.TryPurchase), typeof(int))]
    [HarmonyPrefix]
    private static void InfiniteSilverPixels()
    {
        if (!Plugin.InfiniteSilver) return;
        GoldenTreeManager.silverPoints = 1000;
    }
}