using System;
using HarmonyLib;

namespace _10MillionMods.Patches;

[HarmonyPatch]
public class SeedPatch
{
    // SaveWorldMeta is called with goldenPixelsPlaced: false only when a brand new world is generated,
    // right after the game rolled its random perlinOffset/specialSeed. Replace those with seed-derived values.
    [HarmonyPrefix]
    [HarmonyPatch(typeof(WorldSave), nameof(WorldSave.SaveWorldMeta))]
    private static void WorldSave_SaveWorldMeta(ref float perlinOffset, ref int specialSeed, bool goldenPixelsPlaced)
    {
        if (goldenPixelsPlaced || string.IsNullOrWhiteSpace(Plugin.Seed)) return;
        var world = WorldManager.Instance;
        if (!world) return;

        var rng = new Random(Plugin.SeedHash());
        var getType = AccessTools.Method(typeof(WorldManager), "GetTypeFromNoise");
        var size = world.worldSize;
        perlinOffset = (float) (rng.NextDouble() * 100000.0);
        world.perlinOffset = perlinOffset;
        // same rule as the game: the world centre (spawn) must not be a hard tile
        for (var i = 0; i < 1000 && (int) getType.Invoke(world, new object[] {size / 2, size / 2}) > 3; i++)
        {
            perlinOffset = (float) (rng.NextDouble() * 100000.0);
            world.perlinOffset = perlinOffset;
        }
        specialSeed = rng.Next(int.MinValue, int.MaxValue);
        world.specialSeed = specialSeed;
        Plugin.Logger.LogInfo($"New world generated from seed \"{Plugin.Seed}\".");
    }
}
