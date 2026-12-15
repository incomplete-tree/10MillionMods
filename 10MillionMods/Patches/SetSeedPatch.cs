using HarmonyLib;
using UnityEngine;

namespace _10MillionMods.Patches;

[HarmonyPatch]
public class SetSeedPatch
{
    [HarmonyPatch(typeof(WorldSave), nameof(WorldSave.SaveWorldMeta))]
    [HarmonyPrefix]
    private static void SeedNewWorld(ref float perlinOffset, ref int specialSeed, bool goldenPixelsPlaced)
    {
        if (goldenPixelsPlaced) return; // world was already created; dont change stuff again.
        var seed = Plugin.SeedSetting.Value;
        var world = WorldManager.Instance;

        if (seed == 0) return; // set seed is disabled

        var random = new System.Random(seed);
        var centre = world.worldSize / 2;
        do
        {
            world.perlinOffset = (float) (random.NextDouble() * 100000.0);
        } while 
            (Traverse.Create(world)
                 .Method("GetTypeFromNoise", centre, centre)
                 .GetValue<int>() > 3); // the game does this too

        perlinOffset = world.perlinOffset;
        specialSeed = world.specialSeed = random.Next(int.MinValue, int.MaxValue);
    }

    [HarmonyPatch(typeof(WorldManager), "SetGoldenPixel")]
    [HarmonyPrefix]
    private static void SeedGoldenPixel(WorldManager __instance, out Random.State __state)
    {
        __state = Random.state;
        if (Plugin.SeedSetting.Value != 0) Random.InitState(__instance.specialSeed ^ 0x5EED601D);
    }

    [HarmonyPatch(typeof(WorldManager), "SetGoldenPixel")]
    [HarmonyPostfix]
    private static void RestoreRandom(Random.State __state) => Random.state = __state;
}
