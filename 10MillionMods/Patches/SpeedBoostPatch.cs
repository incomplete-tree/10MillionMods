using HarmonyLib;
using UnityEngine;

namespace _10MillionMods.Patches;

/// <summary>
/// Hold a key (default Z, configurable) to multiply the speed of every ball.
/// </summary>
[HarmonyPatch]
public class SpeedBoostPatch
{
    [HarmonyPatch(typeof(Ball), nameof(Ball.GetSpeedMult))]
    [HarmonyPostfix]
    private static void BoostSpeed(ref float __result)
    {
        if (Input.GetKey(Plugin.SpeedBoostKey.Value))
        {
            __result *= 200;
        }
    }
}
